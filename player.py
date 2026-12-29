class Player:
    def __init__(self, name, symbol):
        self.name = name
        self.symbol = symbol

    def display_info(self):
        print(f"{self.name} plays as {self.symbol}")
