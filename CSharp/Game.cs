namespace TicTacToe
{
    public class Game
    {
        private Board board;
        private Player[] players;
        private int currentPlayerIndex;

        public Game(Player player1, Player player2)
        {
            board = new Board();
            players = new Player[] { player1, player2 };
            currentPlayerIndex = 0;
        }

        private void SwitchPlayer()
        {
            currentPlayerIndex = 1 - currentPlayerIndex;
        }

        public void Play()
        {
            System.Console.WriteLine("\nWelcome to Tic-Tac-Toe!");
            System.Console.WriteLine("Positions:");
            System.Console.WriteLine("1 | 2 | 3\n--+---+--\n4 | 5 | 6\n--+---+--\n7 | 8 | 9");

            while (true)
            {
                board.Display();
                Player player = players[currentPlayerIndex];
                System.Console.Write($"{player.Name} ({player.Symbol}), choose a position: ");
                string input = System.Console.ReadLine();

                int position;
                if (!int.TryParse(input, out position))
                {
                    System.Console.WriteLine("Please enter a number from 1 to 9.");
                    continue;
                }

                if (!board.MakeMove(position, player.Symbol))
                {
                    System.Console.WriteLine("Invalid move. Choose an empty position from 1 to 9.");
                    continue;
                }

                if (board.CheckWinner(player.Symbol))
                {
                    board.Display();
                    System.Console.WriteLine($"{player.Name} ({player.Symbol}) wins!");
                    break;
                }

                if (board.IsFull())
                {
                    board.Display();
                    System.Console.WriteLine("The game is a draw!");
                    break;
                }

                SwitchPlayer();
            }
        }
    }
}
