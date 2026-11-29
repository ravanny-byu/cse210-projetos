using System;

/*
 * Criatividade e Recursos Além dos Requisitos:
 * 1. Seleção sem repetição: As atividades de Reflexão e Listagem mantêm listas de
 *    mensagens e perguntas disponíveis, garantindo que nenhum item seja repetido até
 *    que todos tenham sido exibidos pelo menos uma vez antes de reiniciar o ciclo.
 * 2. Registro de estatísticas da sessão: O programa contabiliza quantas vezes cada
 *    atividade foi concluída e o tempo total (em segundos) dedicado à introspecção,
 *    exibindo um resumo atualizado no menu principal e ao encerrar o aplicativo.
 */

class Program
{
    static void Main(string[] args)
    {
        AtividadeRespiracao respiracao = new AtividadeRespiracao();
        AtividadeReflexao reflexao = new AtividadeReflexao();
        AtividadeListagem listagem = new AtividadeListagem();

        int qtdRespiracao = 0;
        int qtdReflexao = 0;
        int qtdListagem = 0;
        int tempoTotalSegundos = 0;

        string opcao = "";

        while (opcao != "4")
        {
            Console.Clear();
            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Iniciar atividade de respiração");
            Console.WriteLine("  2. Iniciar atividade de reflexão");
            Console.WriteLine("  3. Iniciar atividade de listagem");
            Console.WriteLine("  4. Sair");
            Console.WriteLine();
            Console.WriteLine($"Resumo da sessão: {qtdRespiracao + qtdReflexao + qtdListagem} atividade(s) concluída(s) ({tempoTotalSegundos}s no total)");
            Console.Write("Selecione uma opção do menu: ");

            opcao = Console.ReadLine();

            if (opcao == "1")
            {
                respiracao.Executar();
                qtdRespiracao++;
                tempoTotalSegundos += respiracao.GetDuracao();
            }
            else if (opcao == "2")
            {
                reflexao.Executar();
                qtdReflexao++;
                tempoTotalSegundos += reflexao.GetDuracao();
            }
            else if (opcao == "3")
            {
                listagem.Executar();
                qtdListagem++;
                tempoTotalSegundos += listagem.GetDuracao();
            }
            else if (opcao == "4")
            {
                Console.WriteLine();
                Console.WriteLine("Obrigado por dedicar um tempo para a introspecção hoje!");
                Console.WriteLine($"Total realizado: Respiração ({qtdRespiracao}x), Reflexão ({qtdReflexao}x), Listagem ({qtdListagem}x) - {tempoTotalSegundos} segundos.");
            }
            else
            {
                Console.WriteLine("Opção inválida. Pressione Enter para tentar novamente.");
                Console.ReadLine();
            }
        }
    }
}