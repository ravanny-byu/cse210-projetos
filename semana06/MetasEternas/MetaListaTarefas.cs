using System;

public class MetaListaTarefas : Meta
{
    private int _quantidadeConcluida;
    private int _alvo;
    private int _bonus;

    public MetaListaTarefas(string nome, string descricao, int pontos, int alvo, int bonus, int quantidadeConcluida = 0)
        : base(nome, descricao, pontos)
    {
        _alvo = alvo;
        _bonus = bonus;
        _quantidadeConcluida = quantidadeConcluida;
    }

    public override int RegistrarEvento()
    {
        _quantidadeConcluida++;
        int pontosGanhos = ObterPontosBase();

        if (_quantidadeConcluida == _alvo)
        {
            pontosGanhos += _bonus;
            Console.WriteLine($"\n*** PARABÉNS! Você atingiu o alvo e ganhou um bônus de {_bonus} pontos! ***");
        }

        return pontosGanhos;
    }

    public override bool EstaConcluida() => _quantidadeConcluida >= _alvo;

    public override string ObterDetalhesString()
    {
        string barra = GerarBarraProgresso();
        return $"{base.ObterDetalhesString()} -- Concluída {_quantidadeConcluida}/{_alvo} vezes {barra}";
    }

    private string GerarBarraProgresso()
    {
        int totalBlocos = 10;
        double proporcao = Math.Min(1.0, (double)_quantidadeConcluida / _alvo);
        int preenchidos = (int)(proporcao * totalBlocos);
        return $"[{new string('#', preenchidos)}{new string('-', totalBlocos - preenchidos)}]";
    }

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaListaTarefas:{ObterNome()}|{ObterDescricao()}|{ObterPontosBase()}|{_bonus}|{_alvo}|{_quantidadeConcluida}";
    }
}