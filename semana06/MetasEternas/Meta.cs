using System;

public abstract class Meta
{
    private string _nomeCurto;
    private string _descricao;
    private int _pontos;

    public Meta(string nome, string descricao, int pontos)
    {
        _nomeCurto = nome;
        _descricao = descricao;
        _pontos = pontos;
    }

    public string ObterNome() => _nomeCurto;
    protected string ObterDescricao() => _descricao;
    protected int ObterPontosBase() => _pontos;

    // Métodos polimórficos que cada subclasse implementa à sua maneira
    public abstract int RegistrarEvento();
    public abstract bool EstaConcluida();
    public abstract string ObterRepresentacaoEmTexto();

    public virtual string ObterDetalhesString()
    {
        string caixaStatus = EstaConcluida() ? "[X]" : "[ ]";
        return $"{caixaStatus} {_nomeCurto} ({_descricao})";
    }
}