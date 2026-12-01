using System.Drawing;

namespace JogoPong.Models
{
    /// <summary>
    /// Representa a raquete controlada por um jogador, garantindo limites dentro da arena.
    /// </summary>
    public class Raquete
    {
        public float X { get; }
        public float Y { get; private set; }
        public int Largura { get; }
        public int Altura { get; }
        public float Velocidade { get; }

        public Raquete(float xInicial, float yInicial, int largura = 15, int altura = 90, float velocidade = 7.5f)
        {
            X = xInicial;
            Y = yInicial;
            Largura = largura;
            Altura = altura;
            Velocidade = velocidade;
        }

        /// <summary>
        /// Move a raquete para cima sem ultrapassar a borda superior (Y = 0).
        /// </summary>
        public void MoverParaCima()
        {
            Y -= Velocidade;
            if (Y < 0)
            {
                Y = 0;
            }
        }

        /// <summary>
        /// Move a raquete para baixo sem ultrapassar a borda inferior da arena.
        /// </summary>
        public void MoverParaBaixo(int alturaArena)
        {
            Y += Velocidade;
            if (Y + Altura > alturaArena)
            {
                Y = alturaArena - Altura;
            }
        }

        /// <summary>
        /// Centraliza a raquete verticalmente na arena.
        /// </summary>
        public void CentralizarVerticalmente(int alturaArena)
        {
            Y = (alturaArena - Altura) / 2f;
        }

        /// <summary>
        /// Retorna o retângulo delimitador da raquete para colisões e renderização.
        /// </summary>
        public RectangleF ObterRetangulo()
        {
            return new RectangleF(X, Y, Largura, Altura);
        }
    }
}