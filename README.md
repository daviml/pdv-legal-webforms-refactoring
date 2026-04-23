# Teste Técnico: Refatoração Web Forms - PDV Legal

Este repositório contém a resolução do teste técnico para a vaga de Desenvolvedor Sênior ASP.NET Web Forms. O objetivo principal foi diagnosticar e refatorar uma página de listagem de produtos, focando em performance, boas práticas e escalabilidade de código legado.

---

## 1. Diagnóstico

Os seguintes problemas foram identificados no código original:

1. **Ausência de verificação `!IsPostBack` no `Page_Load`**
   * **Impacto:** Acesso desnecessário ao banco de dados em todas as requisições (postbacks), anulando a vantagem do `ViewState` e sobrecarregando o servidor de banco de dados.
   * **Criticidade:** Alta.
2. **Consulta `SELECT *` sem paginação ou filtros**
   * **Impacto:** Carrega toda a tabela em memória. Em grandes volumes, causa lentidão severa, alto consumo de banda e risco de estouro de memória (OutOfMemory) no IIS.
   * **Criticidade:** Alta.
3. **Uso de `SqlDataAdapter` e `DataTable` para simples exibição**
   * **Impacto:** O `DataTable` adiciona um *overhead* alto de memória para manter estado e esquema dos dados. Para cenários *Read-Only*, é ineficiente.
   * **Criticidade:** Média.
4. **`AutoGenerateColumns="true"` no GridView**
   * **Impacto:** Expõe o esquema exato do banco de dados na UI, impede formatação customizada (como moeda) e fere o princípio de responsabilidade única (SRP), delegando à UI o mapeamento de dados.
   * **Criticidade:** Média.
5. **Ausência de tratamento de exceções (Try/Catch)**
   * **Impacto:** Falhas de conexão quebram a aplicação expondo a *stack trace* ao usuário final (YSOD), comprometendo a segurança e a experiência do usuário.
   * **Criticidade:** Alta.

---

## 2. Solução Proposta

As seguintes alterações foram implementadas (ver arquivos `.aspx` e `.aspx.cs`):

* **Adição do bloco `if (!IsPostBack)` no `Page_Load`:**
  * **Por que foi feito:** Para garantir que a consulta ao banco ocorra apenas no primeiro carregamento (GET).
  * **Trade-off:** A página passa a depender do `ViewState` para manter os dados no GridView entre os postbacks, o que aumenta levemente o *payload* do HTML.
* **Refatoração da Query SQL:**
  * **O que foi feito:** Substituição do `SELECT *` por colunas explícitas e adição de `TOP 100`.
  * **Por que foi feito:** Reduz o tráfego de rede e o consumo de memória, resolvendo o gargalo de escala.
  * **Trade-off:** Novas colunas exigirão alteração manual na string da query.
* **Substituição por `SqlDataReader`:**
  * **O que foi feito:** Troca de `SqlDataAdapter/DataTable` pelo uso do método `ExecuteReader()`.
  * **Por que foi feito:** É um fluxo *forward-only* e *read-only*, sendo a forma mais rápida e leve de ler dados no ADO.NET.
  * **Trade-off:** A conexão com o banco deve permanecer aberta durante o `DataBind()`, exigindo controle estrito de escopo (uso de blocos `using`).
* **Definição declarativa do GridView:**
  * **O que foi feito:** Configuração `AutoGenerateColumns="false"` e adição das colunas manuais com `DataFormatString` para o preço.
  * **Por que foi feito:** Permite controle total sobre a renderização da UI e protege a estrutura do banco.
  * **Trade-off:** Aumenta a verbosidade do código na camada ASPX.

---

## 3. Decisões Técnicas

1. **O que você deliberadamente não mudou e por quê?**
   * Mantive o acesso a dados direto na camada de apresentação (Code-behind usando ADO.NET). Deliberadamente não introduzi ORMs (como Entity Framework ou Dapper) nem criei camadas separadas (Repository/BLL) para manter a solução estritamente focada na manutenção do legado apresentado, evitando *over-engineering* na correção de uma página pontual.
2. **Se tivesse mais tempo, o que faria na próxima etapa?**
   * Extrairia a lógica de acesso a dados para uma classe de Repositório.
   * Implementaria paginação no lado do servidor diretamente no SQL Server (utilizando `OFFSET FETCH`) integrada à paginação customizada do GridView.
   * Adicionaria logs estruturados (ex: Serilog) no bloco `catch` para observabilidade.
3. **Quais riscos sua solução introduz?**
   * A dependência do `ViewState`. Se a regra de negócios exigir exibir milhares de linhas de uma só vez (mesmo com o `TOP 100`), o campo oculto `__VIEWSTATE` no HTML crescerá, podendo degradar a performance de download da página no navegador do cliente.

---

## 4. Conceitos de Web Forms

1. **Ciclo de vida de uma página Web Forms com foco prático:**
   * **Init:** Inicializa a página e recria controles dinâmicos.
   * **LoadViewState:** Restaura o estado da página (dados preenchidos anteriormente pelo usuário).
   * **Load (`Page_Load`):** Onde a lógica principal de preparação da UI ocorre (geralmente protegido por `!IsPostBack`).
   * **Eventos de Controle:** Execução das ações que dispararam o postback (ex: cliques de botão).
   * **PreRender:** Última etapa para alterar controles antes do HTML ser gerado.
   * **Render/Unload:** O HTML é gerado para o Response e os objetos são limpos da memória.
2. **Como o estado é mantido entre requisições:**
   * Como o HTTP é *stateless*, o Web Forms utiliza principalmente o **ViewState**. Ele serializa o estado dos controles e os envia em um campo *hidden* `<input type="hidden" name="__VIEWSTATE" />` no HTML, que trafega entre o cliente e o servidor a cada requisição.
3. **Em que situações esse tipo de arquitetura começa a falhar?**
   * Falha em aplicações com necessidade de alta escalabilidade e concorrência, devido ao peso do ViewState trafegando na rede. Também dificulta testes unitários automatizados devido ao forte acoplamento entre a interface (UI) e a lógica de negócios no Code-behind, além de ser inflexível para integração com frameworks SPA modernos no frontend.
