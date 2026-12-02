using System;

public class MetaSimples : Meta
{
    private bool _estaConcluida;

    public MetaSimples(string nome, string descricao, int pontos, bool estaConcluida = false)
        : base(nome, descricao, pontos)
    {
        _estaConcluida = estaConcluida;
    }

    public override int RegistrarEvento()
    {
        if (!_estaConcluida)
        {
            _estaConcluida = true;
            return ObterPontosBase();
        }
        
        Console.WriteLine("Esta meta simples já foi concluída anteriormente!");
        return 0;
    }

    public override bool EstaConcluida() => _estaConcluida;

    public override string ObterRepresentacaoEmTexto()
    {
        return $"MetaSimples:{ObterNome()}|{ObterDescricao()}|{ObterPontosBase()}|{_estaConcluida}";
    }
}