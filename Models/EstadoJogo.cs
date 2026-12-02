using System.Collections.Generic;

namespace ColoniaMarte
{
    public class EstadoJogo
    {
        public string[,] Terreno { get; set; }
        public string[,] Modulos { get; set; }
        public int[,] Donos { get; set; }

        public List<Jogador> JogadoresRegistados { get; set; }
        public List<JogadorPartida> JogadoresAtivos { get; set; }

        public bool JogoEmCurso { get; set; }
        public int TurnoAtual { get; set; }
        public int Ronda { get; set; }
        public int ConstrucoesNoTurno { get; set; }

        public EstadoJogo()
        {
            Terreno = new string[8, 8]
            {
                { "..", "..", "..", "^^", "^^", "..", "~~", ".." },
                { "^^", "..", "..", "..", "##", "..", "..", "^^" },
                { "..", "..", "~~", "..", "..", "~~", "..", ".." },
                { "##", "..", "^^", "..", "~~", "^^", "..", "##" },
                { "##", "..", "^^", "~~", "..", "^^", "..", "##" },
                { "..", "..", "~~", "..", "..", "~~", "..", ".." },
                { "^^", "..", "..", "##", "..", "..", "..", "^^" },
                { "..", "~~", "..", "^^", "^^", "..", "..", ".." }
            };

            Modulos = new string[8, 8];
            Donos = new int[8, 8];
            JogadoresRegistados = new List<Jogador>();
            JogadoresAtivos = new List<JogadorPartida>();
            JogoEmCurso = false;
            TurnoAtual = 0;
            Ronda = 1;
            ConstrucoesNoTurno = 0;
        }
    }
}