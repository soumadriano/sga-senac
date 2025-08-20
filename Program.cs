using SGA.Data;
using SGA.Models;
using SGA.Services;
using System;

namespace SGA
{
    class Program
    {
        static void Main(string[] args)
        {
            Conexao.TestarConexao(); // Testa a conexão com o MySQL

            while (true)
            {
                Console.WriteLine("\n=== 🏫 SISTEMA DE GESTÃO DE ALUNOS (SGA) ===");
                Console.WriteLine("1 - Cadastrar Aluno");
                Console.WriteLine("2 - Listar Alunos");
                Console.WriteLine("3 - Atualizar Aluno");
                Console.WriteLine("4 - Remover Aluno");
                Console.WriteLine("5 - Gerar Relatório");
                Console.WriteLine("6 - Sair");
                Console.Write("Escolha uma opção: ");

                var opcao = Console.ReadLine();

                switch (opcao)
                {
                    case "1":
                        CadastrarAluno();
                        break;
                    case "2":
                        ListarAlunos();
                        break;
                    case "3":
                        AtualizarAluno();
                        break;
                    case "4":
                        RemoverAluno();
                        break;
                    case "5":
                        RelatorioService.GerarRelatorio();
                        break;
                    case "6":
                        Console.WriteLine("Saindo...");
                        return;
                    default:
                        Console.WriteLine("❌ Opção inválida!");
                        break;
                }
            }
        }

        // Métodos auxiliares
        static void CadastrarAluno()
        {
            Console.WriteLine("\n📝 CADASTRAR ALUNO:");
            var aluno = new Aluno();

            Console.Write("Nome: ");
            aluno.Nome = Console.ReadLine();

            Console.Write("CPF (apenas números): ");
            aluno.CPF = Console.ReadLine();

            Console.Write("Endereço: ");
            aluno.Endereco = Console.ReadLine();

            Console.Write("Telefone: ");
            aluno.Telefone = Console.ReadLine();

            AlunoDAO.AdicionarAluno(aluno);
            Console.WriteLine("✅ Aluno cadastrado com sucesso!");
        }

        static void ListarAlunos()
        {
            Console.WriteLine("\n📋 LISTA DE ALUNOS:");
            var alunos = AlunoDAO.ListarAlunos();
            foreach (var aluno in alunos)
            {
                Console.WriteLine($"ID: {aluno.Id} | Nome: {aluno.Nome} | CPF: {aluno.CPF}");
            }
        }

        static void AtualizarAluno()
        {
            Console.WriteLine("\n✏️ ATUALIZAR ALUNO:");
            ListarAlunos();

            Console.Write("Digite o ID do aluno: ");
            int id = int.Parse(Console.ReadLine());

            var aluno = new Aluno { Id = id };

            Console.Write("Novo Nome: ");
            aluno.Nome = Console.ReadLine();

            Console.Write("Novo CPF: ");
            aluno.CPF = Console.ReadLine();

            Console.Write("Novo Endereço: ");
            aluno.Endereco = Console.ReadLine();

            Console.Write("Novo Telefone: ");
            aluno.Telefone = Console.ReadLine();

            AlunoDAO.AtualizarAluno(aluno);
            Console.WriteLine("✅ Aluno atualizado!");
        }

        static void RemoverAluno()
        {
            Console.WriteLine("\n❌ REMOVER ALUNO:");
            ListarAlunos();

            Console.Write("Digite o ID do aluno a ser removido: ");
            int id = int.Parse(Console.ReadLine());

            AlunoDAO.RemoverAluno(id);
            Console.WriteLine("✅ Aluno removido!");
        }
    }
}