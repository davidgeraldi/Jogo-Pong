using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using JogoPong.Engine;

namespace JogoPong
{
    /// <summary>
    /// Interface gráfica principal: gerencia eventos de teclado, botões, desenho da arena
    /// e atualização thread-safe dos controles via BeginInvoke.
    /// </summary>
    public partial class FormularioPrincipal : Form
    {
        private const int PontuacaoVitoria = 5;
        private readonly Jogo _jogo;

        public FormularioPrincipal()
        {
            InitializeComponent();

            _jogo = new Jogo(pnlArena.ClientSize.Width, pnlArena.ClientSize.Height, PontuacaoVitoria);
            _jogo.FrameAtualizado += AoAtualizarFrame;
            _jogo.PontuacaoAtualizada += AoAtualizarPontuacao;
            _jogo.PartidaFinalizada += AoFinalizarPartida;
        }

        /// <summary>
        /// Impede que as setas do teclado mudem o foco entre os botões do formulário,
        /// garantindo resposta imediata para o Jogador 2.
        /// </summary>
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Up || keyData == Keys.Down || keyData == Keys.Left || keyData == Keys.Right)
            {
                return false;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void btnIniciar_Click(object sender, EventArgs e)
        {
            _jogo.Iniciar();
            btnIniciar.Enabled = false;
            btnPausar.Enabled = true;
            btnPausar.Text = "Pausar";
            lblStatus.Text = $"Partida em andamento — primeiro a atingir {PontuacaoVitoria} pontos vence!";
            ActiveControl = null;
        }

        private void btnPausar_Click(object sender, EventArgs e)
        {
            bool pausado = _jogo.AlternarPausa();
            btnPausar.Text = pausado ? "Retomar" : "Pausar";
            lblStatus.Text = pausado
                ? "Jogo pausado — clique em 'Retomar' para continuar"
                : $"Partida em andamento — primeiro a atingir {PontuacaoVitoria} pontos vence!";
            ActiveControl = null;
        }

        private void btnReiniciar_Click(object sender, EventArgs e)
        {
            _jogo.Reiniciar();
            btnIniciar.Enabled = false;
            btnPausar.Enabled = true;
            btnPausar.Text = "Pausar";
            lblStatus.Text = $"Partida reiniciada — meta: {PontuacaoVitoria} pontos";
            ActiveControl = null;
        }

        private void FormularioPrincipal_KeyDown(object sender, KeyEventArgs e)
        {
            AtualizarEstadoTecla(e.KeyCode, pressionada: true);
        }

        private void FormularioPrincipal_KeyUp(object sender, KeyEventArgs e)
        {
            AtualizarEstadoTecla(e.KeyCode, pressionada: false);
        }

        private void AtualizarEstadoTecla(Keys tecla, bool pressionada)
        {
            switch (tecla)
            {
                case Keys.W:
                    _jogo.DefinirTeclaJogador1(cima: true, pressionada);
                    break;
                case Keys.S:
                    _jogo.DefinirTeclaJogador1(cima: false, pressionada);
                    break;
                case Keys.Up:
                    _jogo.DefinirTeclaJogador2(cima: true, pressionada);
                    break;
                case Keys.Down:
                    _jogo.DefinirTeclaJogador2(cima: false, pressionada);
                    break;
            }
        }

        /// <summary>
        /// Chamado pela thread do jogo: solicita redesenho da arena na UI Thread de forma assíncrona.
        /// </summary>
        private void AoAtualizarFrame()
        {
            ExecutarNaUIThread(() => pnlArena.Invalidate());
        }

        /// <summary>
        /// Chamado pela thread do jogo quando há pontuação: atualiza os labels na UI Thread.
        /// </summary>
        private void AoAtualizarPontuacao(int pontosJ1, int pontosJ2)
        {
            ExecutarNaUIThread(() =>
            {
                lblPlacarJ1.Text = pontosJ1.ToString();
                lblPlacarJ2.Text = pontosJ2.ToString();
            });
        }

        /// <summary>
        /// Chamado pela thread do jogo ao encerrar a partida por pontuação máxima.
        /// </summary>
        private void AoFinalizarPartida(string nomeVencedor)
        {
            ExecutarNaUIThread(() =>
            {
                btnIniciar.Enabled = true;
                btnPausar.Enabled = false;
                btnPausar.Text = "Pausar";
                lblStatus.Text = $"Fim de jogo! {nomeVencedor} venceu a partida!";

                MessageBox.Show(
                    $"Parabéns! {nomeVencedor} venceu a partida ao atingir {PontuacaoVitoria} pontos!",
                    "Fim de Partida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            });
        }

        /// <summary>
        /// Centraliza a comunicação segura entre a thread secundária e a thread da interface gráfica.
        /// Usa BeginInvoke para evitar deadlocks no encerramento da janela.
        /// </summary>
        private void ExecutarNaUIThread(Action acao)
        {
            if (IsDisposed || !IsHandleCreated)
            {
                return;
            }

            try
            {
                if (InvokeRequired)
                {
                    BeginInvoke(acao);
                }
                else
                {
                    acao();
                }
            }
            catch (ObjectDisposedException)
            {
                // Ignora chamadas residuais caso o formulário esteja sendo encerrado
            }
            catch (InvalidOperationException)
            {
                // Ignora caso o handle da janela já tenha sido destruído
            }
        }

        /// <summary>
        /// Renderiza a linha central, as raquetes e a bola a partir de um snapshot thread-safe.
        /// </summary>
        private void pnlArena_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // Linha central tracejada
            using (var canetaCentro = new Pen(Color.FromArgb(70, 255, 255, 255), 2f))
            {
                canetaCentro.DashStyle = DashStyle.Dash;
                float centroX = pnlArena.ClientSize.Width / 2f;
                g.DrawLine(canetaCentro, centroX, 0, centroX, pnlArena.ClientSize.Height);
            }

            EstadoRenderizacao estado = _jogo.ObterEstadoRenderizacao();

            // Raquete Jogador 1 (azul)
            using (var pincelJ1 = new SolidBrush(Color.DeepSkyBlue))
            {
                g.FillRectangle(pincelJ1, estado.RaqueteJogador1);
            }

            // Raquete Jogador 2 (laranja/vermelho)
            using (var pincelJ2 = new SolidBrush(Color.OrangeRed))
            {
                g.FillRectangle(pincelJ2, estado.RaqueteJogador2);
            }

            // Bola (branca)
            using (var pincelBola = new SolidBrush(Color.White))
            {
                g.FillEllipse(pincelBola, estado.Bola);
            }
        }

        /// <summary>
        /// Garante o encerramento limpo da thread do jogo antes de fechar a aplicação.
        /// </summary>
        private void FormularioPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            _jogo.FrameAtualizado -= AoAtualizarFrame;
            _jogo.PontuacaoAtualizada -= AoAtualizarPontuacao;
            _jogo.PartidaFinalizada -= AoFinalizarPartida;
            _jogo.Encerrar();
        }
    }
}