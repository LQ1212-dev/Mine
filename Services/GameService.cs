using MineSweeper.Models;

namespace MineSweeper.Services
{
    public class GameService
    {
        private readonly Random _random = new();

        public Board Board { get; private set; }

        public void InitializeEmpty(int rows, int cols)
        {
            Board = new Board(rows, cols);
        }

        public void GenerateSafeBoard(int safeRow, int safeCol, int mines)
        {
            int placed = 0;

            while (placed < mines)
            {
                int r = _random.Next(Board.Rows);
                int c = _random.Next(Board.Columns);

                if (Board.Cells[r, c].IsMine)
                    continue;

                if (Math.Abs(r - safeRow) <= 1 && Math.Abs(c - safeCol) <= 1)
                    continue;

                Board.Cells[r, c].IsMine = true;
                placed++;
            }

            CalculateNumbers();
        }

        public void Reveal(int r, int c)
        {
            var cell = Board.Cells[r, c];

            if (cell.IsRevealed || cell.IsFlagged)
                return;

            cell.IsRevealed = true;

            if (cell.IsMine)
                return;

            if (cell.AdjacentMines == 0)
                FloodFill(r, c);
        }

        private void CalculateNumbers()
        {
            for (int r = 0; r < Board.Rows; r++)
                for (int c = 0; c < Board.Columns; c++)
                {
                    if (Board.Cells[r, c].IsMine) continue;

                    int count = 0;

                    for (int i = -1; i <= 1; i++)
                        for (int j = -1; j <= 1; j++)
                        {
                            int nr = r + i;
                            int nc = c + j;

                            if (nr >= 0 && nr < Board.Rows &&
                                nc >= 0 && nc < Board.Columns &&
                                Board.Cells[nr, nc].IsMine)
                            {
                                count++;
                            }
                        }

                    Board.Cells[r, c].AdjacentMines = count;
                }
        }

        private void FloodFill(int r, int c)
        {
            for (int i = -1; i <= 1; i++)
                for (int j = -1; j <= 1; j++)
                {
                    int nr = r + i;
                    int nc = c + j;

                    if (nr < 0 || nr >= Board.Rows ||
                        nc < 0 || nc >= Board.Columns)
                        continue;

                    var neighbor = Board.Cells[nr, nc];

                    if (!neighbor.IsRevealed && !neighbor.IsMine)
                    {
                        neighbor.IsRevealed = true;

                        if (neighbor.AdjacentMines == 0)
                            FloodFill(nr, nc);
                    }
                }
        }
    }
}