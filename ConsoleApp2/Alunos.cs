using System;

class Aluno
{
    // Atributos
    public string RA;
    public string Nome;
    public double NotaProva;
    public double NotaTrabalho;
    public double NotaFinal;

    // Método para receber dados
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

    // Calcula média simples
    public void CalcularMedia()
    {
        NotaFinal = (NotaProva + NotaTrabalho) / 2.0;
    }

    // Calcula situação final
    public bool CalcularNotaFinal()
    {
        // Regra comum: média >= 60 aprovado direto
        if (NotaFinal >= 60)
        {
            Console.WriteLine("Aluno aprovado diretamente!");
            return true;
        }
        else
        {
            // Precisa calcular quanto falta para atingir 60 após prova final
            double notaNecessaria = 60 - NotaFinal;

            Console.WriteLine("Aluno precisa fazer prova final.");
            Console.WriteLine($"Nota necessária na prova final: {notaNecessaria:F2}");

            return false;
        }
    }


    public void ImprimirNotaFinal()
    {
        Console.WriteLine($"Nota final (média): {NotaFinal:F2}");
    }
}


