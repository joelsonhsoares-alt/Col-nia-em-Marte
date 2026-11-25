using System;

class Program
{
    static void Main()
    {
        // Mapa 8x8:
        // "." = Planicie (--)
        // "~" = Gelo (~~)
        // "^" = Minerio (^^)
        // "#" = Cratera (##)
        string[,] mapa = new string[8, 8]
        {
            { ".", "~", ".", "^", "^", ".", "~", "." },
            { "^", ".", ".", ".", "#", ".", ".", "^" },
            { ".", ".", "~", ".", ".", "~", ".", "." },
            { "#", ".", "^", ".", "~", "^", ".", "#" },
            { "#", ".", "^", "~", ".", "^", ".", "#" },
            { ".", ".", "~", ".", ".", "~", ".", "." },
            { "^", ".", ".", "#", ".", ".", ".", "^" },
            { ".", "~", ".", "^", "^", ".", "~", "." }
        };

        // Posicoes das bases (linhas 0..7 = 1..8, colunas 0..7 = A..H)
        // Jogador 1: B2 (1, 1) | Jogador 2: G7 (6, 6) | Jogador 3: G2 (1, 6) | Jogador 4: B7 (6, 1)
        int[] baseLinha = new int[4] { 1, 6, 1, 6 };
        int[] baseColuna = new int[4] { 1, 6, 6, 1 };

        // Jogadores registados (ate 50)
        string[] nomesRegistados = new string[50];
        int[] jogos = new int[50];
        int[] vitorias = new int[50];
        int[] empates = new int[50];
        int[] derrotas = new int[50];
        int totalRegistados = 0;

        // Estado do jogo atual
        bool jogoEmCurso = false;
        int[] jogadoresAtivos = new int[4];
        bool[] desistiu = new bool[4];
        int numJogadores = 0;
        int turnoAtual = 0;
        int ronda = 1;
        int construcoesNoTurno = 0;

        // Recursos e colonos dos jogadores no jogo atual
        int[] energia = new int[4];
        int[] agua = new int[4];
        int[] metal = new int[4];
        int[] colonos = new int[4];

        // Modulos construidos no mapa ("" = vazio, "S", "X", "H")
        string[,] modulos = new string[8, 8];
        int[,] donos = new int[8, 8];

        LimparTabuleiro(modulos, donos);

        while (true)
        {
            string? linha = Console.ReadLine();

            // Termina se a linha for nula, vazia ou so com espacos
            if (string.IsNullOrWhiteSpace(linha))
            {
                break;
            }

            string[] partes = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (partes.Length == 0)
            {
                break;
            }

            string comando = partes[0];

            // RJ <nome> -> Registar jogador
            if (comando == "RJ")
            {
                if (partes.Length != 2)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                string nome = partes[1];
                int pos = ProcurarJogadorRegistado(nomesRegistados, totalRegistados, nome);
                if (pos != -1)
                {
                    Console.WriteLine("Jogador existente.");
                    continue;
                }

                nomesRegistados[totalRegistados] = nome;
                jogos[totalRegistados] = 0;
                vitorias[totalRegistados] = 0;
                empates[totalRegistados] = 0;
                derrotas[totalRegistados] = 0;
                totalRegistados++;

                Console.WriteLine("Jogador registado com sucesso.");
            }
            // LJ -> Listar jogadores
            else if (comando == "LJ")
            {
                if (partes.Length != 1)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (totalRegistados == 0)
                {
                    Console.WriteLine("Sem jogadores registados.");
                    continue;
                }

                for (int i = 0; i < totalRegistados; i++)
                {
                    Console.WriteLine(nomesRegistados[i] + " " +
                                      jogos[i] + " " +
                                      vitorias[i] + " " +
                                      empates[i] + " " +
                                      derrotas[i]);
                }
            }
            // IJ <j1> <j2> [j3] [j4] -> Iniciar jogo (2 a 4 jogadores)
            else if (comando == "IJ")
            {
                if (partes.Length < 3 || partes.Length > 5)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (jogoEmCurso)
                {
                    Console.WriteLine("Existe um jogo em curso.");
                    continue;
                }

                int qtd = partes.Length - 1;
                int[] indicesTemp = new int[4];
                bool existeErro = false;

                for (int i = 0; i < qtd; i++)
                {
                    int idx = ProcurarJogadorRegistado(nomesRegistados, totalRegistados, partes[i + 1]);
                    if (idx == -1)
                    {
                        Console.WriteLine("Jogador inexistente.");
                        existeErro = true;
                        break;
                    }

                    for (int j = 0; j < i; j++)
                    {
                        if (indicesTemp[j] == idx)
                        {
                            Console.WriteLine("Jogador repetido.");
                            existeErro = true;
                            break;
                        }
                    }

                    if (existeErro)
                    {
                        break;
                    }

                    indicesTemp[i] = idx;
                }

                if (existeErro)
                {
                    continue;
                }

                LimparTabuleiro(modulos, donos);
                numJogadores = qtd;
                for (int i = 0; i < numJogadores; i++)
                {
                    jogadoresAtivos[i] = indicesTemp[i];
                    desistiu[i] = false;
                    energia[i] = 4;
                    agua[i] = 4;
                    metal[i] = 4;
                    colonos[i] = 0;
                }

                jogoEmCurso = true;
                turnoAtual = 0;
                ronda = 1;
                construcoesNoTurno = 0;

                Console.WriteLine("Jogo iniciado com sucesso.");
            }
            // DJ -> Detalhes do jogo (mapa e estado)
            else if (comando == "DJ")
            {
                if (partes.Length != 1)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (!jogoEmCurso)
                {
                    Console.WriteLine("Não existe jogo em curso.");
                    continue;
                }

                for (int r = 0; r < 8; r++)
                {
                    string linhaTexto = (r + 1) + ":";
                    for (int c = 0; c < 8; c++)
                    {
                        string celula = "";

                        if (modulos[r, c] != "" && donos[r, c] >= 0)
                        {
                            celula = modulos[r, c] + (donos[r, c] + 1);
                        }
                        else
                        {
                            bool eBaseAtiva = false;
                            for (int i = 0; i < numJogadores; i++)
                            {
                                if (!desistiu[i] && baseLinha[i] == r && baseColuna[i] == c)
                                {
                                    celula = "B" + (i + 1);
                                    eBaseAtiva = true;
                                    break;
                                }
                            }

                            if (!eBaseAtiva)
                            {
                                celula = mapa[r, c] + mapa[r, c];
                            }
                        }

                        linhaTexto = linhaTexto + " " + celula;
                    }
                    Console.WriteLine(linhaTexto);
                }

                Console.WriteLine("Ronda " + ronda + " - Vez: " + nomesRegistados[jogadoresAtivos[turnoAtual]]);

                for (int i = 0; i < numJogadores; i++)
                {
                    if (!desistiu[i])
                    {
                        Console.WriteLine("J" + (i + 1) + " " + nomesRegistados[jogadoresAtivos[i]] +
                                          " - E:" + energia[i] +
                                          " A:" + agua[i] +
                                          " M:" + metal[i] +
                                          " - Colonos: " + colonos[i]);
                    }
                }
            }
            // CM <jogador> <modulo> <coordenada> -> Construir modulo
            else if (comando == "CM")
            {
                if (partes.Length != 4)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (!jogoEmCurso)
                {
                    Console.WriteLine("Não existe jogo em curso.");
                    continue;
                }

                int jIdx = ProcurarJogadorAtivo(partes[1], nomesRegistados, jogadoresAtivos, desistiu, numJogadores);
                if (jIdx == -1)
                {
                    Console.WriteLine("Jogador não participa no jogo em curso.");
                    continue;
                }

                if (jIdx != turnoAtual)
                {
                    Console.WriteLine("Não é a vez do jogador.");
                    continue;
                }

                if (!CoordenadaValida(partes[3]))
                {
                    Console.WriteLine("Coordenada inválida.");
                    continue;
                }

                string tipoModulo = partes[2];
                if (tipoModulo != "S" && tipoModulo != "X" && tipoModulo != "H")
                {
                    Console.WriteLine("Módulo inválido.");
                    continue;
                }

                int col = partes[3][0] - 'A';
                int lin = partes[3][1] - '1';

                if (modulos[lin, col] != "")
                {
                    Console.WriteLine("Espaço ocupado.");
                    continue;
                }

                if (!LigadoAColonia(lin, col, jIdx, baseLinha, baseColuna, donos))
                {
                    Console.WriteLine("Espaço não ligado à colónia.");
                    continue;
                }

                if (!TerrenoCompativel(tipoModulo, mapa[lin, col]))
                {
                    Console.WriteLine("Terreno incompatível.");
                    continue;
                }

                if (construcoesNoTurno >= 2)
                {
                    Console.WriteLine("Limite de construções do turno atingido.");
                    continue;
                }

                bool temRecursos = true;
                if (metal[jIdx] < 2)
                {
                    temRecursos = false;
                }
                if (tipoModulo == "X" && energia[jIdx] < 1)
                {
                    temRecursos = false;
                }
                if (tipoModulo == "H" && agua[jIdx] < 2)
                {
                    temRecursos = false;
                }

                if (!temRecursos)
                {
                    Console.WriteLine("Recursos insuficientes.");
                    continue;
                }

                metal[jIdx] = metal[jIdx] - 2;
                if (tipoModulo == "X")
                {
                    energia[jIdx] = energia[jIdx] - 1;
                }
                if (tipoModulo == "H")
                {
                    agua[jIdx] = agua[jIdx] - 2;
                }

                modulos[lin, col] = tipoModulo;
                donos[lin, col] = jIdx;
                construcoesNoTurno++;

                Console.WriteLine("Módulo construído.");
            }
            // TR <jogador> <origem> <destino> -> Trocar 2 recursos por 1
            else if (comando == "TR")
            {
                if (partes.Length != 4)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (!jogoEmCurso)
                {
                    Console.WriteLine("Não existe jogo em curso.");
                    continue;
                }

                int jIdx = ProcurarJogadorAtivo(partes[1], nomesRegistados, jogadoresAtivos, desistiu, numJogadores);
                if (jIdx == -1)
                {
                    Console.WriteLine("Jogador não participa no jogo em curso.");
                    continue;
                }

                if (jIdx != turnoAtual)
                {
                    Console.WriteLine("Não é a vez do jogador.");
                    continue;
                }

                string origem = partes[2];
                string destino = partes[3];

                if ((origem != "E" && origem != "A" && origem != "M") ||
                    (destino != "E" && destino != "A" && destino != "M"))
                {
                    Console.WriteLine("Recurso inválido.");
                    continue;
                }

                if (origem == destino)
                {
                    Console.WriteLine("Os recursos têm de ser diferentes.");
                    continue;
                }

                int qtdOrigem = ObterRecurso(origem, energia[jIdx], agua[jIdx], metal[jIdx]);
                if (qtdOrigem < 2)
                {
                    Console.WriteLine("Recursos insuficientes.");
                    continue;
                }

                AlterarRecurso(origem, -2, ref energia[jIdx], ref agua[jIdx], ref metal[jIdx]);
                AlterarRecurso(destino, 1, ref energia[jIdx], ref agua[jIdx], ref metal[jIdx]);

                Console.WriteLine("Troca efetuada.");
            }
            // DM <jogador> <coordenada> -> Demolir modulo
            else if (comando == "DM")
            {
                if (partes.Length != 3)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (!jogoEmCurso)
                {
                    Console.WriteLine("Não existe jogo em curso.");
                    continue;
                }

                int jIdx = ProcurarJogadorAtivo(partes[1], nomesRegistados, jogadoresAtivos, desistiu, numJogadores);
                if (jIdx == -1)
                {
                    Console.WriteLine("Jogador não participa no jogo em curso.");
                    continue;
                }

                if (jIdx != turnoAtual)
                {
                    Console.WriteLine("Não é a vez do jogador.");
                    continue;
                }

                if (!CoordenadaValida(partes[2]))
                {
                    Console.WriteLine("Coordenada inválida.");
                    continue;
                }

                int col = partes[2][0] - 'A';
                int lin = partes[2][1] - '1';

                if (donos[lin, col] != jIdx || modulos[lin, col] == "")
                {
                    Console.WriteLine("Não existe módulo do jogador nesse espaço.");
                    continue;
                }

                modulos[lin, col] = "";
                donos[lin, col] = -1;
                metal[jIdx] = metal[jIdx] + 1;

                Console.WriteLine("Módulo demolido.");
            }
            // TT -> Terminar turno
            else if (comando == "TT")
            {
                if (partes.Length != 1)
                {
                    Console.WriteLine("Instrução inválida");
                    continue;
                }

                if (!jogoEmCurso)
                {
                    Console.WriteLine("Não existe jogo em curso.");
                    continue;
                }

                int prodEnergia = 1;
                int prodAgua = 1;
                int prodMetal = 1;
                int totalHabitats = 0;

                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (donos[r, c] == turnoAtual)
                        {
                            if (modulos[r, c] == "S")
                            {
                                prodEnergia = prodEnergia + 2;
                            }
                            else if (modulos[r, c] == "X")
                            {
                                if (mapa[r, c] == "~")
                                {
                                    prodAgua = prodAgua + 2;
                                }
                                else if (mapa[r, c] == "^")
                                {
                                    prodMetal = prodMetal + 2;
                                }
                            }
                            else if (modulos[r, c] == "H")
                            {
                                totalHabitats++;
                            }
                        }
                    }
                }

                if (ronda % 5 == 0)
                {
                    prodEnergia = prodEnergia / 2;
                }

                energia[turnoAtual] = energia[turnoAtual] + prodEnergia;
                agua[turnoAtual] = agua[turnoAtual] + prodAgua;
                metal[turnoAtual] = metal[turnoAtual] + prodMetal;

                int habitatsAtivos = totalHabitats;
                if (energia[turnoAtual] < habitatsAtivos)
                {
                    habitatsAtivos = energia[turnoAtual];
                }
                if (agua[turnoAtual] < habitatsAtivos)
                {
                    habitatsAtivos = agua[turnoAtual];
                }
                if (habitatsAtivos < 0)
                {
                    habitatsAtivos = 0;
                }

                energia[turnoAtual] = energia[turnoAtual] - habitatsAtivos;
                agua[turnoAtual] = agua[turnoAtual] - habitatsAtivos;
                colonos[turnoAtual] = colonos[turnoAtual] + habitatsAtivos;

                Console.WriteLine("Turno terminado. Produção: E+" + prodEnergia +
                                  " A+" + prodAgua +
                                  " M+" + prodMetal +
                                  ". Habitats ativos: " + habitatsAtivos + " de " + totalHabitats + ".");

                if (colonos[turnoAtual] >= 15)
                {
                    int idxVencedor = jogadoresAtivos[turnoAtual];
                    vitorias[idxVencedor]++;

                    for (int i = 0; i < numJogadores; i++)
                    {
                        if (!desistiu[i])
                        {
                            jogos[jogadoresAtivos[i]]++;
                            if (i != turnoAtual)
                            {
                                derrotas[jogadoresAtivos[i]]++;
                            }
                        }
                    }

                    Console.WriteLine("Vitória de " + nomesRegistados[idxVencedor] + ".");
                    jogoEmCurso = false;
                    continue;
                }

                int proximo = (turnoAtual + 1) % numJogadores;
                while (desistiu[proximo])
                {
                    proximo = (proximo + 1) % numJogadores;
                }

                if (proximo <= turnoAtual)
                {
                    ronda++;
                }

                turnoAtual = proximo;
                construcoesNoTurno = 0;

                Console.WriteLine("Novo turno do jogador " + nomesRegistados[jogadoresAtivos[turnoAtual]] + ".");
            }
            else
            {
                Console.WriteLine("Instrução inválida");
            }
        }
    }

    static void LimparTabuleiro(string[,] modulos, int[,] donos)
    {
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                modulos[r, c] = "";
                donos[r, c] = -1;
            }
        }
    }

    static int ProcurarJogadorRegistado(string[] nomes, int total, string alvo)
    {
        for (int i = 0; i < total; i++)
        {
            if (nomes[i] == alvo)
            {
                return i;
            }
        }
        return -1;
    }

    static int ProcurarJogadorAtivo(string nome, string[] nomesRegistados, int[] jogadoresAtivos, bool[] desistiu, int numJogadores)
    {
        for (int i = 0; i < numJogadores; i++)
        {
            if (!desistiu[i] && nomesRegistados[jogadoresAtivos[i]] == nome)
            {
                return i;
            }
        }
        return -1;
    }

    static bool CoordenadaValida(string texto)
    {
        if (texto.Length != 2)
        {
            return false;
        }

        char letra = texto[0];
        char numero = texto[1];

        bool letraOk = (letra >= 'A' && letra <= 'H');
        bool numeroOk = (numero >= '1' && numero <= '8');

        return letraOk && numeroOk;
    }

    static bool LigadoAColonia(int lin, int col, int jIdx, int[] baseLinha, int[] baseColuna, int[,] donos)
    {
        int[] dLin = new int[4] { -1, 1, 0, 0 };
        int[] dCol = new int[4] { 0, 0, -1, 1 };

        for (int k = 0; k < 4; k++)
        {
            int novaLin = lin + dLin[k];
            int novaCol = col + dCol[k];

            if (novaLin >= 0 && novaLin < 8 && novaCol >= 0 && novaCol < 8)
            {
                if (novaLin == baseLinha[jIdx] && novaCol == baseColuna[jIdx])
                {
                    return true;
                }
                if (donos[novaLin, novaCol] == jIdx)
                {
                    return true;
                }
            }
        }

        return false;
    }

    static bool TerrenoCompativel(string modulo, string terreno)
    {
        if (terreno == "#")
        {
            return false;
        }
        if (modulo == "S")
        {
            return terreno == ".";
        }
        if (modulo == "X")
        {
            return terreno == "~" || terreno == "^";
        }
        if (modulo == "H")
        {
            return terreno == ".";
        }
        return false;
    }

    static int ObterRecurso(string tipo, int e, int a, int m)
    {
        if (tipo == "E") return e;
        if (tipo == "A") return a;
        if (tipo == "M") return m;
        return 0;
    }

    static void AlterarRecurso(string tipo, int valor, ref int e, ref int a, ref int m)
    {
        if (tipo == "E")
        {
            e = e + valor;
        }
        else if (tipo == "A")
        {
            a = a + valor;
        }
        else if (tipo == "M")
        {
            m = m + valor;
        }
    }
}