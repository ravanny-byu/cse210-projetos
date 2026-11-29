public class TarefaMatematica : Tarefa
{
    private string _secaoLivro;
    private string _problemas;

    public TarefaMatematica(string nomeAluno, string topico, string secaoLivro, string problemas)
        : base(nomeAluno, topico)
    {
        _secaoLivro = secaoLivro;
        _problemas = problemas;
    }

    public string ObterListaDeExercicios()
    {
        return $"Seção {_secaoLivro} Problemas {_problemas}";
    }
}
