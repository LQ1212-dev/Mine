using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MineSweeper.Models
{
    public class Board
    {
        public int Rows { get; }
        public int Columns { get; }
        public Cell[,] Cells { get; }

        public Board(int rows, int columns)
        {
            Rows = rows;
            Columns = columns;
            Cells = new Cell[rows, columns];

            for (int i = 0; i < rows; i++)
                for (int j = 0; j < columns; j++)
                    Cells[i, j] = new Cell();
        }
    }
}
