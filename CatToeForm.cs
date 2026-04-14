using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicTacToeProject
{
    public partial class CatToeForm : Form
    {
        private TicTacToeGame _game;
        private PictureBox[,] _cells;
        
        private Image _siamImage;
        private Image _tabbyImage;
        private bool _isComputerThinking = false;

        public CatToeForm()
        {
            InitializeComponent();
            _game = new TicTacToeGame();
            _cells = new PictureBox[3, 3];
            
            this.BackColor = Color.FromArgb(144, 238, 144); 
            
            LoadImages();
            CreateGrid();
        }

        private void LoadImages()
        {
            try
            {
                string resourcesPath = Path.Combine(AppContext.BaseDirectory, "Resources");
                
                if (!Directory.Exists(resourcesPath))
                {
                    Directory.CreateDirectory(resourcesPath);
                }

                string siamPath = Path.Combine(resourcesPath, "siam.gif");
                string tabbyPath = Path.Combine(resourcesPath, "tabby.gif");

                if (File.Exists(siamPath))
                {
                    _siamImage = Image.FromFile(siamPath);
                }
                if (File.Exists(tabbyPath))
                {
                    _tabbyImage = Image.FromFile(tabbyPath);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Fehler beim Laden der Bilder: " + ex.Message);
            }
        }

        private void CreateGrid()
        {
            int cellSize = 100;
            int padding = 10;
            
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    PictureBox pb = new PictureBox
                    {
                        Width = cellSize,
                        Height = cellSize,
                        Location = new Point(padding + c * (cellSize + padding), padding + r * (cellSize + padding)),
                        Tag = new Point(r, c),
                        BackColor = Color.Ivory, 
                        Cursor = Cursors.Hand,
                        SizeMode = PictureBoxSizeMode.Zoom, 
                        BorderStyle = BorderStyle.FixedSingle 
                    };
                    
                    pb.Paint += PictureBox_Paint;
                    pb.Click += PictureBox_ClickAsync;
                    
                    _cells[r, c] = pb;
                    this.Controls.Add(pb);
                }
            }
        }
        
        private void PictureBox_Paint(object sender, PaintEventArgs e)
        {
            PictureBox pb = sender as PictureBox;
            if (pb == null || pb.Image != null) return; 
            
            Point coords = (Point)pb.Tag;
            char cellContent = _game.GetBoard()[coords.X, coords.Y];
            if (cellContent != TicTacToeGame.Empty)
            {
                using (Font font = new Font("Segoe UI", 36, FontStyle.Bold))
                {
                    StringFormat format = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(cellContent.ToString(), font, Brushes.Black, new Rectangle(0, 0, pb.Width, pb.Height), format);
                }
            }
        }

        private async void PictureBox_ClickAsync(object sender, EventArgs e)
        {
            // Input-Sperre: Klicks ignorieren, während die KI denkt
            if (_isComputerThinking) return;

            PictureBox pb = sender as PictureBox;
            if (pb == null) return;
            
            Point coords = (Point)pb.Tag;
            char currentPlayer = _game.CurrentPlayer;
            
            // Mensch ist per Definition immer Spieler X. Wir ignorieren Clicks, wenn Tabby eigentlich dran sein sollte (Sicherheitscheck).
            if (currentPlayer != TicTacToeGame.PlayerX) return;
            
            if (ProcessMove(pb, coords.X, coords.Y, currentPlayer))
            {
                // Wenn Spieler X erfolgreich gezogen hat und noch keiner gewonnen hat, ist die KI dran.
                if (_game.CheckWin() == GameState.Playing && _game.CurrentPlayer == TicTacToeGame.PlayerO)
                {
                    await LetComputerPlayAsync();
                }
            }
        }

        private async Task LetComputerPlayAsync()
        {
            _isComputerThinking = true;
            
            // Die kleine "Denkpause" für eine natürliche Tabby KI (halbe Sekunde)
            await Task.Delay(500);

            var bestMove = _game.GetBestMove();
            if (bestMove.HasValue)
            {
                PictureBox pb = _cells[bestMove.Value.row, bestMove.Value.col];
                ProcessMove(pb, bestMove.Value.row, bestMove.Value.col, TicTacToeGame.PlayerO);
            }

            _isComputerThinking = false;
        }

        private bool ProcessMove(PictureBox pb, int row, int col, char playerToken)
        {
            if (_game.MakeMove(row, col, playerToken))
            {
                if (playerToken == TicTacToeGame.PlayerX) 
                {
                    if (_siamImage != null) pb.Image = _siamImage;
                    else pb.Invalidate(); 
                }
                else 
                {
                    if (_tabbyImage != null) pb.Image = _tabbyImage;
                    else pb.Invalidate(); 
                }
                
                // Wir zwingen die PictureBox hier, sich sofort neu zu malen.
                // Ansonsten würde die UI den Zug womöglich erst nach der MessageBox anzeigen!
                pb.Update(); 
                
                CheckGameState();
                return true;
            }
            return false;
        }

        private void CheckGameState()
        {
            GameState state = _game.CheckWin();
            
            if (state != GameState.Playing)
            {
                if (state == GameState.PlayerXWins)
                {
                    MessageBox.Show("Die Siam-Katzen haben die Weltherrschaft übernommen!", "Miau!", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (state == GameState.PlayerOWins)
                {
                    MessageBox.Show("Die Tabby-KI hat dich überlistet! Mehr Katzenminze für die Maschinen!", "System Error!", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else if (state == GameState.Draw)
                {
                    MessageBox.Show("Unentschieden! Beide Katzen sind eingeschlafen.", "Zzz...", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                
                ResetUI();
            }
        }

        private void ResetUI()
        {
            _game.ResetGame();
            foreach (var pb in _cells)
            {
                pb.Image = null;
                pb.Invalidate();
            }
            _isComputerThinking = false;
        }

        protected override void OnClosed(EventArgs e)
        {
            _siamImage?.Dispose();
            _tabbyImage?.Dispose();
            base.OnClosed(e);
        }
    }
}
