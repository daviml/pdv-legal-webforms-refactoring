using System.Collections.Generic;

namespace WebFormsRefactoring.Web
{
    /// <summary>
    /// Interface de contrato para acesso a dados (D do SOLID - Dependency Inversion).
    /// </summary>
    public interface IProdutoRepository
    {
        IEnumerable<Produto> ObterProdutosPaginados(int pagina, int tamanhoPagina, out int totalRegistros);
    }
}
