using System;

namespace TicTacToeProject
{
    public enum GameState
    {
        Playing,
        PlayerXWins,
        PlayerOWins,
        Draw
    }

    public class TicTacToeGame
    {
        private char[,] _board;
        private int _movesCount;

        // Constants representing the player tokens and empty state
        public const char PlayerX = 'X';
        public const char PlayerO = 'O';
        public const char Empty = ' ';

        /// <summary>
        /// Indicates which player's turn it is ('X' or 'O').
        /// </summary>
        public char CurrentPlayer { get; private set; }

        public TicTacToeGame()
        {
            _board = new char[3, 3];
            ResetGame();
        }

        /// <summary>
        /// Resets the game board to its initial empty state.
        /// </summary>
        public void ResetGame()
        {
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    _board[r, c] = Empty;
                }
            }
            _movesCount = 0;
            CurrentPlayer = PlayerX; // Player X always starts
        }

        /// <summary>
        /// Returns a copy of the current board state.
        /// </summary>
        public char[,] GetBoard()
        {
            char[,] boardCopy = new char[3, 3];
            Array.Copy(_board, boardCopy, _board.Length);
            return boardCopy;
        }

        /// <summary>
        /// Attempts to make a move on the board.
        /// </summary>
        /// <param name="row">The row index (0-2).</param>
        /// <param name="col">The column index (0-2).</param>
        /// <param name="player">The player token ('X' or 'O').</param>
        /// <returns>True if the move was valid and applied, false otherwise.</returns>
        public bool MakeMove(int row, int col, char player)
        {
            // Check bounds
            if (row < 0 || row >= 3 || col < 0 || col >= 3)
            {
                return false; 
            }

            // Check if cell is already occupied
            if (_board[row, col] != Empty)
            {
                return false; 
            }

            // Verify valid player token
            if (player != PlayerX && player != PlayerO)
            {
                return false; 
            }

            // Apply move
            _board[row, col] = player;
            _movesCount++;

            // Automatically switch current player
            if (CurrentPlayer == PlayerX)
            {
                CurrentPlayer = PlayerO;
            }
            else
            {
                CurrentPlayer = PlayerX;
            }

            return true;
        }

        /// <summary>
        /// Checks the current state of the game.
        /// </summary>
        /// <returns>The current GameState.</returns>
        public GameState CheckWin()
        {
            // Check rows and columns for a win
            for (int i = 0; i < 3; i++)
            {
                // Rows
                if (_board[i, 0] != Empty && _board[i, 0] == _board[i, 1] && _board[i, 1] == _board[i, 2])
                {
                    return _board[i, 0] == PlayerX ? GameState.PlayerXWins : GameState.PlayerOWins;
                }

                // Columns
                if (_board[0, i] != Empty && _board[0, i] == _board[1, i] && _board[1, i] == _board[2, i])
                {
                    return _board[0, i] == PlayerX ? GameState.PlayerXWins : GameState.PlayerOWins;
                }
            }

            // Check diagonals
            if (_board[0, 0] != Empty && _board[0, 0] == _board[1, 1] && _board[1, 1] == _board[2, 2])
            {
                return _board[0, 0] == PlayerX ? GameState.PlayerXWins : GameState.PlayerOWins;
            }

            if (_board[0, 2] != Empty && _board[0, 2] == _board[1, 1] && _board[1, 1] == _board[2, 0])
            {
                return _board[0, 2] == PlayerX ? GameState.PlayerXWins : GameState.PlayerOWins;
            }

            // Check for a draw
            if (_movesCount == 9)
            {
                return GameState.Draw;
            }

            // Game is still actively playing
            return GameState.Playing;
        }

        /// <summary>
        /// Gibt den besten Zug für die KI zurück. Nutzt den unbesiegbaren Minimax-Algorithmus.
        /// </summary>
        public (int row, int col)? GetBestMove()
        {
            var emptyCells = new System.Collections.Generic.List<(int row, int col)>();
            for (int r = 0; r < 3; r++)
            {
                for (int c = 0; c < 3; c++)
                {
                    if (_board[r, c] == Empty)
                    {
                        emptyCells.Add((r, c));
                    }
                }
            }

            if (emptyCells.Count == 0) return null;

            // Wenn das Feld komplett leer ist (falls Tabby mal anfängt), 
            // machen wir einen reinen Zufallszug um direkt zu starten.
            if (emptyCells.Count == 9)
            {
                var rng = new Random();
                return emptyCells[rng.Next(emptyCells.Count)];
            }

            int bestScore = int.MinValue;
            var bestMoves = new System.Collections.Generic.List<(int row, int col)>();

            foreach (var cell in emptyCells)
            {
                // Temporär den Zug auf dem Board simulieren
                _board[cell.row, cell.col] = PlayerO;
                _movesCount++;

                // Minimax aufrufen 
                // depth: 0, isMaximizing: false (da im nächsten Schritt der Mensch (X) dran wäre)
                int score = Minimax(false, 0);

                // Zug rückgängig machen
                _board[cell.row, cell.col] = Empty;
                _movesCount--;

                // Ist der Zug besser als das bisher gefundene?
                if (score > bestScore)
                {
                    bestScore = score;
                    bestMoves.Clear();
                    bestMoves.Add(cell);
                }
                // Ist der Zug genauso gut wie das bisher gefundene Optimum?
                else if (score == bestScore)
                {
                    bestMoves.Add(cell);
                }
            }

            // Aus den *optimalen* Zügen zufällig einen auswählen, 
            // damit die KI nicht bei komplett identischen Wegen immer linear denselben auswählt (Varianz).
            var random = new Random();
            return bestMoves[random.Next(bestMoves.Count)];
        }

        private int Minimax(bool isMaximizing, int depth)
        {
            GameState state = CheckWin();

            // Tiefe einbeziehen:
            // Dadurch bevorzugt Minimax schnelle Siege und verzögert Niederlagen so gut es geht!
            if (state == GameState.PlayerOWins) return 10 - depth;
            if (state == GameState.PlayerXWins) return -10 + depth;
            if (state == GameState.Draw) return 0;

            if (isMaximizing)
            {
                int bestScore = int.MinValue;
                for (int r = 0; r < 3; r++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        if (_board[r, c] == Empty)
                        {
                            _board[r, c] = PlayerO;
                            _movesCount++;
                            
                            bestScore = Math.Max(bestScore, Minimax(false, depth + 1));
                            
                            _board[r, c] = Empty;
                            _movesCount--;
                        }
                    }
                }
                return bestScore;
            }
            else // Minimizing
            {
                int bestScore = int.MaxValue;
                for (int r = 0; r < 3; r++)
                {
                    for (int c = 0; c < 3; c++)
                    {
                        if (_board[r, c] == Empty)
                        {
                            _board[r, c] = PlayerX;
                            _movesCount++;
                            
                            bestScore = Math.Min(bestScore, Minimax(true, depth + 1));
                            
                            _board[r, c] = Empty;
                            _movesCount--;
                        }
                    }
                }
                return bestScore;
            }
        }
    }
}
