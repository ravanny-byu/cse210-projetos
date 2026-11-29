using System;
using System.Collections.Generic;

public class AtividadeReflexao : Atividade
{
    private List<string> _mensagens;
    private List<string> _perguntas;
    private List<string> _mensagensDisponiveis;
    private List<string> _perguntasDisponiveis;
    private Random _aleatorio;

    public AtividadeReflexao() : base(
        "Atividade de Reflexão",
        "Esta atividade ajudará você a refletir sobre momentos da sua vida em que você demonstrou força e resiliência. Isso ajudará você a reconhecer o poder que você tem e como pode usá-lo em outros aspectos da sua vida.")
    {
        _aleatorio = new Random();

        _mensagens = new List<string>
        {
            "Pense em uma ocasião em que você defendeu outra pessoa.",
            "Pense em uma ocasião em que você fez algo realmente difícil.",
            "Pense em uma ocasião em que você ajudou alguém necessitado.",
            "Pense em uma ocasião em que você fez algo verdadeiramente altruísta."
        };

        _perguntas = new List<string>
        {
            "Por que essa experiência foi significativa para você?",
            "Você já fez algo assim antes?",
            "Como você começou?",
            "Como você se sentiu quando terminou?",
            "O que tornou esse momento diferente de outras vezes em que você não teve tanto sucesso?",
            "Qual é a sua coisa favorita sobre essa experiência?",
            "O que você pode aprender com essa experiência que se aplica a outras situações?",
            "O que você aprendeu sobre si mesmo por meio dessa experiência?",
            "Como você pode manter essa experiência em mente no futuro?"
        };

        _mensagensDisponiveis = new List<string>(_mensagens);
        _perguntasDisponiveis = new List<string>(_perguntas);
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

    private string ObterPerguntaAleatoria()
    {
        if (_perguntasDisponiveis.Count == 0)
        {
            _perguntasDisponiveis = new List<string>(_perguntas);
        }

        int indice = _aleatorio.Next(_perguntasDisponiveis.Count);
        string escolhida = _perguntasDisponiveis[indice];
        _perguntasDisponiveis.RemoveAt(indice);
        return escolhida;
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        Console.WriteLine();
        Console.WriteLine("Considere a seguinte situação:");
        Console.WriteLine();
        Console.WriteLine($" --- {ObterMensagemAleatoria()} --- ");
        Console.WriteLine();
        Console.WriteLine("Quando tiver algo em mente, pressione Enter para continuar.");
        Console.ReadLine();

        Console.WriteLine("Agora pondere sobre cada uma das seguintes perguntas conforme elas se relacionam com esta experiência.");
        Console.Write("Você pode começar em: ");
        MostrarContagemRegressiva(5);
        Console.Clear();

        DateTime horaFinal = DateTime.Now.AddSeconds(GetDuracao());

        while (DateTime.Now < horaFinal)
        {
            Console.Write($"> {ObterPerguntaAleatoria()} ");
            MostrarSpinner(8);
            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}