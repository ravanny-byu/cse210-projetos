using System;
using System.Collections.Generic;

public class Atividade
{
    private string _nome;
    private string _descricao;
    private int _duracao;

    public Atividade(string nome, string descricao)
    {
        _nome = nome;
        _descricao = descricao;
    }

    public int GetDuracao()
    {
        return _duracao;
    }

    public string GetNome()
    {
        return _nome;
    }

    public void ExibirMensagemInicial()
    {
        Console.Clear();
        Console.WriteLine($"Bem-vindo à {_nome}.");
        Console.WriteLine();
        Console.WriteLine(_descricao);
        Console.WriteLine();
        Console.Write("Quanto tempo, em segundos, você gostaria que esta sessão durasse? ");

        while (!int.TryParse(Console.ReadLine(), out _duracao) || _duracao <= 0)
        {
            Console.Write("Por favor, digite um número inteiro positivo de segundos: ");
        }

        Console.Clear();
        Console.WriteLine("Prepare-se...");
        MostrarSpinner(4);
    }

    public void ExibirMensagemFinal()
    {
        Console.WriteLine();
        Console.WriteLine("Muito bem!!");
        MostrarSpinner(3);
        Console.WriteLine();
        Console.WriteLine($"Você concluiu mais {_duracao} segundos da {_nome}.");
        MostrarSpinner(4);
    }

    public void MostrarSpinner(int segundos)
    {
        List<string> simbolos = new List<string> { "|", "/", "-", "\\" };
        DateTime horaFinal = DateTime.Now.AddSeconds(segundos);
        int i = 0;

        while (DateTime.Now < horaFinal)
        {
            string s = simbolos[i % simbolos.Count];
            Console.Write(s);
            Thread.Sleep(250);
            Console.Write("\b \b");
            i++;
        }
    }

    public void MostrarContagemRegressiva(int segundos)
    {
        for (int i = segundos; i > 0; i--)
        {
            Console.Write(i);
            Thread.Sleep(1000);

            if (i >= 10)
            {
                Console.Write("\b\b  \b\b");
            }
            else
            {
                Console.Write("\b \b");
            }
        }
    }
}