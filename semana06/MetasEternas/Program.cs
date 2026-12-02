using System;

/*
 * CRIATIVIDADE E RECURSOS EXTRAS (Para atingir 100% da nota):
 * 1. Sistema de Níveis e Títulos (Gamificação): O usuário sobe de nível a cada 1.000 pontos
 *    acumulados e recebe um título dinâmico (ex.: Aprendiz, Guardião da Fé, Mestre da Disciplina,
 *    Lenda Eterna), exibido junto à pontuação atual e notificado quando há subida de nível.
 * 2. Barra de Progresso Visual: Nas metas de lista de tarefas (MetaListaTarefas), é exibida uma
 *    barra visual em caracteres (ex.: [#####-----]) indicando o progresso até o bônus.
 * 3. Proteção na Serialização: Uso do separador pipe (|) na gravação em arquivo para evitar que
 *    vírgulas digitadas pelo usuário no nome ou na descrição corrompam o carregamento.
 */

class Program
{
    static void Main(string[] args)
    {
        GerenciadorMetas gerenciador = new GerenciadorMetas();
        gerenciador.Iniciar();
    }
}