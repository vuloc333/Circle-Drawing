namespace ArcDrawer.UI;

public class CanvasPanel : Panel
{
    public CanvasPanel()
    {
        this.DoubleBuffered = true;
        this.BackColor = Color.White;
        this.BorderStyle = BorderStyle.FixedSingle;
    }
}
