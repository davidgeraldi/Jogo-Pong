using System.Drawing;
using System.Windows.Forms;
using JogoPong.UI;

namespace JogoPong
{
    partial class FormularioPrincipal
    {
        private System.ComponentModel.IContainer components = null;

        private Panel pnlTopo;
        private Label lblJogador1;
        private Label lblPlacarJ1;
        private Label lblSeparador;
        private Label lblPlacarJ2;
        private Label lblJogador2;
        private Label lblStatus;
        private PainelJogo pnlArena;
        private Panel pnlControles;
        private Button btnIniciar;
        private Button btnPausar;
        private Button btnReiniciar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.pnlTopo = new Panel();
            this.lblJogador1 = new Label();
            this.lblPlacarJ1 = new Label();
            this.lblSeparador = new Label();
            this.lblPlacarJ2 = new Label();
            this.lblJogador2 = new Label();
            this.lblStatus = new Label();
            this.pnlArena = new PainelJogo();
            this.pnlControles = new Panel();
            this.btnIniciar = new Button();
            this.btnPausar = new Button();
            this.btnReiniciar = new Button();

            this.pnlTopo.SuspendLayout();
            this.pnlControles.SuspendLayout();
            this.SuspendLayout();

            // pnlTopo
            this.pnlTopo.BackColor = Color.FromArgb(30, 30, 36);
            this.pnlTopo.Controls.Add(this.lblJogador1);
            this.pnlTopo.Controls.Add(this.lblPlacarJ1);
            this.pnlTopo.Controls.Add(this.lblSeparador);
            this.pnlTopo.Controls.Add(this.lblPlacarJ2);
            this.pnlTopo.Controls.Add(this.lblJogador2);
            this.pnlTopo.Controls.Add(this.lblStatus);
            this.pnlTopo.Dock = DockStyle.Top;
            this.pnlTopo.Location = new Point(0, 0);
            this.pnlTopo.Name = "pnlTopo";
            this.pnlTopo.Size = new Size(840, 75);

            // lblJogador1
            this.lblJogador1.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblJogador1.ForeColor = Color.DeepSkyBlue;
            this.lblJogador1.Location = new Point(20, 14);
            this.lblJogador1.Name = "lblJogador1";
            this.lblJogador1.Size = new Size(190, 24);
            this.lblJogador1.Text = "Jogador 1 (W / S)";

            // lblPlacarJ1
            this.lblPlacarJ1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblPlacarJ1.ForeColor = Color.White;
            this.lblPlacarJ1.Location = new Point(300, 6);
            this.lblPlacarJ1.Name = "lblPlacarJ1";
            this.lblPlacarJ1.Size = new Size(80, 38);
            this.lblPlacarJ1.Text = "0";
            this.lblPlacarJ1.TextAlign = ContentAlignment.MiddleRight;

            // lblSeparador
            this.lblSeparador.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblSeparador.ForeColor = Color.Gray;
            this.lblSeparador.Location = new Point(390, 10);
            this.lblSeparador.Name = "lblSeparador";
            this.lblSeparador.Size = new Size(60, 34);
            this.lblSeparador.Text = "x";
            this.lblSeparador.TextAlign = ContentAlignment.MiddleCenter;

            // lblPlacarJ2
            this.lblPlacarJ2.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            this.lblPlacarJ2.ForeColor = Color.White;
            this.lblPlacarJ2.Location = new Point(460, 6);
            this.lblPlacarJ2.Name = "lblPlacarJ2";
            this.lblPlacarJ2.Size = new Size(80, 38);
            this.lblPlacarJ2.Text = "0";
            this.lblPlacarJ2.TextAlign = ContentAlignment.MiddleLeft;

            // lblJogador2
            this.lblJogador2.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.lblJogador2.ForeColor = Color.OrangeRed;
            this.lblJogador2.Location = new Point(630, 14);
            this.lblJogador2.Name = "lblJogador2";
            this.lblJogador2.Size = new Size(190, 24);
            this.lblJogador2.Text = "Jogador 2 (↑ / ↓)";
            this.lblJogador2.TextAlign = ContentAlignment.TopRight;

            // lblStatus
            this.lblStatus.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            this.lblStatus.ForeColor = Color.Silver;
            this.lblStatus.Location = new Point(20, 48);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(800, 20);
            this.lblStatus.Text = "Clique em 'Iniciar Jogo' para começar (Meta: 5 pontos)";
            this.lblStatus.TextAlign = ContentAlignment.MiddleCenter;

            // pnlArena
            this.pnlArena.BackColor = Color.FromArgb(18, 18, 24);
            this.pnlArena.BorderStyle = BorderStyle.FixedSingle;
            this.pnlArena.Location = new Point(20, 85);
            this.pnlArena.Name = "pnlArena";
            this.pnlArena.Size = new Size(800, 400);
            this.pnlArena.Paint += new PaintEventHandler(this.pnlArena_Paint);

            // pnlControles
            this.pnlControles.BackColor = Color.FromArgb(30, 30, 36);
            this.pnlControles.Controls.Add(this.btnIniciar);
            this.pnlControles.Controls.Add(this.btnPausar);
            this.pnlControles.Controls.Add(this.btnReiniciar);
            this.pnlControles.Dock = DockStyle.Bottom;
            this.pnlControles.Location = new Point(0, 495);
            this.pnlControles.Name = "pnlControles";
            this.pnlControles.Size = new Size(840, 60);

            // btnIniciar
            this.btnIniciar.BackColor = Color.FromArgb(46, 160, 67);
            this.btnIniciar.FlatStyle = FlatStyle.Flat;
            this.btnIniciar.FlatAppearance.BorderSize = 0;
            this.btnIniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnIniciar.ForeColor = Color.White;
            this.btnIniciar.Location = new Point(205, 12);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new Size(130, 36);
            this.btnIniciar.TabStop = false;
            this.btnIniciar.Text = "Iniciar Jogo";
            this.btnIniciar.UseVisualStyleBackColor = false;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);

            // btnPausar
            this.btnPausar.BackColor = Color.FromArgb(210, 153, 34);
            this.btnPausar.Enabled = false;
            this.btnPausar.FlatStyle = FlatStyle.Flat;
            this.btnPausar.FlatAppearance.BorderSize = 0;
            this.btnPausar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnPausar.ForeColor = Color.White;
            this.btnPausar.Location = new Point(355, 12);
            this.btnPausar.Name = "btnPausar";
            this.btnPausar.Size = new Size(130, 36);
            this.btnPausar.TabStop = false;
            this.btnPausar.Text = "Pausar";
            this.btnPausar.UseVisualStyleBackColor = false;
            this.btnPausar.Click += new System.EventHandler(this.btnPausar_Click);

            // btnReiniciar
            this.btnReiniciar.BackColor = Color.FromArgb(56, 139, 253);
            this.btnReiniciar.FlatStyle = FlatStyle.Flat;
            this.btnReiniciar.FlatAppearance.BorderSize = 0;
            this.btnReiniciar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            this.btnReiniciar.ForeColor = Color.White;
            this.btnReiniciar.Location = new Point(505, 12);
            this.btnReiniciar.Name = "btnReiniciar";
            this.btnReiniciar.Size = new Size(130, 36);
            this.btnReiniciar.TabStop = false;
            this.btnReiniciar.Text = "Reiniciar";
            this.btnReiniciar.UseVisualStyleBackColor = false;
            this.btnReiniciar.Click += new System.EventHandler(this.btnReiniciar_Click);

            // FormularioPrincipal
            this.AutoScaleMode = AutoScaleMode.None;
            this.BackColor = Color.FromArgb(24, 24, 30);
            this.ClientSize = new Size(840, 555);
            this.Controls.Add(this.pnlArena);
            this.Controls.Add(this.pnlTopo);
            this.Controls.Add(this.pnlControles);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "FormularioPrincipal";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Pong - C# Windows Forms & Threads";
            this.FormClosing += new FormClosingEventHandler(this.FormularioPrincipal_FormClosing);
            this.KeyDown += new KeyEventHandler(this.FormularioPrincipal_KeyDown);
            this.KeyUp += new KeyEventHandler(this.FormularioPrincipal_KeyUp);

            this.pnlTopo.ResumeLayout(false);
            this.pnlControles.ResumeLayout(false);
            this.ResumeLayout(false);
        }
    }
}