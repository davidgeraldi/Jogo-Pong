using System;
using System.Drawing;

namespace JogoPong.Models
{
    /// <summary>
    /// Representa a bola do jogo, encapsulando posição, velocidade, direção e movimentação.
    /// </summary>
    public class Bola
    {
        private const float VelocidadeInicial = 6.0f;
        private const float VelocidadeMaxima = 11.0f;
        private const float IncrementoVelocidade = 0.4f;

        private readonly Random _aleatorio;

        public float X { get; private set; }
        public float Y { get; private set; }
        public int Tamanho { get; }
        public float VelocidadeX { get; private set; }
        public float VelocidadeY { get; private set; }

        public Bola(int larguraArena, int alturaArena, int tamanho = 16)
        {
            Tamanho = tamanho;
            _aleatorio = new Random();
            ReposicionarNoCentro(larguraArena, alturaArena);
        }

        /// <summary>
        /// Atualiza a posição da bola com base em sua velocidade atual.
        /// </summary>
        public void Mover()
        {
            X += VelocidadeX;
            Y += VelocidadeY;
        }

        /// <summary>
        /// Inverte a direção horizontal e aplica leve variação vertical conforme o ponto de impacto.
        /// </summary>
        public void RebaterHorizontal(float fatorImpactoVertical)
        {
            float novaVelocidadeX = Math.Abs(VelocidadeX) + IncrementoVelocidade;
            if (novaVelocidadeX > VelocidadeMaxima)
            {
                novaVelocidadeX = VelocidadeMaxima;
            }

            // Inverte o sinal da direção horizontal
            VelocidadeX = VelocidadeX > 0 ? -novaVelocidadeX : novaVelocidadeX;

            // Ajusta o ângulo vertical com base na região da raquete atingida (-1 a +1)
            VelocidadeY = fatorImpactoVertical * 6.5f;
        }

        /// <summary>
        /// Inverte a direção vertical ao atingir as bordas superior ou inferior.
        /// </summary>
        public void InverterDirecaoVertical()
        {
            VelocidadeY = -VelocidadeY;
        }

        /// <summary>
        /// Ajusta explicitamente a posição X (usado para evitar que a bola atravesse ou fique presa na raquete).
        /// </summary>
        public void DefinirPosicaoX(float novoX)
        {
            X = novoX;
        }

        /// <summary>
        /// Ajusta explicitamente a posição Y (usado para manter a bola dentro das bordas).
        /// </summary>
        public void DefinirPosicaoY(float novoY)
        {
            Y = novoY;
        }

        /// <summary>
        /// Reposiciona a bola no centro da arena com uma nova direção aleatória.
        /// </summary>
        public void ReposicionarNoCentro(int larguraArena, int alturaArena, int? direcaoHorizontalPreferida = null)
        {
            X = (larguraArena - Tamanho) / 2f;
            Y = (alturaArena - Tamanho) / 2f;

            int direcaoX = direcaoHorizontalPreferida ?? (_aleatorio.Next(2) == 0 ? 1 : -1);
            int direcaoY = _aleatorio.Next(2) == 0 ? 1 : -1;

            VelocidadeX = VelocidadeInicial * direcaoX;
            VelocidadeY = (float)(_aleatorio.NextDouble() * 2.5 + 2.0) * direcaoY;
        }

        /// <summary>
        /// Retorna o retângulo delimitador da bola para detecção de colisões e desenho.
        /// </summary>
        public RectangleF ObterRetangulo()
        {
            return new RectangleF(X, Y, Tamanho, Tamanho);
        }
    }
}
