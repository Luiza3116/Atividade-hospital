using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace atividade_jeferson
{
    internal class Program
    {
        class Paciente
        {
            public int Id { get; set; }
            public string Nome { get; set; }
            public int Idade { get; set; }
            public bool Prioritario { get; set; }
            public DateTime DataEntrada { get; set; }

            public override string ToString()
            {
                string tipo = Prioritario ? "[PRIORITÁRIO]" : "[NORMAL]";
                return $"ID: {Id} | {tipo} | Nome: {Nome} | Idade: {Idade} | Chegada: {DataEntrada:HH:mm:ss}";
            }
        }

        private class PacienteDAO
        {
            private const string CONNECTION_STRING =
                "Data Source=SEU_SERVIDOR;Initial Catalog=SEU_BANCO;User ID=SEU_USUARIO;Password=SUA_SENHA;";

            public int Cadastrar(Paciente paciente)
            {
                string sql = "INSERT INTO Pacientes (Nome, Idade, Prioritario, DataEntrada) VALUES (@nome, @idade, @prioritario, @dataEntrada); SELECT SCOPE_IDENTITY();";

                try
                {
                    using (SqlConnection connection = new SqlConnection(CONNECTION_STRING))
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@nome", paciente.Nome);
                        command.Parameters.AddWithValue("@idade", paciente.Idade);
                        command.Parameters.AddWithValue("@prioritario", paciente.Prioritario);
                        command.Parameters.AddWithValue("@dataEntrada", DateTime.Now);

                        connection.Open();
                        int newId = Convert.ToInt32(command.ExecuteScalar());
                        return newId;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao cadastrar: {ex.Message}");
                    return 0;
                }
            }

            public List<Paciente> ListarFila()
            {
                string sql = "SELECT Id, Nome, Idade, Prioritario, DataEntrada FROM Pacientes ORDER BY Prioritario DESC, DataEntrada ASC;";
                List<Paciente> fila = new List<Paciente>();

                try
                {
                    using (SqlConnection connection = new SqlConnection(CONNECTION_STRING))
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        connection.Open();
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                fila.Add(new Paciente
                                {
                                    Id = reader.GetInt32(0),
                                    Nome = reader.GetString(1),
                                    Idade = reader.GetInt32(2),
                                    Prioritario = reader.GetBoolean(3),
                                    DataEntrada = reader.GetDateTime(4)
                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao listar: {ex.Message}");
                }

                return fila;
            }

            public bool AlterarDados(int id, string novoNome, int novaIdade)
            {
                string sql = "UPDATE Pacientes SET Nome = @nome, Idade = @idade WHERE Id = @id;";

                try
                {
                    using (SqlConnection connection = new SqlConnection(CONNECTION_STRING))
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        command.Parameters.AddWithValue("@nome", novoNome);
                        command.Parameters.AddWithValue("@idade", novaIdade);

                        connection.Open();
                        int linhasAfetadas = command.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao alterar dados: {ex.Message}");
                    return false;
                }
            }

            public bool Remover(int id)
            {
                string sql = "DELETE FROM Pacientes WHERE Id = @id;";
                try
                {
                    using (SqlConnection connection = new SqlConnection(CONNECTION_STRING))
                    using (SqlCommand command = new SqlCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);

                        connection.Open();
                        int linhasAfetadas = command.ExecuteNonQuery();
                        return linhasAfetadas > 0;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Erro ao remover: {ex.Message}");
                    return false;
                }
            }
        }

        private class FilaHospital
        {
            static PacienteDAO dao = new PacienteDAO();

            public static void Iniciar()
            {
                string opcao = "";

                while (opcao != "q")
                {
                    Console.Clear();
                    Console.WriteLine("=== SISTEMA DE FILA - HOSPITAL (SQL) ===");
                    Console.WriteLine("1 - Cadastrar paciente");
                    Console.WriteLine("2 - Listar pacientes na fila");
                    Console.WriteLine("3 - Atender paciente");
                    Console.WriteLine("4 - Alterar dados do paciente");
                    Console.WriteLine("q - Sair");
                    Console.Write("\nEscolha uma opção: ");

                    opcao = Console.ReadLine();

                    switch (opcao)
                    {
                        case "1":
                            CadastrarPaciente();
                            break;
                        case "2":
                            ListarPacientes();
                            break;
                        case "3":
                            AtenderPaciente();
                            break;
                        case "4":
                            AlterarDados();
                            break;
                        case "q":
                            Console.WriteLine("\nSaindo do sistema...");
                            break;
                        default:
                            Console.WriteLine("\nOpção inválida!");
                            Console.ReadKey();
                            break;
                    }
                }
            }

            static void CadastrarPaciente()
            {
                Console.Clear();
                Console.WriteLine("=== CADASTRAR PACIENTE ===\n");

                Console.Write("Nome: ");
                string nome = Console.ReadLine();

                Console.Write("Idade: ");
                if (!int.TryParse(Console.ReadLine(), out int idade))
                {
                    Console.WriteLine("Idade inválida!");
                    Console.ReadKey();
                    return;
                }

                Console.Write("É prioritário? (s/n): ");
                bool prioritario = Console.ReadLine().ToLower() == "s";

                Paciente novoPaciente = new Paciente
                {
                    Nome = nome,
                    Idade = idade,
                    Prioritario = prioritario,
                };

                int novoId = dao.Cadastrar(novoPaciente);

                if (novoId > 0)
                {
                    Console.WriteLine($"\nPaciente cadastrado com sucesso! ID: {novoId}");
                }
                else
                {
                    Console.WriteLine("\nFalha ao cadastrar paciente no banco de dados.");
                }
                Console.ReadKey();
            }

            static void ListarPacientes()
            {
                Console.Clear();
                Console.WriteLine("=== PACIENTES NA FILA ===\n");

                List<Paciente> fila = dao.ListarFila();

                if (fila.Count == 0)
                {
                    Console.WriteLine("Nenhum paciente na fila.");
                }
                else
                {
                    for (int i = 0; i < fila.Count; i++)
                    {
                        Console.WriteLine($"Posição {i + 1}: {fila[i]}");
                    }
                }

                Console.WriteLine("\nPressione qualquer tecla para voltar...");
                Console.ReadKey();
            }

            static void AtenderPaciente()
            {
                Console.Clear();
                Console.WriteLine("=== ATENDER PACIENTE ===\n");

                List<Paciente> fila = dao.ListarFila();

                if (fila.Count == 0)
                {
                    Console.WriteLine("Nenhum paciente na fila.");
                }
                else
                {
                    Paciente atendido = fila[0];

                    if (dao.Remover(atendido.Id))
                    {
                        Console.WriteLine($"Paciente atendido e removido da fila: {atendido}");
                    }
                    else
                    {
                        Console.WriteLine($"Falha ao remover paciente {atendido.Id} do banco.");
                    }
                }

                Console.WriteLine("\nPressione qualquer tecla para voltar...");
                Console.ReadKey();
            }

            static void AlterarDados()
            {
                Console.Clear();
                Console.WriteLine("=== ALTERAR DADOS DO PACIENTE ===\n");

                Console.Write("Digite o ID do paciente: ");
                if (!int.TryParse(Console.ReadLine(), out int id))
                {
                    Console.WriteLine("ID inválido!");
                    Console.ReadKey();
                    return;
                }

                List<Paciente> fila = dao.ListarFila();
                Paciente paciente = fila.FirstOrDefault(p => p.Id == id);

                if (paciente == null)
                {
                    Console.WriteLine("Paciente não encontrado!");
                }
                else
                {
                    Console.WriteLine($"\nDados atuais: {paciente}\n");

                    Console.Write("Novo nome (Enter para manter): ");
                    string novoNome = Console.ReadLine();
                    if (string.IsNullOrEmpty(novoNome))
                        novoNome = paciente.Nome;

                    Console.Write("Nova idade (Enter para manter): ");
                    string novaIdadeStr = Console.ReadLine();
                    int novaIdade = paciente.Idade;
                    if (!string.IsNullOrEmpty(novaIdadeStr) && int.TryParse(novaIdadeStr, out int tempIdade))
                        novaIdade = tempIdade;

                    if (dao.AlterarDados(id, novoNome, novaIdade))
                    {
                        Console.WriteLine("\nDados alterados com sucesso!");
                    }
                    else
                    {
                        Console.WriteLine("\nFalha ao alterar dados no banco de dados.");
                    }
                }

                Console.ReadKey();
            }
        }
    }
}