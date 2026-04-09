using MineSweeper.Helpers;
using MineSweeper.Models;
using System.Windows.Input;

namespace MineSweeper.ViewModels
{
    public class CellViewModel : BaseViewModel
    {
        private readonly Cell _cell;

        public int Row { get; }
        public int Column { get; }

        public bool IsRevealed => _cell.IsRevealed;
        public bool IsMine => _cell.IsMine;
        public bool IsFlagged => _cell.IsFlagged;
        public int AdjacentMines => _cell.AdjacentMines;
        public bool IsGameActive { get; set; } = true;


        public ICommand ClickCommand { get; set; }
        public ICommand RightClickCommand { get; set; }

        public CellViewModel(Cell cell, int row, int col)
        {
            _cell = cell;
            Row = row;
            Column = col;
        }

        public void Refresh()
        {
            OnPropertyChanged(nameof(IsRevealed));
            OnPropertyChanged(nameof(IsMine));
            OnPropertyChanged(nameof(IsFlagged));
            OnPropertyChanged(nameof(AdjacentMines));
        }
    }
}