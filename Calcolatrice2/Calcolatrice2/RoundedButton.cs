using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundedButton : Button
{
    // Variabile per definire il raggio degli angoli arrotondati (modificabile in fase di design)
    private int _borderRadius = 33;

    public int BorderRadius
    {
        get { return _borderRadius; }
        set
        {
            _borderRadius = value;
            this.Invalidate(); // Ridisegna il controllo quando il raggio cambia
        }
    }

    public RoundedButton()
    {
        // Imposta FlatStyle su Flat per un aspetto più moderno (opzionale)
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0; // Rimuovi il bordo standard (opzionale)
    }

    // Sovrascrivi il metodo OnPaint
    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);
        GraphicsPath gp = GetRoundedRect(this.ClientRectangle, _borderRadius);
        this.Region = new Region(gp);
    }

    // Metodo per ottenere il percorso grafico arrotondato
    private GraphicsPath GetRoundedRect(Rectangle rect, int radius)
    {
        GraphicsPath path = new GraphicsPath();
        int diam = radius * 2;
        Rectangle arc = new Rectangle(rect.X, rect.Y, diam, diam);

        // Top left arc
        path.AddArc(arc, 180, 90);

        // Top right arc
        arc.X = rect.Right - diam;
        path.AddArc(arc, 270, 90);

        // Bottom right arc
        arc.Y = rect.Bottom - diam;
        path.AddArc(arc, 0, 90);

        // Bottom left arc
        arc.X = rect.X;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }

    // Gestisci il ridimensionamento per ridisegnare il bottone
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        this.Invalidate();
    }
}