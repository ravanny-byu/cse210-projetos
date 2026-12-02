using System;
using System.Collections.Generic;
using System.IO;

public class GerenciadorMetas
{
    private List<Meta> _metas;
    private int _pontuacao;

    public GerenciadorMetas()
    {
        _metas = new List<Meta>();
        _pontuacao = 0;
    }

    public void Iniciar()
    {
        string escolha = "";

        while (escolha != "6")
        {
            ExibirInformacoesJogador();

            Console.WriteLine("Opções do Menu:");
            Console.WriteLine("  1. Criar Nova Meta");
            Console.WriteLine("  2. Listar Metas");
            Console.WriteLine("  3. Salvar Metas");
            Console.WriteLine("  4. Carregar Metas");
            Console.WriteLine("  5. Registrar Evento");
            Console.WriteLine("  6. Sair");
            Console.Write("Selecione uma opção do menu: ");
            escolha = Console.ReadLine();

            Console.WriteLine();

            switch (escolha)
            {
                case "1":
                    CriarMeta();
                    break;
                case "2":
                    ListarDetalhesMetas();
                    break;
                case "3":
                    SalvarMetas();
                    break;
                case "4":
                    CarregarMetas();
                    break;
                case "5":
                    RegistrarEvento();
                    break;
                case "6":
                    Console.WriteLine("Até logo! Continue firme na sua Missão Eterna.");
                    break;
                default:
                    Console.WriteLine("Opção inválida. Tente novamente.");
                    break;
            }
        }
    }

    private void ExibirInformacoesJogador()
    {
        int nivel = (_pontuacao / 1000) + 1;
        string titulo = ObterTituloNivel(nivel);

        Console.WriteLine($"\n==============================================");
        Console.WriteLine($" Pontuação: {_pontuacao} pts | Nível {nivel}: {titulo}");
        Console.WriteLine($"==============================================\n");
    }

    private string ObterTituloNivel(int nivel)
    {
        return nivel switch
        {
            1 => "Aprendiz da Jornada",
            2 => "Caminhante Fiel",
            3 => "Guardião da Disciplina",
            4 => "Mestre das Virtudes",
            5 => "Unicórnio Ninja Nível 5",
            _ => "Lenda Eterna"
        };
    }

    private void CriarMeta()
    {
        Console.WriteLine("Os tipos de metas são:");
        Console.WriteLine("  1. Meta Simples");
        Console.WriteLine("  2. Meta Eterna");
        Console.WriteLine("  3. Meta de Lista de Tarefas");
        Console.Write("Qual tipo de meta você gostaria de criar? ");
        string tipo = Console.ReadLine();

        Console.Write("Qual é o nome da sua meta? ");
        string nome = Console.ReadLine();

        Console.Write("Qual é uma breve descrição dela? ");
        string descricao = Console.ReadLine();

        Console.Write("Qual é a quantidade de pontos associada a esta meta? ");
        int pontos = int.Parse(Console.ReadLine());

        if (tipo == "1")
        {
            _metas.Add(new MetaSimples(nome, descricao, pontos));
        }
        else if (tipo == "2")
        {
            _metas.Add(new MetaEterna(nome, descricao, pontos));
        }
        else if (tipo == "3")
        {
            Console.Write("Quantas vezes esta meta precisa ser concluída para ganhar um bônus? ");
            int alvo = int.Parse(Console.ReadLine());

            Console.Write("Qual é o bônus por concluir todas as vezes? ");
            int bonus = int.Parse(Console.ReadLine());

            _metas.Add(new MetaListaTarefas(nome, descricao, pontos, alvo, bonus));
        }
        else
        {
            Console.WriteLine("Tipo de meta inválido.");
        }
    }

    private void ListarDetalhesMetas()
    {
        Console.WriteLine("As metas são:");
        if (_metas.Count == 0)
        {
            Console.WriteLine("  (Nenhuma meta cadastrada ainda)");
            return;
        }

        for (int i = 0; i < _metas.Count; i++)
        {
            // Chamada polimórfica de ObterDetalhesString()
            Console.WriteLine($"{i + 1}. {_metas[i].ObterDetalhesString()}");
        }
    }

    private void RegistrarEvento()
    {
        if (_metas.Count == 0)
        {
            Console.WriteLine("Não há metas cadastradas para registrar.");
            return;
        }

        Console.WriteLine("As metas são:");
        for (int i = 0; i < _metas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {_metas[i].ObterNome()}");
        }

        Console.Write("Qual meta você concluiu? ");
        int indice = int.Parse(Console.ReadLine()) - 1;

        if (indice >= 0 && indice < _metas.Count)
        {
            int nivelAnterior = (_pontuacao / 1000) + 1;

            // Chamada polimórfica: cada subclasse executa sua própria regra de pontuação
            int pontosGanhos = _metas[indice].RegistrarEvento();
            _pontuacao += pontosGanhos;

            Console.WriteLine($"Parabéns! Você ganhou {pontosGanhos} pontos!");
            Console.WriteLine($"Agora você tem {_pontuacao} pontos.");

            int nivelAtual = (_pontuacao / 1000) + 1;
            if (nivelAtual > nivelAnterior)
            {
                Console.WriteLine($"\n>>> SUBIU DE NÍVEL! Você alcançou o Nível {nivelAtual}: {ObterTituloNivel(nivelAtual)}! <<<");
            }
        }
        else
        {
            Console.WriteLine("Número de meta inválido.");
        }
    }

    private void SalvarMetas()
    {
        Console.Write("Qual é o nome do arquivo para salvar as metas? ");
        string nomeArquivo = Console.ReadLine();

        using (StreamWriter arquivoSaida = new StreamWriter(nomeArquivo))
        {
            arquivoSaida.WriteLine(_pontuacao);

            foreach (Meta meta in _metas)
            {
                // Chamada polimórfica de ObterRepresentacaoEmTexto()
                arquivoSaida.WriteLine(meta.ObterRepresentacaoEmTexto());
            }
        }

        Console.WriteLine("Metas salvas com sucesso!");
    }

    private void CarregarMetas()
    {
        Console.Write("Qual é o nome do arquivo de metas? ");
        string nomeArquivo = Console.ReadLine();

        if (!File.Exists(nomeArquivo))
        {
            Console.WriteLine("Arquivo não encontrado.");
            return;
        }

        string[] linhas = File.ReadAllLines(nomeArquivo);
        _metas.Clear();
        _pontuacao = int.Parse(linhas[0]);

        for (int i = 1; i < linhas.Length; i++)
        {
            string[] partesPrincipais = linhas[i].Split(':');
            string tipoMeta = partesPrincipais[0];
            string[] dados = partesPrincipais[1].Split('|');

            if (tipoMeta == "MetaSimples")
            {
                _metas.Add(new MetaSimples(
                    dados[0],
                    dados[1],
                    int.Parse(dados[2]),
                    bool.Parse(dados[3])
                ));
            }
            else if (tipoMeta == "MetaEterna")
            {
                _metas.Add(new MetaEterna(
                    dados[0],
                    dados[1],
                    int.Parse(dados[2])
                ));
            }
            else if (tipoMeta == "MetaListaTarefas")
            {
                _metas.Add(new MetaListaTarefas(
                    dados[0],
                    dados[1],
                    int.Parse(dados[2]),
                    int.Parse(dados[4]),
                    int.Parse(dados[3]),
                    int.Parse(dados[5])
                ));
            }
        }

        Console.WriteLine("Metas carregadas com sucesso!");
    }
}