using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp2
{
    internal class Aluno
    {
        public string RA;
        public string Nome;
        public double NotaProva;
        public double NotaTrabalho;
        public double NotaFinal;
        public void ReceberDados()
        {
            Console.Write("Digite o RA: ");
            RA = Console.ReadLine();

            Console.Write("Digite o Nome: ");
            Nome = Console.ReadLine();

            Console.Write("Digite a Nota da Prova: ");
            NotaProva = double.Parse(Console.ReadLine());

            Console.Write("Digite a Nota do Trabalho: ");
            NotaTrabalho = double.Parse(Console.ReadLine());


        }
    }
}

