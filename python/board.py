class Board:
    def __init__(self):
        self.cells = ["-"] * 9

    def display(self):
        print()
        for row in range(3):
            start = row * 3
            print(" " + " | ".join(self.cells[start:start + 3]))
            if row < 2:
                print("---+---+---")
        print()

    def make_move(self, position, symbol):
        index = position - 1
        if index < 0 or index >= 9 or self.cells[index] != "-":
            return False
        self.cells[index] = symbol
        return True

    def check_winner(self, symbol):
        lines = [
            (0, 1, 2), (3, 4, 5), (6, 7, 8),
            (0, 3, 6), (1, 4, 7), (2, 5, 8),
            (0, 4, 8), (2, 4, 6)
        ]
        for a, b, c in lines:
            if self.cells[a] == self.cells[b] == self.cells[c] == symbol:
                return True
        return False

    def is_full(self):
        return "-" not in self.cells
