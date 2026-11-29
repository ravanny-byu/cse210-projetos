public class Tarefa
{
    private string _nomeAluno;
    private string _topico;

    public Tarefa(string nomeAluno, string topico)
    {
        _nomeAluno = nomeAluno;
        _topico = topico;
    }

    public string GetNomeAluno()
    {
        return _nomeAluno;
    }

    public string GetTopico()
    {
        return _topico;
    }

    public string ObterResumo()
    {
        return $"{_nomeAluno} - {_topico}";
    }
}
