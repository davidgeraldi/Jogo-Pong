namespace JogoPong.Models
{
    /// <summary>
    /// Representa um jogador da partida, associando nome, pontuação e sua respectiva raquete.
    /// </summary>
    public class Jogador
    {
        public string Nome { get; }
        public int Pontuacao { get; private set; }
        public Raquete Raquete { get; }

        public Jogador(string nome, Raquete raquete)
        {
            Nome = nome;
            Raquete = raquete;
            Pontuacao = 0;
        }

        public void AdicionarPonto()
        {
            Pontuacao++;
        }

        public void ZerarPontuacao()
        {
            Pontuacao = 0;
        }
    }
}