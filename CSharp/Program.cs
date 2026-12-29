namespace TicTacToe
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.Write("Enter the name of Player 1 (X): ");
            string name1 = System.Console.ReadLine();

            System.Console.Write("Enter the name of Player 2 (O): ");
            string name2 = System.Console.ReadLine();

            Player player1 = new Player(name1, "X");
            Player player2 = new Player(name2, "O");

            Game game = new Game(player1, player2);
            game.Play();
        }
    }
}
