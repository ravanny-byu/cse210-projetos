using System;
using System.Collections.Generic;

public class AtividadeListagem : Atividade
{
    private int _contador;
    private List<string> _mensagens;
    private List<string> _mensagensDisponiveis;
    private Random _aleatorio;

    public AtividadeListagem() : base(
        "Atividade de Listagem",
        "Esta atividade ajudará você a refletir sobre as coisas boas da sua vida, fazendo com que você liste o máximo de coisas que puder em uma determinada área.")
    {
        _aleatorio = new Random();

        _mensagens = new List<string>
        {
            "Quem são as pessoas que você aprecia?",
            "Quais são seus pontos fortes pessoais?",
            "Quem são as pessoas que você ajudou esta semana?",
            "Quando você sentiu o Espírito Santo neste mês?",
            "Quem são alguns dos seus heróis pessoais?"
        };

        _mensagensDisponiveis = new List<string>(_mensagens);
    }

    private string ObterMensagemAleatoria()
    {
        if (_mensagensDisponiveis.Count == 0)
        {
            _mensagensDisponiveis = new List<string>(_mensagens);
        }

        int indice = _aleatorio.Next(_mensagensDisponiveis.Count);
        string escolhida = _mensagensDisponiveis[indice];
        _mensagensDisponiveis.RemoveAt(indice);
        return escolhida;
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        _contador = 0;

        Console.WriteLine();
        Console.WriteLine("Liste o máximo de respostas que puder para a seguinte pergunta:");
        Console.WriteLine($" --- {ObterMensagemAleatoria()} --- ");
        Console.Write("Você pode começar em: ");
        MostrarContagemRegressiva(5);
        Console.WriteLine();

        DateTime horaFinal = DateTime.Now.AddSeconds(GetDuracao());

        while (DateTime.Now < horaFinal)
        {
            Console.Write("> ");
            string resposta = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(resposta))
            {
                _contador++;
            }
        }

        Console.WriteLine($"Você listou {_contador} itens!");
        ExibirMensagemFinal();
    }
}