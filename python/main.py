from player import Player
from game import Game

def main():
    name1 = input("Enter the name of Player 1 (X): ")
    name2 = input("Enter the name of Player 2 (O): ")
    player1 = Player(name1, "X")
    player2 = Player(name2, "O")
    game = Game(player1, player2)
    game.play()

if __name__ == "__main__":
    main()
