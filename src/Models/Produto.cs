namespace WebFormsRefactoring.Web
{
    /// <summary>
    /// Classe de Domínio/DTO (Data Transfer Object) para representar fortemente um Produto.
    /// Resolução do Problema [P6]: Substitui o DataTables frouxamente tipado.
    /// </summary>
    public class Produto
    {
        public int Id { get; set; }
        public string Nome { get; set; }
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
}
