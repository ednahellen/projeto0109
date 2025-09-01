using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;

namespace chart.Classes
{
    internal class ProdutoDAL
    {
        private static readonly string ConnectionString = "server=localhost;database=sistemacestas;uid=root;pwd=;";

        public static List<Produto> ListarProdutosMes(int mes, int ano)
        {
            List<Produto> lista = new List<Produto>();

            using (MySqlConnection conn = new MySqlConnection(ConnectionString))
            {
                string sql = @"
                    SELECT Id, CodigoBarras, Nome, Quantidade, Peso, Validade, DataEntrada
                    FROM Produtos
                    WHERE MONTH(DataEntrada) = @mes AND YEAR (DataEntrada) = @ano";

                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@mes", mes);
                    cmd.Parameters.AddWithValue("@ano", ano);

                    conn.Open();
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Produto
                            {
                                Id = Convert.ToInt32(reader["Id"]),
                                CodigoBarras = reader["CodigoBarras"].ToString(),
                                Nome = reader["Nome"].ToString(),
                                Quantidade = Convert.ToString(reader["Quantidade"]),
                                Peso = Convert.ToDouble(reader["Peso"]),
                                Validade = Convert.ToDateTime(reader["Validade"]),
                                DataEntrada = Convert.ToDateTime(reader["DataEntrada"])

                            });
                        }
                    }
                }
            }
            return lista;
        }

        public static List<Produto> ObterProdutosdoMes(int mes, int ano)
        {
            return ListarProdutosMes(mes, ano);
        }
        public static void InserirProduto(Produto produto)
        {
            using MySqlConnection conn = new MySqlConnection(ConnectionString);
                {
                    string sql = @"
                        INSERT INTO Produtos (CodigoBarras, Nome, Quantidade, Peso, Validade, DataEntrada)
                        VALUES  (@CodigoBarras, @Nome, @Quantidade, @Peso, @Validade, @DataEntrada)";
                using (MySqlCommand cmd = new MySqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@CodigoBarras", produto.CodigoBarras);
                    cmd.Parameters.AddWithValue("@Nome", produto.Nome);
                    cmd.Parameters.AddWithValue("@Quantidade", produto.Quantidade);
                    cmd.Parameters.AddWithValue("@Peso", produto.Peso);
                    cmd.Parameters.AddWithValue("@Validade", produto.Validade);
                    cmd.Parameters.AddWithValue("@DataEntrada", produto.DataEntrada);

                    conn.Open();
                    cmd.ExecuteReader();
                }


            }

        }

    }

}   

