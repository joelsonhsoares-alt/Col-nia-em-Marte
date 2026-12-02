using System;
using System.Collections.Generic;

namespace ColoniaMarte
{
    public class JogoView
    {
        public void MostrarMensagem(string mensagem)
        {
            Console.WriteLine(mensagem);
        }

        public void MostrarJogadoresRegistados(List<Jogador> jogadores)
        {
            if (jogadores.Count == 0)
            {
                Console.WriteLine("Sem jogadores registados.");
                return;
            }

            foreach (Jogador j in jogadores)
            {
                Console.WriteLine($"{j.Nome} {j.Jogos} {j.Vitorias} {j.Empates} {j.Derrotas}");
            }
        }

        public void MostrarDetalhesJogo(EstadoJogo estado)
        {
            // Cabeçalho das colunas
            Console.WriteLine("   A  B  C  D  E  F  G  H");

            for (int l = 0; l < 8; l++)
            {
                Console.Write((l + 1) + ":");
                for (int c = 0; c < 8; c++)
                {
                    string celula = estado.Terreno[l, c];

                    // Verifica se há uma Base ativa nesta casa
                    for (int i = 0; i < estado.JogadoresAtivos.Count; i++)
                    {
                        JogadorPartida jp = estado.JogadoresAtivos[i];
                        if (!jp.Desistiu && jp.BaseLinha == l && jp.BaseColuna == c)
                        {
                            celula = "B" + jp.NumeroJogador;
                        }
                    }

                    // Verifica se há um módulo construído nesta casa
                    if (!string.IsNullOrEmpty(estado.Modulos[l, c]))
                    {
                        celula = estado.Modulos[l, c] + estado.Donos[l, c];
                    }

                    Console.Write(" " + celula);
                }
                Console.WriteLine();
            }

            JogadorPartida atual = estado.JogadoresAtivos[estado.TurnoAtual];
            Console.WriteLine($"Ronda {estado.Ronda} - Vez: {atual.Perfil.Nome}");

            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                string estadoTexto = jp.Desistiu
                    ? "Desistiu"
                    : $"E:{jp.Energia} A:{jp.Agua} M:{jp.Metal} - Colonos: {jp.Colonos}";
                Console.WriteLine($"J{jp.NumeroJogador} {jp.Perfil.Nome} - {estadoTexto}");
            }
        }
    }
}