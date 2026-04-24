using System;
using System.Collections.Generic;

namespace WebFormsRefactoring.Web
{
    /// <summary>
    /// Classe responsável pelas regras de negócio. Remove a responsabilidade da tela (UI) 
    /// de decidir lógicas e facilita testes unitários isolados.
    /// </summary>
    public class ProdutoService
    {
        private readonly IProdutoRepository _produtoRepository;

        // Injeção de dependência via construtor (prática Sênior para SOLID e Testes)
        public ProdutoService(IProdutoRepository produtoRepository)
        {
            _produtoRepository = produtoRepository ?? throw new ArgumentNullException(nameof(produtoRepository));
        }

        public IEnumerable<Produto> ObterProdutosPaginadosSeguros(int pagina, int tamanhoPagina, out int totalRegistros)
        {
            // Regra de negócio: Impede que a UI cause erros no banco pedindo páginas inválidas
            if (pagina < 1)
                pagina = 1;

            if (tamanhoPagina <= 0)
                tamanhoPagina = 20;

            if (tamanhoPagina > 100)
                tamanhoPagina = 100; // Evita exaustão de recursos caso a UI peça um limite muito alto

            return _produtoRepository.ObterProdutosPaginados(pagina, tamanhoPagina, out totalRegistros);
        }
    }
}
