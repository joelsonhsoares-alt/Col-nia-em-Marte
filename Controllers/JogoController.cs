using System;
using System.Collections.Generic;

namespace ColoniaMarte
{
    public class JogoController
    {
        private EstadoJogo estado;
        private JogoView view;
        private JogadorController jogadorController;

        private readonly int[] baseLinhas = { 1, 6, 1, 6 };
        private readonly int[] baseColunas = { 1, 6, 6, 1 };

        public JogoController(EstadoJogo estado, JogoView view, JogadorController jogadorController)
        {
            this.estado = estado;
            this.view = view;
            this.jogadorController = jogadorController;
        }

        public void IniciarJogo(string[] nomes)
        {
            if (estado.JogoEmCurso)
            {
                view.MostrarMensagem("Existe um jogo em curso.");
                return;
            }

            if (nomes.Length < 2 || nomes.Length > 4)
            {
                view.MostrarMensagem("Número de jogadores inválido.");
                return;
            }

            List<Jogador> selecionados = new List<Jogador>();
            for (int i = 0; i < nomes.Length; i++)
            {
                Jogador j = jogadorController.ProcurarPorNome(nomes[i]);
                if (j == null)
                {
                    view.MostrarMensagem("Jogador inexistente.");
                    return;
                }
                if (selecionados.Contains(j))
                {
                    view.MostrarMensagem("Jogadores repetidos.");
                    return;
                }
                selecionados.Add(j);
            }

            LimparTabuleiro();
            estado.JogadoresAtivos.Clear();

            for (int i = 0; i < selecionados.Count; i++)
            {
                estado.JogadoresAtivos.Add(
                    new JogadorPartida(selecionados[i], i + 1, baseLinhas[i], baseColunas[i])
                );
            }

            estado.JogoEmCurso = true;
            estado.TurnoAtual = 0;
            estado.Ronda = 1;
            estado.ConstrucoesNoTurno = 0;

            view.MostrarMensagem($"Jogo iniciado. Vez de {estado.JogadoresAtivos[0].Perfil.Nome}.");
        }

        public void DetalhesJogo()
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }
            view.MostrarDetalhesJogo(estado);
        }

        public void ConstruirModulo(string nomeJogador, string tipo, string coord)
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            JogadorPartida atual = estado.JogadoresAtivos[estado.TurnoAtual];
            if (atual.Perfil.Nome != nomeJogador)
            {
                view.MostrarMensagem("Não é a vez do jogador.");
                return;
            }

            if (estado.ConstrucoesNoTurno >= 2)
            {
                view.MostrarMensagem("Limite de construções atingido.");
                return;
            }

            if (!ConverterCoordenada(coord, out int l, out int c))
            {
                view.MostrarMensagem("Posição inválida.");
                return;
            }

            if (EstaOcupado(l, c))
            {
                view.MostrarMensagem("Espaço ocupado.");
                return;
            }

            if (!EstaLigadoAColonia(atual, l, c))
            {
                view.MostrarMensagem("Espaço não ligado à colónia.");
                return;
            }

            string terreno = estado.Terreno[l, c];
            int custoE = 0, custoA = 0, custoM = 0;

            if (tipo == "S")
            {
                if (terreno != ".." && terreno != "^^")
                {
                    view.MostrarMensagem("Terreno incompatível.");
                    return;
                }
                custoM = 2;
            }
            else if (tipo == "X")
            {
                if (terreno != "~~" && terreno != "##")
                {
                    view.MostrarMensagem("Terreno incompatível.");
                    return;
                }
                custoM = 2;
                custoE = 1;
            }
            else if (tipo == "H")
            {
                if (terreno != "..")
                {
                    view.MostrarMensagem("Terreno incompatível.");
                    return;
                }
                custoM = 3;
                custoE = 1;
            }
            else
            {
                view.MostrarMensagem("Módulo inválido.");
                return;
            }

            if (atual.Energia < custoE || atual.Agua < custoA || atual.Metal < custoM)
            {
                view.MostrarMensagem("Recursos insuficientes.");
                return;
            }

            atual.Energia -= custoE;
            atual.Agua -= custoA;
            atual.Metal -= custoM;

            estado.Modulos[l, c] = tipo;
            estado.Donos[l, c] = atual.NumeroJogador;
            estado.ConstrucoesNoTurno++;

            view.MostrarMensagem("Módulo construído com sucesso.");
        }

        public void DemolirModulo(string nomeJogador, string coord)
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            JogadorPartida atual = estado.JogadoresAtivos[estado.TurnoAtual];
            if (atual.Perfil.Nome != nomeJogador)
            {
                view.MostrarMensagem("Não é a vez do jogador.");
                return;
            }

            if (!ConverterCoordenada(coord, out int l, out int c))
            {
                view.MostrarMensagem("Posição inválida.");
                return;
            }

            if (estado.Donos[l, c] != atual.NumeroJogador || string.IsNullOrEmpty(estado.Modulos[l, c]))
            {
                view.MostrarMensagem("Módulo inexistente ou não pertence ao jogador.");
                return;
            }

            string tipo = estado.Modulos[l, c];
            if (tipo == "S" || tipo == "X") atual.Metal += 1;
            else if (tipo == "H") atual.Metal += 1;

            estado.Modulos[l, c] = "";
            estado.Donos[l, c] = -1;

            view.MostrarMensagem("Módulo demolido com sucesso.");
        }

        public void TrocarRecursos(string nomeJogador, string recursoDar, int qtdDar, string recursoReceber)
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            JogadorPartida atual = estado.JogadoresAtivos[estado.TurnoAtual];
            if (atual.Perfil.Nome != nomeJogador)
            {
                view.MostrarMensagem("Não é a vez do jogador.");
                return;
            }

            if (qtdDar <= 0 || qtdDar % 2 != 0 || recursoDar == recursoReceber)
            {
                view.MostrarMensagem("Troca inválida.");
                return;
            }

            int ganho = qtdDar / 2;
            if (!RemoverRecurso(atual, recursoDar, qtdDar))
            {
                view.MostrarMensagem("Recursos insuficientes.");
                return;
            }

            AdicionarRecurso(atual, recursoReceber, ganho);
            view.MostrarMensagem("Troca efetuada com sucesso.");
        }

        public void TerminarTurno()
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            JogadorPartida atual = estado.JogadoresAtivos[estado.TurnoAtual];

            // 1. Produção da Base
            atual.Energia += 1;
            atual.Agua += 1;
            atual.Metal += 1;

            bool tempestade = (estado.Ronda % 4 == 0);
            int habitatsAtivos = 0;

            // 2. Produção dos Módulos
            for (int l = 0; l < 8; l++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (estado.Donos[l, c] == atual.NumeroJogador)
                    {
                        string mod = estado.Modulos[l, c];
                        string ter = estado.Terreno[l, c];

                        if (mod == "S")
                        {
                            int prod = (ter == "^^") ? 3 : 2;
                            if (tempestade) prod = Math.Max(1, prod - 1);
                            atual.Energia += prod;
                        }
                        else if (mod == "X")
                        {
                            if (ter == "~~") atual.Agua += 2;
                            else if (ter == "##") atual.Metal += 2;
                        }
                        else if (mod == "H")
                        {
                            habitatsAtivos++;
                        }
                    }
                }
            }

            // 3. Abastecimento dos Habitats
            for (int i = 0; i < habitatsAtivos; i++)
            {
                if (atual.Energia >= 1 && atual.Agua >= 1)
                {
                    atual.Energia -= 1;
                    atual.Agua -= 1;
                    atual.Colonos += 1;
                }
            }

            // 4. Vitória imediata aos 15 colonos
            if (atual.Colonos >= 15)
            {
                FinalizarPartidaComVencedor(atual);
                return;
            }

            AvancarParaProximoJogador();
        }

        public void Desistir(string nomeJogador)
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            JogadorPartida alvo = null;
            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (jp.Perfil.Nome == nomeJogador && !jp.Desistiu)
                {
                    alvo = jp;
                    break;
                }
            }

            if (alvo == null)
            {
                view.MostrarMensagem("Jogador inválido.");
                return;
            }

            alvo.Desistiu = true;
            alvo.Perfil.Jogos++;
            alvo.Perfil.Derrotas++;

            // Limpa módulos do jogador desistente
            for (int l = 0; l < 8; l++)
            {
                for (int c = 0; c < 8; c++)
                {
                    if (estado.Donos[l, c] == alvo.NumeroJogador)
                    {
                        estado.Modulos[l, c] = "";
                        estado.Donos[l, c] = -1;
                    }
                }
            }

            // Verifica se só sobrou 1 jogador ativo
            List<JogadorPartida> restantes = new List<JogadorPartida>();
            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (!jp.Desistiu) restantes.Add(jp);
            }

            if (restantes.Count == 1)
            {
                FinalizarPartidaComVencedor(restantes[0]);
                return;
            }

            view.MostrarMensagem($"{nomeJogador} desistiu.");
            if (estado.JogadoresAtivos[estado.TurnoAtual] == alvo)
            {
                AvancarParaProximoJogador();
            }
        }

        public void TerminarJogo()
        {
            if (!estado.JogoEmCurso)
            {
                view.MostrarMensagem("Não existe jogo em curso.");
                return;
            }

            int maxColonos = -1;
            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (!jp.Desistiu && jp.Colonos > maxColonos)
                {
                    maxColonos = jp.Colonos;
                }
            }

            List<JogadorPartida> lideres = new List<JogadorPartida>();
            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (!jp.Desistiu && jp.Colonos == maxColonos)
                {
                    lideres.Add(jp);
                }
            }

            if (lideres.Count == 1)
            {
                FinalizarPartidaComVencedor(lideres[0]);
            }
            else
            {
                foreach (JogadorPartida jp in estado.JogadoresAtivos)
                {
                    if (!jp.Desistiu)
                    {
                        jp.Perfil.Jogos++;
                        if (lideres.Contains(jp)) jp.Perfil.Empates++;
                        else jp.Perfil.Derrotas++;
                    }
                }
                estado.JogoEmCurso = false;
                view.MostrarMensagem("Jogo terminado em empate.");
            }
        }

        // --- Métodos Auxiliares ---

        private void AvancarParaProximoJogador()
        {
            estado.ConstrucoesNoTurno = 0;
            int total = estado.JogadoresAtivos.Count;

            for (int passo = 1; passo <= total; passo++)
            {
                int proximo = (estado.TurnoAtual + passo) % total;
                if (proximo <= estado.TurnoAtual)
                {
                    estado.Ronda++;
                }

                if (!estado.JogadoresAtivos[proximo].Desistiu)
                {
                    estado.TurnoAtual = proximo;
                    view.MostrarMensagem($"Turno terminado. Vez de {estado.JogadoresAtivos[proximo].Perfil.Nome}.");
                    return;
                }
            }
        }

        private void FinalizarPartidaComVencedor(JogadorPartida vencedor)
        {
            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (!jp.Desistiu)
                {
                    jp.Perfil.Jogos++;
                    if (jp == vencedor) jp.Perfil.Vitorias++;
                    else jp.Perfil.Derrotas++;
                }
            }

            estado.JogoEmCurso = false;
            view.MostrarMensagem($"Jogo terminado. Vencedor: {vencedor.Perfil.Nome}.");
        }

        private void LimparTabuleiro()
        {
            for (int l = 0; l < 8; l++)
            {
                for (int c = 0; c < 8; c++)
                {
                    estado.Modulos[l, c] = "";
                    estado.Donos[l, c] = -1;
                }
            }
        }

        private bool ConverterCoordenada(string coord, out int linha, out int coluna)
        {
            linha = -1;
            coluna = -1;
            if (string.IsNullOrEmpty(coord) || coord.Length != 2) return false;

            char colChar = char.ToUpper(coord[0]);
            char linChar = coord[1];

            if (colChar < 'A' || colChar > 'H' || linChar < '1' || linChar > '8') return false;

            coluna = colChar - 'A';
            linha = linChar - '1';
            return true;
        }

        private bool EstaOcupado(int l, int c)
        {
            if (!string.IsNullOrEmpty(estado.Modulos[l, c])) return true;

            foreach (JogadorPartida jp in estado.JogadoresAtivos)
            {
                if (!jp.Desistiu && jp.BaseLinha == l && jp.BaseColuna == c) return true;
            }
            return false;
        }

        private bool EstaLigadoAColonia(JogadorPartida jogador, int l, int c)
        {
            int[] dL = { -1, 1, 0, 0 };
            int[] dC = { 0, 0, -1, 1 };

            for (int i = 0; i < 4; i++)
            {
                int nl = l + dL[i];
                int nc = c + dC[i];

                if (nl >= 0 && nl < 8 && nc >= 0 && nc < 8)
                {
                    if (jogador.BaseLinha == nl && jogador.BaseColuna == nc) return true;
                    if (estado.Donos[nl, nc] == jogador.NumeroJogador && !string.IsNullOrEmpty(estado.Modulos[nl, nc]))
                        return true;
                }
            }
            return false;
        }

        private bool RemoverRecurso(JogadorPartida jp, string tipo, int qtd)
        {
            if (tipo == "E" && jp.Energia >= qtd) { jp.Energia -= qtd; return true; }
            if (tipo == "A" && jp.Agua >= qtd) { jp.Agua -= qtd; return true; }
            if (tipo == "M" && jp.Metal >= qtd) { jp.Metal -= qtd; return true; }
            return false;
        }

        private void AdicionarRecurso(JogadorPartida jp, string tipo, int qtd)
        {
            if (tipo == "E") jp.Energia += qtd;
            else if (tipo == "A") jp.Agua += qtd;
            else if (tipo == "M") jp.Metal += qtd;
        }
    }
}