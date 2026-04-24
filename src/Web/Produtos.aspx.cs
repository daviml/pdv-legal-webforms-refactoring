using System;
using System.Collections.Generic;
using System.Configuration;
using System.Web.UI.WebControls;

namespace WebFormsRefactoring.Web
{
    public partial class Produtos : System.Web.UI.Page
    {
        private ProdutoRepository _produtoRepository;
        
        // Mantém a flexibilidade da manutenção indicando o tamanho padronizado das páginas
        private const int TamanhoDaPagina = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Em uma arquitetura moderna sênior, instanciaríamos este repositório via Injeção de Dependências.
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            _produtoRepository = new ProdutoRepository(connStr);

            // Regra Primária (Correção P1): Evitar recarga indevida durante PostBacks.
            if (!IsPostBack)
            {
                // Carrega pela primeira vez os registros da primeira página.
                CarregarDados(1);
            }
        }

        private void CarregarDados(int paginaAtual)
        {
            try
            {
                // Limpa mensagens anteriores
                lblMensagemErro.Visible = false;

                int totalRegistros;
                
                // O Repositório faz a busca controlada e filtrada, e responde também quantos há no total do banco.
                var produtos = _produtoRepository.ObterProdutosPaginados(paginaAtual, TamanhoDaPagina, out totalRegistros);

                // Associamos os dados aos controles fortemente
                gvProdutos.DataSource = produtos;
                
                // Habilitamos suporte completo a Custom Paging: A Grid não precisará do total de todos os dados carregados na RAM, mas precisa saber a quantidade para renderizar os botões 1, 2, 3..
                gvProdutos.VirtualItemCount = totalRegistros;
                
                // O Web Forms utiliza índice baseado em zero para a paginação.
                gvProdutos.PageIndex = paginaAtual - 1; 

                gvProdutos.DataBind();
            }
            catch (Exception ex)
            {
                // Em produção sênior: aqui seria usado um provedor de log, como o Serilog:
                // Log.Error(ex, "Falha ao carregar GridView de Produtos.");

                lblMensagemErro.Text = "Ocorreu um erro interno ao tentar carregar a listagem de produtos. Por favor, tente mais tarde ou contate o suporte.";
                lblMensagemErro.Visible = true;
            }
        }

        protected void gvProdutos_PageIndexChanging(object sender, GridViewPageEventArgs e)
        {
            // O GridView dispara esse evento solicitando a transição. e.NewPageIndex é a nova requisição (base 0).
            // Chamamos nosso banco novamente de forma cirúrgica passando apenas os ponteiros da próxima carga.
            CarregarDados(e.NewPageIndex + 1);
        }
    }
}
