using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SudokuGame
{
    public partial class MainForm : Form
    {
        private int[,] board = new int[9, 9];
        private int[,] solution = new int[9, 9];
        private bool[,] fixedCells = new bool[9, 9];
        private Button[,] cells = new Button[9, 9];
        private Random rnd = new Random();
        private Button? selectedCell = null;
        private int selectedRow = -1;
        private int selectedCol = -1;

        public MainForm()
        {
            InitializeComponent();
            CreateBoard();
            NewGame();
        }

        private void CreateBoard()
        {
            tableLayoutPanel.Controls.Clear();
            tableLayoutPanel.ColumnCount = 9;
            tableLayoutPanel.RowCount = 9;
            tableLayoutPanel.ColumnStyles.Clear();
            tableLayoutPanel.RowStyles.Clear();

            for (int i = 0; i < 9; i++)
            {
                tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11.11f));
                tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 11.11f));
            }

            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Button btn = new Button();
                    btn.Dock = DockStyle.Fill;
                    btn.Margin = new Padding(1);
                    btn.Font = new Font("Segoe UI", 16, FontStyle.Bold);
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 1;
                    btn.Tag = new Point(r, c);
                    btn.Click += Cell_Click;
                    cells[r, c] = btn;
                    tableLayoutPanel.Controls.Add(btn, c, r);
                }
            }
        }

        private void NewGame()
        {
            selectedCell = null;
            selectedRow = -1;
            selectedCol = -1;
            GeneratePuzzle(40);
            UpdateBoard();
            statusLabel.Text = "Выберите клетку и нажмите цифру 1-9 (или 0 для очистки)";
        }

        private void GeneratePuzzle(int emptyCount)
        {
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                {
                    board[i, j] = 0;
                    solution[i, j] = 0;
                    fixedCells[i, j] = false;
                }

            FillDiagonalBoxes();
            Solve(0, 0, solution);

            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    board[i, j] = solution[i, j];

            List<(int, int)> cellsList = new List<(int, int)>();
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    cellsList.Add((i, j));

            for (int k = cellsList.Count - 1; k > 0; k--)
            {
                int idx = rnd.Next(k + 1);
                var tmp = cellsList[k];
                cellsList[k] = cellsList[idx];
                cellsList[idx] = tmp;
            }

            for (int k = 0; k < emptyCount && k < cellsList.Count; k++)
            {
                int r = cellsList[k].Item1;
                int c = cellsList[k].Item2;
                board[r, c] = 0;
            }

            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    if (board[i, j] != 0)
                        fixedCells[i, j] = true;
        }

        private void FillDiagonalBoxes()
        {
            for (int box = 0; box < 9; box += 3)
            {
                List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        int idx = rnd.Next(nums.Count);
                        solution[box + i, box + j] = nums[idx];
                        nums.RemoveAt(idx);
                    }
            }
        }

        private bool Solve(int row, int col, int[,] grid)
        {
            if (row == 9) return true;
            if (col == 9) return Solve(row + 1, 0, grid);
            if (grid[row, col] != 0) return Solve(row, col + 1, grid);

            List<int> candidates = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
            for (int k = candidates.Count - 1; k > 0; k--)
            {
                int idx = rnd.Next(k + 1);
                int tmp = candidates[k];
                candidates[k] = candidates[idx];
                candidates[idx] = tmp;
            }

            foreach (int num in candidates)
            {
                if (IsSafe(grid, row, col, num))
                {
                    grid[row, col] = num;
                    if (Solve(row, col + 1, grid)) return true;
                    grid[row, col] = 0;
                }
            }
            return false;
        }

        private bool IsSafe(int[,] grid, int row, int col, int num)
        {
            for (int i = 0; i < 9; i++)
                if (grid[row, i] == num || grid[i, col] == num) return false;

            int boxRow = row - row % 3;
            int boxCol = col - col % 3;
            for (int i = 0; i < 3; i++)
                for (int j = 0; j < 3; j++)
                    if (grid[boxRow + i, boxCol + j] == num) return false;

            return true;
        }

        private void UpdateBoard()
        {
            for (int r = 0; r < 9; r++)
            {
                for (int c = 0; c < 9; c++)
                {
                    Button btn = cells[r, c];
                    int val = board[r, c];

                    if (val == 0)
                        btn.Text = "";
                    else
                        btn.Text = val.ToString();

                    if (fixedCells[r, c])
                    {
                        btn.BackColor = Color.FromArgb(220, 220, 230);
                        btn.ForeColor = Color.Black;
                        btn.Enabled = true;
                    }
                    else
                    {
                        btn.BackColor = Color.White;
                        btn.ForeColor = Color.FromArgb(0, 90, 180);
                        btn.Enabled = true;
                    }

                    bool thickTop = r % 3 == 0;
                    bool thickLeft = c % 3 == 0;
                    btn.FlatAppearance.BorderColor = Color.FromArgb(100, 100, 120);
                }
            }

            if (selectedRow >= 0 && selectedCol >= 0 && !fixedCells[selectedRow, selectedCol])
            {
                cells[selectedRow, selectedCol].BackColor = Color.FromArgb(180, 210, 255);
            }
        }

        private void Cell_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn) return;
            Point p = (Point)btn.Tag;
            int r = p.X;
            int c = p.Y;

            if (fixedCells[r, c])
            {
                statusLabel.Text = "Эту клетку менять нельзя";
                return;
            }

            selectedRow = r;
            selectedCol = c;
            selectedCell = btn;
            UpdateBoard();
            statusLabel.Text = $"Клетка [{r + 1},{c + 1}] выбрана. Нажмите цифру 1-9 или 0";
        }

        private void MainForm_KeyDown(object? sender, KeyEventArgs e)
        {
            if (selectedRow < 0 || selectedCol < 0) return;
            if (fixedCells[selectedRow, selectedCol]) return;

            int num = -1;
            if (e.KeyCode >= Keys.D0 && e.KeyCode <= Keys.D9)
                num = e.KeyCode - Keys.D0;
            else if (e.KeyCode >= Keys.NumPad0 && e.KeyCode <= Keys.NumPad9)
                num = e.KeyCode - Keys.NumPad0;
            else if (e.KeyCode == Keys.Back || e.KeyCode == Keys.Delete)
                num = 0;

            if (num >= 0 && num <= 9)
            {
                board[selectedRow, selectedCol] = num;
                UpdateBoard();
                CheckGameEnd();
            }
        }

        private void CheckGameEnd()
        {
            if (!IsComplete()) return;

            if (IsValidSolution())
            {
                statusLabel.Text = "Поздравляем! Судоку решено правильно!";
                MessageBox.Show("Поздравляем! Вы правильно решили Судоку!", "Победа", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                statusLabel.Text = "Судоку заполнено, но есть ошибки.";
                MessageBox.Show("Судоку заполнено, но есть ошибки. Проверьте решение.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private bool IsComplete()
        {
            for (int i = 0; i < 9; i++)
                for (int j = 0; j < 9; j++)
                    if (board[i, j] == 0) return false;
            return true;
        }

        private bool IsValidSolution()
        {
            for (int i = 0; i < 9; i++)
            {
                bool[] rowCheck = new bool[10];
                bool[] colCheck = new bool[10];
                for (int j = 0; j < 9; j++)
                {
                    if (board[i, j] < 1 || board[i, j] > 9) return false;
                    if (rowCheck[board[i, j]]) return false;
                    rowCheck[board[i, j]] = true;
                    if (colCheck[board[j, i]]) return false;
                    colCheck[board[j, i]] = true;
                }
            }

            for (int box = 0; box < 9; box++)
            {
                bool[] boxCheck = new bool[10];
                int startRow = (box / 3) * 3;
                int startCol = (box % 3) * 3;
                for (int i = 0; i < 3; i++)
                    for (int j = 0; j < 3; j++)
                    {
                        int val = board[startRow + i, startCol + j];
                        if (boxCheck[val]) return false;
                        boxCheck[val] = true;
                    }
            }
            return true;
        }

        private void newGameButton_Click(object? sender, EventArgs e)
        {
            NewGame();
        }

        private void checkButton_Click(object? sender, EventArgs e)
        {
            if (!IsComplete())
            {
                statusLabel.Text = "Ещё есть пустые клетки";
                return;
            }
            CheckGameEnd();
        }
    }
}
