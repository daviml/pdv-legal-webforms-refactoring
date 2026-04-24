using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Dapper;

namespace WebFormsRefactoring.Web
{
    /// <summary>
    /// Responsável pela abstração de acesso a dados implementando a interface.
    /// Resolução do Problema [P3]: Separação de conceitos (SoC), retira o código SQL de dentro da UI do WebForms.
    /// </summary>
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly string _connectionString;

        public ProdutoRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        /// <summary>
        /// Busca produtos paginados logicamente direto do banco usando SQL Server OFFSET FETCH e Dapper.
        /// </summary>
        public IEnumerable<Produto> ObterProdutosPaginados(int pagina, int tamanhoPagina, out int totalRegistros)
        {
            totalRegistros = 0;

            using (var conn = new SqlConnection(_connectionString))
            {
                // Passo 1: Descobrir o total real de registros.
                string queryCount = "SELECT COUNT(1) FROM Produtos";
                totalRegistros = conn.ExecuteScalar<int>(queryCount);

                // Passo 2: Executar a busca paginada com Dapper.
                string queryPaginada = @"
                    SELECT Id, Nome, Preco, Estoque 
                    FROM Produtos 
                    ORDER BY Id 
                    OFFSET @Skip ROWS 
                    FETCH NEXT @Take ROWS ONLY";

                int itensParaPular = (pagina - 1) * tamanhoPagina;

                // O Dapper mapeia as colunas do SQL para as propriedades da classe Produto automaticamente
                return conn.Query<Produto>(queryPaginada, new 
                { 
                    Skip = itensParaPular, 
                    Take = tamanhoPagina 
                });
            }
        }
    }
}
