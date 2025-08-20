using SGA.Data;
using SGA.Models;
using System;
using System.Collections.Generic;

namespace SGA.Services
{
    public static class RelatorioService
    {
        public static void GerarRelatorio()
        {
            var alunos = AlunoDAO.ListarAlunos();
            Console.WriteLine("\n📊 RELATÓRIO DE ALUNOS:");
            Console.WriteLine("==================================");
            foreach (var aluno in alunos)
            {
                Console.WriteLine($"ID: {aluno.Id}");
                Console.WriteLine($"Nome: {aluno.Nome}");
                Console.WriteLine($"CPF: {aluno.CPF}");
                Console.WriteLine($"Endereço: {aluno.Endereco}");
                Console.WriteLine($"Telefone: {aluno.Telefone}");
                Console.WriteLine("----------------------------------");
            }
            Console.WriteLine($"Total de alunos: {alunos.Count}");
        }
    }
}