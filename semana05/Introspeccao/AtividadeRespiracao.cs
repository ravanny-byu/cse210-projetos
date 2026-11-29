using System;

public class AtividadeRespiracao : Atividade
{
    public AtividadeRespiracao() : base(
        "Atividade de Respiração",
        "Esta atividade ajudará você a relaxar, inspirando e expirando lentamente. Limpe sua mente e concentre-se na sua respiração.")
    {
    }

    public void Executar()
    {
        ExibirMensagemInicial();

        DateTime horaFinal = DateTime.Now.AddSeconds(GetDuracao());

        while (DateTime.Now < horaFinal)
        {
            Console.WriteLine();
            Console.Write("Inspire... ");
            MostrarContagemRegressiva(4);

            if (DateTime.Now >= horaFinal)
            {
                break;
            }

            Console.WriteLine();
            Console.Write("Expire... ");
            MostrarContagemRegressiva(6);
            Console.WriteLine();
        }

        ExibirMensagemFinal();
    }
}