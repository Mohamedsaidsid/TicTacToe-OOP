namespace TicTacToe
{
    public class Player
    {
        public string Name { get; set; }
        public string Symbol { get; private set; }

        public Player(string name, string symbol)
        {
            Name = name;
            Symbol = symbol;
        }

        public void DisplayInfo()
        {
            System.Console.WriteLine($"{Name} plays as {Symbol}");
        }
    }
}
