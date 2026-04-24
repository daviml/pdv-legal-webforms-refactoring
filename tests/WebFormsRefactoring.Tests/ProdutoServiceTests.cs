using Moq;
using System.Collections.Generic;
using System.Linq;
using WebFormsRefactoring.Web;
using Xunit;

namespace WebFormsRefactoring.Tests
{
    public class ProdutoServiceTests
    {
        private readonly Mock<IProdutoRepository> _repositoryMock;
        private readonly ProdutoService _produtoService;

        public ProdutoServiceTests()
        {
            // O Moq cria uma implementação falsa da interface para o teste isolado
            _repositoryMock = new Mock<IProdutoRepository>();
            _produtoService = new ProdutoService(_repositoryMock.Object);
        }

        [Fact]
        public void ObterProdutosPaginadosSeguros_ComPaginaNegativa_DeveForcarPagina1()
        {
            // Arrange
            int paginaRequisitada = -5;
            int tamanho = 20;
            int totalOut = 0;
            _repositoryMock.Setup(r => r.ObterProdutosPaginados(1, tamanho, out totalOut))
                           .Returns(new List<Produto>());

            // Act
            _produtoService.ObterProdutosPaginadosSeguros(paginaRequisitada, tamanho, out _);

            // Assert
            // Verifica se o repositório foi chamado com a página 1 (regra de negócio corrigiu a entrada)
            _repositoryMock.Verify(r => r.ObterProdutosPaginados(1, tamanho, out totalOut), Times.Once);
        }

        [Fact]
        public void ObterProdutosPaginadosSeguros_ComTamanhoMaiorQue100_DeveLimitarA100()
        {
            // Arrange
            int pagina = 1;
            int tamanhoRequisitado = 500;
            int totalOut = 0;

            // Act
            _produtoService.ObterProdutosPaginadosSeguros(pagina, tamanhoRequisitado, out _);

            // Assert
            // Verifica se o serviço protegeu o banco limitando o tamanho máximo para 100
            _repositoryMock.Verify(r => r.ObterProdutosPaginados(pagina, 100, out totalOut), Times.Once);
        }
    }
}
