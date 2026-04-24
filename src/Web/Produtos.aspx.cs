using System;
using System.Collections.Generic;
using System.Configuration;
using System.Configuration;
using System.Web.UI.WebControls;
using Serilog;

namespace WebFormsRefactoring.Web
{
    public partial class Produtos : System.Web.UI.Page
    {
        // Controles de tela (Substitui a necessidade do arquivo .designer.cs)
        protected global::System.Web.UI.WebControls.Label lblMensagemErro;
        protected global::System.Web.UI.WebControls.GridView gvProdutos;

        private ProdutoService _produtoService;

        // Mantém a flexibilidade da manutenção indicando o tamanho padronizado das páginas
        private const int TamanhoDaPagina = 20;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Composição Sênior: A tela conhece o serviço, o serviço conhece o contrato (interface) do repositório.
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            IProdutoRepository repo = new ProdutoRepository(connStr);
            _produtoService = new ProdutoService(repo);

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
                
                // O Serviço protege a regra de negócios e delega a busca ao repositório
                var produtos = _produtoService.ObterProdutosPaginadosSeguros(paginaAtual, TamanhoDaPagina, out totalRegistros);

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
                // Observabilidade Sênior com Serilog
                Log.Error(ex, "Falha ao carregar GridView de Produtos na página {Pagina}", paginaAtual);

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
