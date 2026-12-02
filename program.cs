using System;

class Program
{
    static void Main()
    {
        // '.' planície, '~' gelo, '^' minério, '#' cratera
        string[,] mapa = {
            { ".", "~", ".", "^", "^", ".", "~", "." },
            { "^", ".", ".", ".", "#", ".", ".", "^" },
            { ".", ".", "~", ".", ".", "~", ".", "." },
            { "#", ".", "^", ".", "~", "^", ".", "#" },
            { "#", ".", "^", "~", ".", "^", ".", "#" },
            { ".", ".", "~", ".", ".", "~", ".", "." },
            { "^", ".", ".", "#", ".", ".", ".", "^" },
            { ".", "~", ".", "^", "^", ".", "~", "." }
        };

        int[] bLin = { 1, 6, 1, 6 };
        int[] bCol = { 1, 6, 6, 1 };

        
        string[] reg = new string[50];
        int[] jog = new int[50];
        int[] vit = new int[50];
        int[] emp = new int[50];
        int[] der = new int[50];
        int nReg = 0;

       
        bool ativo = false;
        int[] atIdx = new int[4];
        int[] en = new int[4];
        int[] ag = new int[4];
        int[] me = new int[4];
        int[] col = new int[4];
        int nAt = 0;
        int vez = 0;
        int ronda = 1;
        int obras = 0;
        string[,] mod = new string[8, 8];
        int[,] dono = new int[8, 8];

        while (true)
        {
            string? linha = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(linha))
            {
                break;
            }

            string[] p = linha.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (p.Length == 0)
            {
                break;
            }

            string cmd = p[0];

            if (cmd == "RJ")
            {
                if (p.Length != 2) { Console.WriteLine("Instrução inválida"); continue; }
                if (Array.IndexOf(reg, p[1], 0, nReg) != -1) { Console.WriteLine("Jogador existente."); continue; }

                reg[nReg++] = p[1];
                Console.WriteLine("Jogador registado com sucesso.");
            }
            else if (cmd == "LJ")
            {
                if (p.Length != 1) { Console.WriteLine("Instrução inválida"); continue; }
                if (nReg == 0) { Console.WriteLine("Sem jogadores registados."); continue; }

                for (int i = 0; i < nReg; i++)
                {
                    Console.WriteLine($"{reg[i]} {jog[i]} {vit[i]} {emp[i]} {der[i]}");
                }
            }
            else if (cmd == "IJ")
            {
                if (p.Length < 3 || p.Length > 5) { Console.WriteLine("Instrução inválida"); continue; }
                if (ativo) { Console.WriteLine("Existe um jogo em curso."); continue; }

                int[] tmp = new int[p.Length - 1];
                bool ok = true;
                for (int i = 0; i < tmp.Length; i++)
                {
                    int idx = Array.IndexOf(reg, p[i + 1], 0, nReg);
                    if (idx == -1) { Console.WriteLine("Jogador inexistente."); ok = false; break; }
                    if (Array.IndexOf(tmp, idx, 0, i) != -1) { Console.WriteLine("Jogador repetido."); ok = false; break; }
                    tmp[i] = idx;
                }
                if (!ok) continue;

                LimparTabuleiro(mod, dono);
                nAt = tmp.Length;
                for (int i = 0; i < nAt; i++)
                {
                    atIdx[i] = tmp[i];
                    en[i] = 4;
                    ag[i] = 4;
                    me[i] = 4;
                    col[i] = 0;
                }

                ativo = true;
                vez = 0;
                ronda = 1;
                obras = 0;
                Console.WriteLine("Jogo iniciado com sucesso.");
            }
            else if (cmd == "DJ")
            {
                if (p.Length != 1) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                MostrarEstadoJogo(mapa, mod, dono, bLin, bCol, reg, atIdx, en, ag, me, col, nAt, vez, ronda);
            }
            else if (cmd == "CM")
            {
                if (p.Length != 4) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                int j = IndiceJogadorAtivo(p[1], reg, nReg, atIdx, nAt);
                if (j == -1) { Console.WriteLine("Jogador não participa no jogo em curso."); continue; }
                if (j != vez) { Console.WriteLine("Não é a vez do jogador."); continue; }
                if (!CoordOk(p[3])) { Console.WriteLine("Coordenada inválida."); continue; }
                if (p[2] != "S" && p[2] != "X" && p[2] != "H") { Console.WriteLine("Módulo inválido."); continue; }

                int c = p[3][0] - 'A';
                int r = p[3][1] - '1';
                if (mod[r, c] != "") { Console.WriteLine("Espaço ocupado."); continue; }
                if (!Ligado(r, c, j, bLin, bCol, dono)) { Console.WriteLine("Espaço não ligado à colónia."); continue; }
                if (!TerrenoOk(p[2], mapa[r, c])) { Console.WriteLine("Terreno incompatível."); continue; }
                if (obras >= 2) { Console.WriteLine("Limite de construções do turno atingido."); continue; }
                if (me[j] < 2 || (p[2] == "X" && en[j] < 1) || (p[2] == "H" && ag[j] < 2))
                {
                    Console.WriteLine("Recursos insuficientes.");
                    continue;
                }

                me[j] -= 2;
                if (p[2] == "X") en[j] -= 1;
                if (p[2] == "H") ag[j] -= 2;

                mod[r, c] = p[2];
                dono[r, c] = j;
                obras++;
                Console.WriteLine("Módulo construído.");
            }
            else if (cmd == "TR")
            {
                if (p.Length != 4) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                int j = IndiceJogadorAtivo(p[1], reg, nReg, atIdx, nAt);
                if (j == -1) { Console.WriteLine("Jogador não participa no jogo em curso."); continue; }
                if (j != vez) { Console.WriteLine("Não é a vez do jogador."); continue; }
                if (!RecursoValido(p[2]) || !RecursoValido(p[3])) { Console.WriteLine("Recurso inválido."); continue; }
                if (p[2] == p[3]) { Console.WriteLine("Os recursos têm de ser diferentes."); continue; }
                if (GetRec(p[2], en[j], ag[j], me[j]) < 2) { Console.WriteLine("Recursos insuficientes."); continue; }

                AddRec(p[2], -2, ref en[j], ref ag[j], ref me[j]);
                AddRec(p[3], 1, ref en[j], ref ag[j], ref me[j]);
                Console.WriteLine("Troca efetuada.");
            }
            else if (cmd == "DM")
            {
                if (p.Length != 3) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                int j = IndiceJogadorAtivo(p[1], reg, nReg, atIdx, nAt);
                if (j == -1) { Console.WriteLine("Jogador não participa no jogo em curso."); continue; }
                if (j != vez) { Console.WriteLine("Não é a vez do jogador."); continue; }
                if (!CoordOk(p[2])) { Console.WriteLine("Coordenada inválida."); continue; }

                int c = p[2][0] - 'A';
                int r = p[2][1] - '1';
                if (dono[r, c] != j) { Console.WriteLine("Não existe módulo do jogador nesse espaço."); continue; }

                mod[r, c] = "";
                dono[r, c] = -1;
                me[j] += 1;
                Console.WriteLine("Módulo demolido.");
            }
            else if (cmd == "TT")
            {
                if (p.Length != 1) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                int pe = 1, pa = 1, pm = 1, hab = 0;
                for (int r = 0; r < 8; r++)
                {
                    for (int c = 0; c < 8; c++)
                    {
                        if (dono[r, c] == vez)
                        {
                            if (mod[r, c] == "S") pe += 2;
                            else if (mod[r, c] == "X" && mapa[r, c] == "~") pa += 2;
                            else if (mod[r, c] == "X" && mapa[r, c] == "^") pm += 2;
                            else if (mod[r, c] == "H") hab++;
                        }
                    }
                }

                if (ronda % 5 == 0) pe /= 2;
                en[vez] += pe;
                ag[vez] += pa;
                me[vez] += pm;

                int ativos = Math.Min(hab, Math.Min(en[vez], ag[vez]));
                if (ativos < 0) ativos = 0;
                en[vez] -= ativos;
                ag[vez] -= ativos;
                col[vez] += ativos;

                Console.WriteLine($"Turno terminado. Produção: E+{pe} A+{pa} M+{pm}. Habitats ativos: {ativos} de {hab}.");

                if (col[vez] >= 15)
                {
                    RegistarVencedorUnico(vez, reg, atIdx, jog, vit, der, nAt);
                    Console.WriteLine($"Vitória de {reg[atIdx[vez]]}.");
                    ativo = false;
                    continue;
                }

                vez = (vez + 1) % nAt;
                if (vez == 0) ronda++;
                obras = 0;
                Console.WriteLine($"Novo turno do jogador {reg[atIdx[vez]]}.");
            }
            else if (cmd == "TJ")
            {
                if (p.Length != 1) { Console.WriteLine("Instrução inválida"); continue; }
                if (!ativo) { Console.WriteLine("Não existe jogo em curso."); continue; }

                TerminarPorMaiorColonos(reg, atIdx, col, jog, vit, emp, der, nAt);
                ativo = false;
            }
            else
            {
                Console.WriteLine("Instrução inválida");
            }
        }

        MostrarDicas();
    }

    static void LimparTabuleiro(string[,] mod, int[,] dono)
    {
        for (int r = 0; r < 8; r++)
        {
            for (int c = 0; c < 8; c++)
            {
                mod[r, c] = "";
                dono[r, c] = -1;
            }
        }
    }

    static void MostrarEstadoJogo(
        string[,] mapa, string[,] mod, int[,] dono, int[] bLin, int[] bCol,
        string[] reg, int[] atIdx, int[] en, int[] ag, int[] me, int[] col,
        int nAt, int vez, int ronda)
    {
        for (int r = 0; r < 8; r++)
        {
            string s = (r + 1) + ":";
            for (int c = 0; c < 8; c++)
            {
                string cel = mod[r, c] != "" ? mod[r, c] + (dono[r, c] + 1) :
                             (r == bLin[0] && c == bCol[0]) ? "B1" :
                             (r == bLin[1] && c == bCol[1]) ? "B2" :
                             mapa[r, c] + mapa[r, c];
                s += " " + cel;
            }
            Console.WriteLine(s);
        }

        Console.WriteLine($"Ronda {ronda} - Vez: {reg[atIdx[vez]]}");
        for (int i = 0; i < nAt; i++)
        {
            Console.WriteLine($"J{i + 1} {reg[atIdx[i]]} - E:{en[i]} A:{ag[i]} M:{me[i]} - Colonos: {col[i]}");
        }
    }

    static int IndiceJogadorAtivo(string nome, string[] reg, int nReg, int[] atIdx, int nAt)
    {
        int idxReg = Array.IndexOf(reg, nome, 0, nReg);
        if (idxReg == -1) return -1;
        return Array.IndexOf(atIdx, idxReg, 0, nAt);
    }

    static bool CoordOk(string s) => s.Length == 2 && s[0] >= 'A' && s[0] <= 'H' && s[1] >= '1' && s[1] <= '8';

    static bool Ligado(int r, int c, int j, int[] bLin, int[] bCol, int[,] dono)
    {
        int[] dr = { -1, 1, 0, 0 };
        int[] dc = { 0, 0, -1, 1 };
        for (int k = 0; k < 4; k++)
        {
            int nr = r + dr[k];
            int nc = c + dc[k];
            if (nr >= 0 && nr < 8 && nc >= 0 && nc < 8)
            {
                if ((nr == bLin[j] && nc == bCol[j]) || dono[nr, nc] == j) return true;
            }
        }
        return false;
    }

    static bool TerrenoOk(string m, string t) =>
        t != "#" && ((m == "S" && t == ".") || (m == "X" && (t == "~" || t == "^")) || (m == "H" && t == "."));

    static bool RecursoValido(string r) => r == "E" || r == "A" || r == "M";

    static int GetRec(string r, int e, int a, int m) => r == "E" ? e : r == "A" ? a : m;

    static void AddRec(string r, int d, ref int e, ref int a, ref int m)
    {
        if (r == "E") e += d;
        else if (r == "A") a += d;
        else m += d;
    }

    static void RegistarVencedorUnico(int vez, string[] reg, int[] atIdx, int[] jog, int[] vit, int[] der, int nAt)
    {
        vit[atIdx[vez]]++;
        for (int i = 0; i < nAt; i++)
        {
            jog[atIdx[i]]++;
            if (i != vez) der[atIdx[i]]++;
        }
    }

    static void TerminarPorMaiorColonos(
        string[] reg, int[] atIdx, int[] col, int[] jog, int[] vit, int[] emp, int[] der, int nAt)
    {
        int maxCol = col[0];
        for (int i = 1; i < nAt; i++)
        {
            if (col[i] > maxCol) maxCol = col[i];
        }

        int contagemMax = 0;
        int idxVencedor = -1;
        for (int i = 0; i < nAt; i++)
        {
            if (col[i] == maxCol)
            {
                contagemMax++;
                idxVencedor = i;
            }
        }

        for (int i = 0; i < nAt; i++)
        {
            jog[atIdx[i]]++;
        }

        if (contagemMax > 1)
        {
            for (int i = 0; i < nAt; i++)
            {
                if (col[i] == maxCol) emp[atIdx[i]]++;
                else der[atIdx[i]]++;
            }
            Console.WriteLine($"Jogo terminado em empate com {maxCol} colonos.");
        }
        else
        {
            vit[atIdx[idxVencedor]]++;
            for (int i = 0; i < nAt; i++)
            {
                if (i != idxVencedor) der[atIdx[i]]++;
            }
            Console.WriteLine($"Jogo terminado. Vencedor: {reg[atIdx[idxVencedor]]} com {maxCol} colonos.");
        }
    }

    static void MostrarDicas()
    {
        Console.WriteLine();
        Console.WriteLine(" Dicas de jogo ");
        Console.WriteLine(" Equilibra Energia e Agua para os Habitats crescerem no TT.");
        Console.WriteLine(" Gere bem o limite de 2 construcoes por turno e usa TR ou DM quando precisares.");
        Console.WriteLine(" O primeiro a chegar a 15 colonos no TT vence de imediato; se quiserem decidir por mais colonos no fim de uma ronda, usem TJ.");
    }
}
