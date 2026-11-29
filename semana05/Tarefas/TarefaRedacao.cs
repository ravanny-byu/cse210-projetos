public class TarefaRedacao : Tarefa
{
    private string _titulo;

    public TarefaRedacao(string nomeAluno, string topico, string titulo)
        : base(nomeAluno, topico)
    {
        _titulo = titulo;
    }

    public string ObterInformacoesRedacao()
    {
        string nomeAluno = GetNomeAluno();
        return $"{_titulo} por {nomeAluno}";
    }
}
