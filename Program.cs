using System;

namespace ColoniaMarte
{
    class Program
    {
        static void Main()
        {
            EstadoJogo estado = new EstadoJogo();
            JogoView view = new JogoView();
            JogadorController jogadorController = new JogadorController(estado, view);
            JogoController jogoController = new JogoController(estado, view, jogadorController);

            while (true)
            {
                string linha = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(linha))
                {
                    break;
                }

                string[] partes = linha.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string comando = partes[0].ToUpper();

                switch (comando)
                {
                    case "RJ":
                        if (partes.Length == 2) jogadorController.RegistarJogador(partes[1]);
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "LJ":
                        jogadorController.ListarJogadores();
                        break;

                    case "IJ":
                        if (partes.Length >= 3)
                        {
                            string[] nomes = new string[partes.Length - 1];
                            Array.Copy(partes, 1, nomes, 0, nomes.Length);
                            jogoController.IniciarJogo(nomes);
                        }
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "DJ":
                        jogoController.DetalhesJogo();
                        break;

                    case "CM":
                        if (partes.Length == 4)
                            jogoController.ConstruirModulo(partes[1], partes[2].ToUpper(), partes[3].ToUpper());
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "DM":
                        if (partes.Length == 3)
                            jogoController.DemolirModulo(partes[1], partes[2].ToUpper());
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "TR":
                        if (partes.Length == 5 && int.TryParse(partes[3], out int qtd))
                            jogoController.TrocarRecursos(partes[1], partes[2].ToUpper(), qtd, partes[4].ToUpper());
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "TT":
                        jogoController.TerminarTurno();
                        break;

                    case "DS":
                        if (partes.Length == 2) jogoController.Desistir(partes[1]);
                        else view.MostrarMensagem("Instrução inválida.");
                        break;

                    case "TJ":
                        jogoController.TerminarJogo();
                        break;

                    default:
                        view.MostrarMensagem("Instrução inválida.");
                        break;
                }
            }
        }
    }
}