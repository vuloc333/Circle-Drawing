using ArcDrawer.Interfaces;
using ArcDrawer.Models;
using ArcDrawer.Services;

namespace ArcDrawer.UI;

public class MainForm : Form
{
    private readonly IArcCalculator _arcCalculator;
    private readonly ICoordinateTransformer _coordinateTransformer;
    private readonly IGraphicsRenderer _graphicsRenderer;

    private Arc? _currentArc;

    public MainForm()
    {
        _arcCalculator = new ArcCalculator();
        _coordinateTransformer = new CoordinateTransformer();
        _graphicsRenderer = new ArcGraphicsRenderer(_coordinateTransformer);

        InitializeComponents();
    }

    private void InitializeComponents()
    {
        this.Text = "Arc Drawer - 3 Points Circle";
        this.Size = new Size(900, 700);
        this.StartPosition = FormStartPosition.CenterScreen;

        var panel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 120,
            Padding = new Padding(10),
            BackColor = Color.WhiteSmoke
        };

        var startGroup = CreatePointInputGroup("Start Point (X, Y):", 10, out var startX, out var startY);
        var endGroup = CreatePointInputGroup("End Point (X, Y):", 180, out var endX, out var endY);
        var thirdGroup = CreatePointInputGroup("3rd Point (X, Y):", 350, out var thirdX, out var thirdY);

        var drawButton = new Button
        {
            Text = "Draw Arc",
            Location = new Point(520, 45),
            Size = new Size(100, 30),
            BackColor = Color.SteelBlue,
            ForeColor = Color.White,
            Font = new Font("Arial", 10, FontStyle.Bold)
        };

        var clearButton = new Button
        {
            Text = "Clear",
            Location = new Point(630, 45),
            Size = new Size(80, 30)
        };

        var exampleButton = new Button
        {
            Text = "Example",
            Location = new Point(720, 45),
            Size = new Size(80, 30)
        };

        panel.Controls.AddRange(new Control[] { startGroup, endGroup, thirdGroup, drawButton, clearButton, exampleButton });

        var canvas = new CanvasPanel
        {
            Dock = DockStyle.Fill
        };
        canvas.Paint += Canvas_Paint;

        this.Controls.Add(canvas);
        this.Controls.Add(panel);

        this.Resize += (s, e) => canvas.Invalidate();

        drawButton.Click += (s, e) => DrawArc(startX, startY, endX, endY, thirdX, thirdY, canvas);
        clearButton.Click += (s, e) => ClearAll(startX, startY, endX, endY, thirdX, thirdY, canvas);
        exampleButton.Click += (s, e) => LoadExample(startX, startY, endX, endY, thirdX, thirdY);

        void DrawArc(TextBox sx, TextBox sy, TextBox endXt, TextBox endYt, TextBox tx, TextBox ty, CanvasPanel canvasPanel)
        {
            if (!TryParsePoint(sx, sy, out var start) ||
                !TryParsePoint(endXt, endYt, out var end) ||
                !TryParsePoint(tx, ty, out var third))
            {
                MessageBox.Show("Please enter valid numbers for all coordinates.", "Invalid Input",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                _currentArc = _arcCalculator.CalculateArc(start, end, third);
                canvasPanel.Invalidate();
            }
            catch (ArgumentException error)
            {
                MessageBox.Show(error.Message, "Calculation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private static GroupBox CreatePointInputGroup(string title, int x, out TextBox tbX, out TextBox tbY)
    {
        var group = new GroupBox
        {
            Text = title,
            Location = new Point(x, 10),
            Size = new Size(160, 90),
            Font = new Font("Arial", 9)
        };

        var lblX = new Label { Text = "X:", Location = new Point(10, 20), Size = new Size(20, 20) };
        tbX = new TextBox { Location = new Point(35, 18), Size = new Size(100, 20), Text = "0" };

        var lblY = new Label { Text = "Y:", Location = new Point(10, 50), Size = new Size(20, 20) };
        tbY = new TextBox { Location = new Point(35, 48), Size = new Size(100, 20), Text = "0" };

        group.Controls.AddRange(new Control[] { lblX, tbX, lblY, tbY });
        return group;
    }

    private static bool TryParsePoint(TextBox tbX, TextBox tbY, out Point2D point)
    {
        point = default;
        if (!double.TryParse(tbX.Text, out double x)) return false;
        if (!double.TryParse(tbY.Text, out double y)) return false;
        point = new Point2D(x, y);
        return true;
    }

    private void ClearAll(TextBox sx, TextBox sy, TextBox ex, TextBox ey, TextBox tx, TextBox ty, CanvasPanel canvasPanel)
    {
        sx.Text = sy.Text = ex.Text = ey.Text = tx.Text = ty.Text = "0";
        _currentArc = null;
        canvasPanel.Invalidate();
    }

    private static void LoadExample(TextBox sx, TextBox sy, TextBox ex, TextBox ey, TextBox tx, TextBox ty)
    {
        sx.Text = "-50"; sy.Text = "50";
        ex.Text = "50"; ey.Text = "50";
        tx.Text = "0"; ty.Text = "100";
    }

    private void Canvas_Paint(object? sender, PaintEventArgs e)
    {
        if (_currentArc == null) return;

        var canvas = (CanvasPanel)sender!;
        _graphicsRenderer.Render(e.Graphics, _currentArc.Value, canvas.ClientRectangle);
    }
}
