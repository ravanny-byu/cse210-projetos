using System;

class Program
{
    static void Main(string[] args)
    {
        Tarefa tarefa1 = new Tarefa("Samuel Bennett", "Multiplicação");
        Console.WriteLine(tarefa1.ObterResumo());
        Console.WriteLine();

        TarefaMatematica tarefa2 = new TarefaMatematica("Roberto Rodriguez", "Frações", "7.3", "8-19");
        Console.WriteLine(tarefa2.ObterResumo());
        Console.WriteLine(tarefa2.ObterListaDeExercicios());
        Console.WriteLine();

        TarefaRedacao tarefa3 = new TarefaRedacao("Mary Waters", "História Europeia", "As Causas da Segunda Guerra Mundial");
        Console.WriteLine(tarefa3.ObterResumo());
        Console.WriteLine(tarefa3.ObterInformacoesRedacao());
    }
}
