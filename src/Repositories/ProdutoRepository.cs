using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace WebFormsRefactoring.Web
{
    /// <summary>
    /// Responsável pela abstração de acesso a dados. 
    /// Resolução do Problema [P3]: Separação de conceitos (SoC), retira o código SQL de dentro da UI do WebForms.
    /// </summary>
    public class ProdutoRepository
    {
        private readonly string _connectionString;

        public ProdutoRepository(string connectionString)
        {
            // O ideal em projetos amplos é obter essa connection string via DI (IConfiguration/IOptions).
            _connectionString = connectionString;
        }

        /// <summary>
        /// Busca produtos paginados logicamente direto do banco usando SQL Server OFFSET FETCH.
        /// Resolve o problema [P2]: Evita realizar "SELECT * FROM Produtos" sem paginação.
        /// </summary>
        public IEnumerable<Produto> ObterProdutosPaginados(int pagina, int tamanhoPagina, out int totalRegistros)
        {
            var produtos = new List<Produto>();
            totalRegistros = 0;

            // Uso do 'using' bloco (Problema P7 resolvido) garantindo Dispose nas conexões de forma implícita.
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                // Passo 1: Descobrir o total real de registros para a tela conseguir criar a paginação geométrica correta.
                string queryCount = "SELECT COUNT(1) FROM Produtos";
                using (var cmdCount = new SqlCommand(queryCount, conn))
                {
                    totalRegistros = (int)cmdCount.ExecuteScalar();
                }

                // Passo 2: Executar a busca de fato restringida por página e tamanho.
                // Uso de boas práticas contra SQL Injection via SqlCommand Parameters.
                string queryPaginada = @"
                    SELECT Id, Nome, Preco, Estoque 
                    FROM Produtos 
                    ORDER BY Id 
                    OFFSET @Skip ROWS 
                    FETCH NEXT @Take ROWS ONLY";

                using (var cmdBusca = new SqlCommand(queryPaginada, conn))
                {
                    // Lógica de cálculo matemático do Offset (quantos itens pular do banco)
                    int itensParaPular = (pagina - 1) * tamanhoPagina;

                    cmdBusca.Parameters.AddWithValue("@Skip", itensParaPular);
                    cmdBusca.Parameters.AddWithValue("@Take", tamanhoPagina);

                    using (var reader = cmdBusca.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            // Mapeamento manual com tipagem explícita.
                            // Em projetos comerciais usaríamos Dapper aqui para evitar esse "Data Mapping" verboso.
                            produtos.Add(new Produto
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Nome = reader.IsDBNull(reader.GetOrdinal("Nome")) ? string.Empty : reader.GetString(reader.GetOrdinal("Nome")),
                                Preco = reader.GetDecimal(reader.GetOrdinal("Preco")),
                                Estoque = reader.GetInt32(reader.GetOrdinal("Estoque"))
                            });
                        }
                    }
                }
            }

            return produtos;
        }
    }
}
