namespace TicTacToe
{
    public class Board
    {
        private string[] cells;

        public Board()
        {
            cells = new string[9];
            for (int i = 0; i < cells.Length; i++)
                cells[i] = "-";
        }

        public void Display()
        {
            System.Console.WriteLine();
            for (int row = 0; row < 3; row++)
            {
                int start = row * 3;
                System.Console.WriteLine(" " + string.Join(" | ",
                    cells[start], cells[start + 1], cells[start + 2]));
                if (row < 2)
                    System.Console.WriteLine("---+---+---");
            }
            System.Console.WriteLine();
        }

        public bool MakeMove(int position, string symbol)
        {
            int index = position - 1;
            if (index < 0 || index >= 9 || cells[index] != "-")
                return false;
            cells[index] = symbol;
            return true;
        }

        public bool CheckWinner(string symbol)
        {
            int[,] lines = {
                {0,1,2}, {3,4,5}, {6,7,8},
                {0,3,6}, {1,4,7}, {2,5,8},
                {0,4,8}, {2,4,6}
            };

            for (int i = 0; i < lines.GetLength(0); i++)
            {
                if (cells[lines[i,0]] == symbol &&
                    cells[lines[i,1]] == symbol &&
                    cells[lines[i,2]] == symbol)
                    return true;
            }
            return false;
        }

        public bool IsFull()
        {
            foreach (string cell in cells)
                if (cell == "-") return false;
            return true;
        }
    }
}
