using System;
using System.Drawing;
using System.Threading;
using JogoPong.Models;

namespace JogoPong.Engine
{
    /// <summary>
    /// Fotografia imutável e thread-safe das posições dos elementos para desenho na UI.
    /// </summary>
    public readonly struct EstadoRenderizacao
    {
        public RectangleF Bola { get; }
        public RectangleF RaqueteJogador1 { get; }
        public RectangleF RaqueteJogador2 { get; }

        public EstadoRenderizacao(RectangleF bola, RectangleF raquete1, RectangleF raquete2)
        {
            Bola = bola;
            RaqueteJogador1 = raquete1;
            RaqueteJogador2 = raquete2;
        }
    }

    /// <summary>
    /// Gerencia regras de negócio, colisões, pontuação e a thread de execução contínua do jogo.
    /// </summary>
    public class Jogo
    {
        private const int IntervaloFrameMs = 16; // ~60 FPS
        private const int FramesPausaAposPonto = 35; // ~560 ms de pausa visual após cada ponto

        private readonly int _larguraArena;
        private readonly int _alturaArena;
        private readonly object _lockEstado = new object();
        private readonly ManualResetEventSlim _eventoPausa = new ManualResetEventSlim(false);

        private Thread _threadJogo;
        private volatile bool _executando;
        private volatile bool _pausado;
        private volatile bool _partidaAtiva;

        // Estado das teclas (volatile garante visibilidade imediata entre UI Thread e Game Thread)
        private volatile bool _j1Subindo;
        private volatile bool _j1Descendo;
        private volatile bool _j2Subindo;
        private volatile bool _j2Descendo;

        private int _framesEspera;

        public int PontuacaoMaxima { get; }
        public Jogador Jogador1 { get; }
        public Jogador Jogador2 { get; }
        public Bola Bola { get; }

        public bool EstaPausado => _pausado;
        public bool PartidaAtiva => _partidaAtiva;

        // Eventos para notificar a interface gráfica (desacoplamento entre lógica e UI)
        public event Action FrameAtualizado;
        public event Action<int, int> PontuacaoAtualizada;
        public event Action<string> PartidaFinalizada;

        public Jogo(int larguraArena, int alturaArena, int pontuacaoMaxima = 5)
        {
            _larguraArena = larguraArena;
            _alturaArena = alturaArena;
            PontuacaoMaxima = pontuacaoMaxima;

            const int margemLateral = 24;
            const int larguraRaquete = 15;
            const int alturaRaquete = 90;
            float yInicial = (alturaArena - alturaRaquete) / 2f;

            var raquete1 = new Raquete(margemLateral, yInicial, larguraRaquete, alturaRaquete);
            var raquete2 = new Raquete(larguraArena - margemLateral - larguraRaquete, yInicial, larguraRaquete, alturaRaquete);

            Jogador1 = new Jogador("Jogador 1", raquete1);
            Jogador2 = new Jogador("Jogador 2", raquete2);
            Bola = new Bola(larguraArena, alturaArena);
        }

        /// <summary>
        /// Inicia a partida e cria/ativa a thread de processamento contínuo.
        /// </summary>
        public void Iniciar()
        {
            int p1, p2;
            bool precisaNotificarPlacar = false;

            lock (_lockEstado)
            {
                if (!_partidaAtiva)
                {
                    ResetarElementosInterno();
                    _partidaAtiva = true;
                    precisaNotificarPlacar = true;
                }

                p1 = Jogador1.Pontuacao;
                p2 = Jogador2.Pontuacao;
            }

            if (precisaNotificarPlacar)
            {
                PontuacaoAtualizada?.Invoke(p1, p2);
            }

            GarantirThreadAtiva();
            _pausado = false;
            _eventoPausa.Set(); // Libera a thread para executar
        }

        /// <summary>
        /// Alterna entre pausar e retomar a thread do jogo usando ManualResetEventSlim.
        /// </summary>
        public bool AlternarPausa()
        {
            if (!_partidaAtiva)
            {
                return false;
            }

            if (_pausado)
            {
                _pausado = false;
                _eventoPausa.Set(); // Retoma a execução da thread
            }
            else
            {
                _pausado = true;
                _eventoPausa.Reset(); // Suspende a thread sem consumir CPU
            }

            return _pausado;
        }

        /// <summary>
        /// Zera pontuação, reposiciona elementos e inicia uma nova partida imediatamente.
        /// </summary>
        public void Reiniciar()
        {
            lock (_lockEstado)
            {
                ResetarElementosInterno();
                _partidaAtiva = true;
            }

            PontuacaoAtualizada?.Invoke(0, 0);
            FrameAtualizado?.Invoke();

            GarantirThreadAtiva();
            _pausado = false;
            _eventoPausa.Set();
        }

        /// <summary>
        /// Encerra a thread de forma limpa e segura (chamado ao fechar o formulário).
        /// </summary>
        public void Encerrar()
        {
            _executando = false;
            _partidaAtiva = false;
            _pausado = false;

            // Desbloqueia a thread caso ela esteja aguardando em estado de pausa
            _eventoPausa.Set();

            if (_threadJogo != null && _threadJogo.IsAlive)
            {
                _threadJogo.Join(1000);
            }

            _eventoPausa.Dispose();
        }

        public void DefinirTeclaJogador1(bool cima, bool pressionada)
        {
            if (cima) _j1Subindo = pressionada;
            else _j1Descendo = pressionada;
        }

        public void DefinirTeclaJogador2(bool cima, bool pressionada)
        {
            if (cima) _j2Subindo = pressionada;
            else _j2Descendo = pressionada;
        }

        /// <summary>
        /// Retorna uma cópia segura das coordenadas atuais para renderização na UI Thread.
        /// </summary>
        public EstadoRenderizacao ObterEstadoRenderizacao()
        {
            lock (_lockEstado)
            {
                return new EstadoRenderizacao(
                    Bola.ObterRetangulo(),
                    Jogador1.Raquete.ObterRetangulo(),
                    Jogador2.Raquete.ObterRetangulo()
                );
            }
        }

        private void GarantirThreadAtiva()
        {
            if (_threadJogo != null && _threadJogo.IsAlive)
            {
                return;
            }

            _executando = true;
            _threadJogo = new Thread(LoopDoJogo)
            {
                Name = "ThreadProcessamentoPong",
                IsBackground = true
            };
            _threadJogo.Start();
        }

        private void ResetarElementosInterno()
        {
            Jogador1.ZerarPontuacao();
            Jogador2.ZerarPontuacao();
            Jogador1.Raquete.CentralizarVerticalmente(_alturaArena);
            Jogador2.Raquete.CentralizarVerticalmente(_alturaArena);
            Bola.ReposicionarNoCentro(_larguraArena, _alturaArena);
            _framesEspera = 20;
        }

        /// <summary>
        /// Loop principal executado pela thread secundária do jogo.
        /// </summary>
        private void LoopDoJogo()
        {
            while (_executando)
            {
                // Aguarda enquanto o jogo estiver pausado (zero uso de CPU em espera)
                _eventoPausa.Wait();

                if (!_executando)
                {
                    break;
                }

                bool pontuou = false;
                int placar1 = 0;
                int placar2 = 0;
                string vencedor = null;

                lock (_lockEstado)
                {
                    if (_partidaAtiva)
                    {
                        AtualizarRaquetes();

                        if (_framesEspera > 0)
                        {
                            _framesEspera--;
                        }
                        else
                        {
                            Bola.Mover();
                            VerificarColisoesBordas();
                            VerificarColisoesRaquetes();
                            pontuou = VerificarPontuacao(out vencedor);
                        }

                        placar1 = Jogador1.Pontuacao;
                        placar2 = Jogador2.Pontuacao;
                    }
                }

                // Dispara eventos fora do lock para evitar qualquer risco de deadlock
                FrameAtualizado?.Invoke();

                if (pontuou)
                {
                    PontuacaoAtualizada?.Invoke(placar1, placar2);
                }

                if (vencedor != null)
                {
                    _partidaAtiva = false;
                    _pausado = true;
                    _eventoPausa.Reset();
                    PartidaFinalizada?.Invoke(vencedor);
                }

                Thread.Sleep(IntervaloFrameMs);
            }
        }

        private void AtualizarRaquetes()
        {
            if (_j1Subindo) Jogador1.Raquete.MoverParaCima();
            if (_j1Descendo) Jogador1.Raquete.MoverParaBaixo(_alturaArena);

            if (_j2Subindo) Jogador2.Raquete.MoverParaCima();
            if (_j2Descendo) Jogador2.Raquete.MoverParaBaixo(_alturaArena);
        }

        private void VerificarColisoesBordas()
        {
            if (Bola.Y <= 0)
            {
                Bola.DefinirPosicaoY(0);
                Bola.InverterDirecaoVertical();
            }
            else if (Bola.Y + Bola.Tamanho >= _alturaArena)
            {
                Bola.DefinirPosicaoY(_alturaArena - Bola.Tamanho);
                Bola.InverterDirecaoVertical();
            }
        }

        private void VerificarColisoesRaquetes()
        {
            RectangleF rectBola = Bola.ObterRetangulo();
            RectangleF rectJ1 = Jogador1.Raquete.ObterRetangulo();
            RectangleF rectJ2 = Jogador2.Raquete.ObterRetangulo();

            // Colisão com a Raquete do Jogador 1 (esquerda)
            if (Bola.VelocidadeX < 0 && rectBola.IntersectsWith(rectJ1))
            {
                // Reposiciona fora da raquete para evitar sobreposição/travamento
                Bola.DefinirPosicaoX(rectJ1.Right);
                float fatorImpacto = CalcularFatorImpactoVertical(rectBola, rectJ1);
                Bola.RebaterHorizontal(fatorImpacto);
            }
            // Colisão com a Raquete do Jogador 2 (direita)
            else if (Bola.VelocidadeX > 0 && rectBola.IntersectsWith(rectJ2))
            {
                Bola.DefinirPosicaoX(rectJ2.Left - Bola.Tamanho);
                float fatorImpacto = CalcularFatorImpactoVertical(rectBola, rectJ2);
                Bola.RebaterHorizontal(fatorImpacto);
            }
        }

        private static float CalcularFatorImpactoVertical(RectangleF bola, RectangleF raquete)
        {
            float centroBola = bola.Y + (bola.Height / 2f);
            float centroRaquete = raquete.Y + (raquete.Height / 2f);
            float diferenca = centroBola - centroRaquete;
            float fator = diferenca / (raquete.Height / 2f);

            // Limita o fator entre -1 e +1
            return Math.Max(-1f, Math.Min(1f, fator));
        }

        private bool VerificarPontuacao(out string vencedor)
        {
            vencedor = null;

            // Bola ultrapassou a esquerda -> ponto do Jogador 2
            if (Bola.X + Bola.Tamanho < 0)
            {
                Jogador2.AdicionarPonto();
                if (Jogador2.Pontuacao >= PontuacaoMaxima)
                {
                    vencedor = Jogador2.Nome;
                }
                else
                {
                    Bola.ReposicionarNoCentro(_larguraArena, _alturaArena, direcaoHorizontalPreferida: -1);
                    _framesEspera = FramesPausaAposPonto;
                }
                return true;
            }

            // Bola ultrapassou a direita -> ponto do Jogador 1
            if (Bola.X > _larguraArena)
            {
                Jogador1.AdicionarPonto();
                if (Jogador1.Pontuacao >= PontuacaoMaxima)
                {
                    vencedor = Jogador1.Nome;
                }
                else
                {
                    Bola.ReposicionarNoCentro(_larguraArena, _alturaArena, direcaoHorizontalPreferida: 1);
                    _framesEspera = FramesPausaAposPonto;
                }
                return true;
            }

            return false;
        }
    }
}