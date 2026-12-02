using System.Collections.Generic;

namespace ColoniaMarte
{
    public class JogadorController
    {
        private EstadoJogo estado;
        private JogoView view;

        public JogadorController(EstadoJogo estado, JogoView view)
        {
            this.estado = estado;
            this.view = view;
        }

        public void RegistarJogador(string nome)
        {
            foreach (Jogador j in estado.JogadoresRegistados)
            {
                if (j.Nome == nome)
                {
                    view.MostrarMensagem("Jogador existente.");
                    return;
                }
            }

            estado.JogadoresRegistados.Add(new Jogador(nome));
            view.MostrarMensagem("Jogador registado com sucesso.");
        }

        public void ListarJogadores()
        {
            // Ordena alfabeticamente pelo nome
            List<Jogador> ordenados = new List<Jogador>(estado.JogadoresRegistados);
            ordenados.Sort((a, b) => string.Compare(a.Nome, b.Nome));
            view.MostrarJogadoresRegistados(ordenados);
        }

        public Jogador ProcurarPorNome(string nome)
        {
            foreach (Jogador j in estado.JogadoresRegistados)
            {
                if (j.Nome == nome)
                {
                    return j;
                }
            }
            return null;
        }
    }
}