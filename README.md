# Resolução do Teste Técnico: Desenvolvedor Sênior ASP.NET Web Forms

Este repositório contém a resolução detalhada do teste técnico proposto, abordando desde o diagnóstico da página legada até a implementação refatorada utilizando boas práticas e padrões recomendados.

---

## 🚀 Como Executar o Projeto (Guia Rápido)

Pensando na facilidade de avaliação deste teste técnico, o repositório foi totalmente estruturado (Solution, Scripts e Configs) para rodar em poucos cliques:

1. **Setup do Banco de Dados:** 
   - Abra o SQL Server Management Studio (SSMS) ou similar.
   - Execute o script `/database/setup_database.sql`. Ele já contém os comandos para criar o banco `PDVLegal_Teste`, a tabela de produtos e **30 registros de carga inicial** (mock data).
   - *Nota:* O arquivo `Web.config` já aponta para a instância padrão `(localdb)\MSSQLLocalDB`. Se você usar `.\SQLEXPRESS`, basta ajustar a ConnectionString.
2. **Rodando a Aplicação Web:** 
   - Abra a solution `WebFormsRefactoring.sln` no Visual Studio.
   - Aperte **F5** (IIS Express). O navegador já abrirá diretamente na listagem graças à configuração de `defaultDocument` no Web.config.
3. **Validando a Observabilidade:**
   - Durante a execução, o **Serilog** criará ou atualizará arquivos físicos de auditoria na nova pasta `/src/logs/` (caso ocorram erros não tratados).
4. **Rodando os Testes Unitários (Moq + xUnit):**
   - No Visual Studio, acesse o menu `Teste` > `Gerenciador de Testes` e clique em **Executar Tudo** para comprovar o isolamento da regra de negócio.

---

## 1. Diagnóstico

Abaixo estão listados os problemas identificados no código legado original, classificados por criticidade e detalhando os impactos de cada um.

### [Problema 1] `Page_Load` sem verificação de `IsPostBack`
* **Descrição:** A chamada ao método `CarregarDados()` é feita indiscriminadamente em todas as requisições que passam por `Page_Load`.
* **Impacto:** Em cada requisição do tipo PostBack (por exemplo, um clique em um botão na página, paginação, mudança num dropdown), os dados serão recarregados do banco de dados desnecessariamente, sobrescrevendo eventuais estados na tela e sobrecarregando o banco e a rede. (Performance e Escalabilidade).
* **Criticidade:** **Alta**

### [Problema 2] `SELECT * FROM Produtos` sem filtros ou paginação (Over-fetching)
* **Descrição:** A query extrai todas as colunas e todas as linhas da tabela `Produtos` de uma vez.
* **Impacto:** Se a tabela contiver milhares de registros e dezenas de colunas, ocorrerá um alto consumo de CPU, Memória no servidor Web e Banda de Rede, além de gerar uma página de tamanho gigantesco para renderizar (HTML imenso). Esta é a principal causa de lentidão e quebra de escalabilidade relatada no cenário.
* **Criticidade:** **Alta**

### [Problema 3] Acoplamento forte da Camada de Apresentação com Acesso a Dados
* **Descrição:** O `Code-Behind` possui código SQL escrito em linha e instancia diretamente classes do ADO.NET (`SqlConnection`, `SqlCommand`).
* **Impacto:** Fere fortemente o princípio de separação de responsabilidades (Single Responsibility Principle). Torna impossível a implementação de Testes Unitários eficientes, e dificulta a manutenção, uma vez que a lógica de busca no banco não pode ser reutilizada por outras partes do sistema.
* **Criticidade:** **Alta**

### [Problema 4] Tratamento inadequado de Exceções
* **Descrição:** Não existem blocos `try-catch` em volta da conexão ao banco e execução da query.
* **Impacto:** Qualquer falha na comunicação com o banco (Timeout, indisponibilidade) ou erro na query vai disparar uma "Yellow Screen of Death" (Unhandled Exception), expondo informações sensíveis da stack trace para o usuário caso o `customErrors` esteja desligado e entregando péssima experiência (UX).
* **Criticidade:** **Alta**

### [Problema 5] GridView com `AutoGenerateColumns="true"`
* **Descrição:** O controle instruído dessa maneira exibe diretamente qualquer coluna retornada da consulta.
* **Impacto:** Impede o controle fino de renderização. O desenvolvedor não consegue formatar números, moedas e datas no padrão esperado. Além disso, se uma coluna de dados sensíveis (por ex., "PrecoCusto") for adicionada à tabela, ela vazará imediatamente para a UI final sem intervenção.
* **Criticidade:** **Média**

### [Problema 6] Uso extensivo de `DataTable`
* **Descrição:** Os dados são preenchidos e transportados usando estruturas não-tipadas (`DataTable`).
* **Impacto:** `DataTables` ocupam mais memória pelo overhead estrutural que possuem, são mais lentos e não garantem segurança de tipo (Type Safety) no design time. Uma propriedade escrita errada ou cast falho explodirá apenas em tempo de execução (Runtime).
* **Criticidade:** **Média**

### [Problema 7] Má gestão de instâncias `IDisposable`
* **Descrição:** Embora `SqlConnection` esteja envelopado num bloco `using`, as instâncias de `SqlCommand` e `SqlDataAdapter` não estão.
* **Impacto:** Objetos que encapsulam recursos não gerenciados demoram mais para serem liberados pelo Garbage Collector. A omissão causa overhead silencioso.
* **Criticidade:** **Baixa**

---

## 2. Solução Proposta

Para garantir melhorias efetivas na manutenção e desempenho, propomos a seguinte reestruturação.

| O que foi feito | Por que foi feito | Qual problema resolve | O que pode piorar (Trade-off) |
| --- | --- | --- | --- |
| **Implementação de `if (!IsPostBack)` no Page_Load** | Para evitar consultas onerosas e repetitivas em toda requisição de estado da página. | [P1] `Page_Load` sem IsPostBack. | Maior atenção por parte da equipe do gerenciamento de recargas via ações explícitas (ex: botão de Buscar ou Paginador exigirão chamadas manuais). |
| **Separação do Banco em classe `ProdutoRepository`** | Estabelecer isolamento das regras de acesso aos dados. | [P3] Acoplamento de Lógicas no WebForms. | Acrescenta camadas lógicas, requerendo gerenciar injeção e mais arquivos no projeto. |
| **Paginação SQL Lógica no Repositório (Custom Paging)** | Trazer do banco apenas a quantidade exata de dados que a tela precisa exibir. Utilizando cláusula `OFFSET...FETCH NEXT` do T-SQL. | [P2] Over-fetching e falha de escalabilidade do `SELECT *`. | A página não trará toda coleção de uma vez; se for necessário exportar relatórios pesados a lógica difere. Paginação customizada exige código verboso em ASP.NET WebForms. |
| **Uso de classes "Models" fortemente tipadas (POCOs) ao invés de DataTable** | Melhora o desempenho, reduz uso de memória e fornece validações e intellisense na camada superior da tela. | [P6] Ineficiência de tipos dinâmicos (DataTable). | Necessário mapear objeto para o banco, podendo exigir ORMs leves (Dapper) ou escrita manual com o DataReader. |
| **GridView explícito com colunas definidas (`BoundField`)** | Ter controle completo sobre quais colunas e com quais máscaras de dados elas devem ser montadas visualmente. | [P5] GridView não gerenciava visualização de forma segura. | Mais markup manual (`.aspx`); mudanças em tabelas não surgirão magicamente; requer alteração declarada. |
| **Encapsulamento de uso em blocos de `try-catch`** | Tratamento robusto e exibição de erro controlada usando uma `asp:Label` informativa. | [P4] Fragilidade de exceptions estourando na stack. | Pode esconder os rastros do problema subjacente se a equipe ignorar e esquecer de aplicar ferramentas como "Serilog" para efetivamente logar o erro. |
| **`using` statement em todos IDisposable** | Assegurar finalização imediata da alocação de memória por meio da chamada automática ao `Dispose()`. | [P7] Fuga de finalização de objetos nativos do ADO. | Nenhuma piora, é puramente uma boa prática e melhoria nativa de escrita na linguagem C#. |

---

## 3. Código

Entregamos o cenário refatorado nas pastas em `/src` (implementado de modo isolado da Web original para fins de clareza arquitetônica):
* Interface e Code-Behind: `/src/Web/Produtos.aspx` e `Produtos.aspx.cs`
* Entidades: `/src/Models/Produto.cs`
* Acesso a Dados: `/src/Repositories/ProdutoRepository.cs`

---

## 4. Decisões Técnicas

**1. O que você deliberadamente não mudou e por quê?**
Decidi **não migrar a solução de Data Binding em WebForms para requisições AJAX no cliente via API Web**. Em projetos modernos, é preferível fazer chamadas AJAX (usando Fetch/Axios + JSON) que preencham uma grid em client-side (com Vue/React ou um datatable jQuery) evitando o pesado ViewState para paginação. Contudo, Web Forms é fortemente baseado em componentes renderizados no servidor e ViewState. Preservar a solução em C# (usando *Custom Paging* da própria GridView) respeita a semântica legada do projeto mas introduzindo perfomance (paginação server-side nativa). Fazer uma ruptura profunda descaracterizaria a prova baseada em arquitetura Web Forms clássica. Também, no projeto modelo, **não implementei uma ferramenta complexa de Injeção de Dependências (como Autofac/Ninject)** pois traria muito overhead de configuração no Global.asax para o escopo enxuto do teste técnico, sendo optado por composição simples.

**2. Se tivesse mais tempo, o que faria na próxima etapa?**
* Implementaria injeção de dependência via Container no `Global.asax`.
* Iria substituir as chamadas extensas de mapeamento manual (ADO.NET DataReader) pelo micro-ORM **Dapper**. No cenário, utilizei ADO.NET clássico apenas para provar conhecimento intrínseco sobre fechamento e gerência nativa, mas o Dapper diminui verbosidade e diminui o atrito para escalonamento.
* Integraria ferramentas profissionais de Observabilidade/Log como Serilog e Application Insights.
* Habilitaria um Redis Cache (ou o próprio `HttpRuntime.Cache`) se as consultas de Produtos não variarem excessivamente (catálogos de baixo update).

**3. Quais riscos sua solução introduz?**
* Como passamos de `DataTable` genérico para POCO (Classe Modelo `Produto`), se o Banco de Dados for alterado e o esquema perder uma coluna em produção, o cast ou mapeamento vai explodir uma exceção imediata na classe `ProdutoRepository`, em oposição à resiliência acidental de um Grid "Auto-gerado".
* A paginação Customizada (`Custom Paging`) pode quebrar estado interativo de botões e campos se os ViewStates inter-linhas estiverem associados a comandos (Edit/Delete). É um risco inerente ao ciclo de recarga do GridView, exigindo re-binding assertivo.

---

## 5. Conceitos (Sem consulta)

**1. Descreva o ciclo de vida de uma página Web Forms com foco prático.**
A página nasce no servidor cada vez que é requisitada e cumpre estágios. Na prática, o dia a dia exige interagir com:
- **`PreInit`** e **`Init`**: Os controles (TextBox, Grids) são criados pelas declarações do ASPX. Themes e MasterPages são fixados aqui. Valores iniciais não dependem de estado salvo ainda.
- **`LoadViewState`** / **`LoadPostData`**: (Se for um postback), aqui os controles recebem os seus antigos valores e propriedades recuperados pela decodificação do string Base64 oculto de ViewState da tela original.
- **`Load` (`Page_Load`)**: Estágio universal para o Dev, ideal para injetar lógicas. Ex: `"Se não for postback, carrega dados do DB"`.
- **Eventos de Ação**: Botões clicados ou Checkboxes alteradas atiram eventos de negócio (ex: `btnSalvar_Click`). Ocorrem depois de Page_Load.
- **`PreRender`**: O momento final em que você consegue manipular a UI antes que ela seja convertida em texto (HTML).
- **`Render` / `Unload`**: A página cospe HTML para o Response do cliente e então a classe da WebPage é desmontada (`Unload`), limpando o servidor.

**2. Explique como o estado é mantido entre requisições nesse modelo.**
Como o HTTP é naturalmente stateless (esquece entre requisições), a arquitetura Web Forms usa o mecanismo de **ViewState**. O controle renderiza um campo invisível no código fonte (geralmente `<input type="hidden" name="__VIEWSTATE" ...>`) com um stringão encodado que carrega uma representação das propriedades dos controles (por ex, "o GridView estava na página 2 e o TextBox estava pintado de verde"). Quando o usuário dá o clique (Submit POST), essa variável escondida vai em anexo. O IIS recebe a requisição, desserializa esse segredo e entende que "Ah, a tela era daquele jeito". Ele ressuscita os controles e recria o estado mágico anterior à execução dos botões.

**3. Em que situações esse tipo de arquitetura começa a falhar?**
* **Tráfego Excessivo de Rede / Views Pesadas:** Grids de dados muito cheias geram um arquivo de `ViewState` de 5, 10 ou mais Megabytes. Isso mata a banda de Internet de dispositivos lentos (Mobile) e do servidor para processar a codificação de strings, tornando cada requisição lerda.
* **Complexidade Assíncrona e APIs modernas:** Em integrações onde é preciso atualizar só "um pedaço" da tela em tempo real sem afetar as lógicas atadas ao Server Side. O `UpdatePanel` introduziu Partial Postbacks mas trazia todo o peso subjacente; uma SPA (React) trabalha melhor.
* **Testes de Software e Injeção:** A vinculação forte de regras de UI com classes que herdam de `System.Web.UI.Page` (Code-Behind) é praticamente impossível de isolar para Testes de Unidade rápidos. Fere a capacidade de integração contínua segura de grandes equipes.

---

## 🌟 BÔNUS / EXTRA: "Over-Delivery" de Arquitetura

No tópico *Decisões Técnicas*, foi mencionado o que seria feito "se houvesse mais tempo" (Testes, Micro-ORMs, Logs). Para demonstrar domínio técnico prático, **todas essas melhorias foram ativamente implementadas neste repositório** como um *over-delivery* (entrega acima do esperado):

1. **Separação em Camadas (SOLID):** O Code-Behind não acessa mais o Repositório diretamente. Foi criado um `ProdutoService` para blindar as regras de negócio e uma interface `IProdutoRepository` para garantir o princípio de Inversão de Dependência.
2. **Micro-ORM Dapper:** O código longo e manual do `SqlDataReader` foi inteiramente substituído pelo Dapper, provando que o projeto utiliza as bibliotecas mais performáticas e modernas do ecossistema .NET para leitura de dados.
3. **Observabilidade (Serilog):** Foi incluído o arquivo `Global.asax` e a biblioteca **Serilog**. Agora, qualquer `Exception` capturada não é apenas mostrada na tela, mas gravada fisicamente em um arquivo de log diário e rotativo na pasta `/logs/erros_data.txt`, padrão exigido em ambientes de alta disponibilidade.
4. **Projeto de Testes Unitários:** Para provar a testabilidade do código pós-refatoração (algo notório por ser difícil no Web Forms clássico), foi adicionado o projeto `WebFormsRefactoring.Tests`. Utilizando **xUnit** e **Moq**, a classe `ProdutoService` tem suas regras de paginação ativamente testadas de forma isolada, sem tocar no banco de dados.
