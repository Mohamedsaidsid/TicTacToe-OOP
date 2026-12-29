from board import Board

class Game:
    def __init__(self, player1, player2):
        self.board = Board()
        self.players = [player1, player2]
        self.current_player_index = 0

    def switch_player(self):
        self.current_player_index = 1 - self.current_player_index

    def play(self):
        print("\nWelcome to Tic-Tac-Toe!")
        print("Positions:")
        print("1 | 2 | 3\n--+---+--\n4 | 5 | 6\n--+---+--\n7 | 8 | 9")

        while True:
            self.board.display()
            player = self.players[self.current_player_index]
            try:
                position = int(input(f"{player.name} ({player.symbol}), choose a position: "))
            except ValueError:
                print("Please enter a number from 1 to 9.")
                continue

            if not self.board.make_move(position, player.symbol):
                print("Invalid move. Choose an empty position from 1 to 9.")
                continue

            if self.board.check_winner(player.symbol):
                self.board.display()
                print(f"{player.name} ({player.symbol}) wins!")
                break

            if self.board.is_full():
                self.board.display()
                print("The game is a draw!")
                break

            self.switch_player()
