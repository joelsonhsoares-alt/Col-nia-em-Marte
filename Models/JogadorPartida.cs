namespace ColoniaMarte
{
    public class JogadorPartida
    {
        public Jogador Perfil { get; set; }
        public int NumeroJogador { get; set; } // 1 a 4
        public int BaseLinha { get; set; }
        public int BaseColuna { get; set; }
        public int Energia { get; set; }
        public int Agua { get; set; }
        public int Metal { get; set; }
        public int Colonos { get; set; }
        public bool Desistiu { get; set; }

        public JogadorPartida(Jogador perfil, int numeroJogador, int baseLinha, int baseColuna)
        {
            Perfil = perfil;
            NumeroJogador = numeroJogador;
            BaseLinha = baseLinha;
            BaseColuna = baseColuna;
            Energia = 4;
            Agua = 4;
            Metal = 4;
            Colonos = 1;
            Desistiu = false;
        }
    }
}