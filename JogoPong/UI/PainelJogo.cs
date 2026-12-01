using System.Windows.Forms;

namespace JogoPong.UI
{
    /// <summary>
    /// Painel customizado com DoubleBuffered habilitado para eliminar cintilação (flicker) na renderização.
    /// </summary>
    public class PainelJogo : Panel
    {
        public PainelJogo()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);
            UpdateStyles();
        }
    }
}