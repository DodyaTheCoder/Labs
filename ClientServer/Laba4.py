import argparse as porc
from abc import ABC, abstractmethod

class Order:
    def __init__(self, num: str):
      self.number = num

class User(ABC):
   @abstractmethod
   def create(self):
       pass
   
   def __init__(self, lastn: str, firstn: str, teleph: str, address: str):
        self.lastname = lastn
        self.firstname = firstn
        self.telephone = teleph
        self.address = address
    

class Employee(User):
    def __init__(self, lastname: str, firstname: str, telephone: str, address: str, position: str, salary: float):
        super().__init__(lastname, firstname, telephone, address)
        self.position = position
        self.salary = salary

    def create(self):
        with open("users.txt", "a", encoding="utf-8") as file:
            print("cock")
            file.write(f"{self.lastname};{self.firstname};{self.telephone};{self.address};{self.position};{self.salary}\n")

class Client(User):
    def __init__(self, lastname: str, firstname: str, telephone: str, address: str, order: Order):
            super().__init__(lastname, firstname, telephone, address)
            self.order = order
    def create(self):
        with open("users.txt", "a", encoding="utf-8") as file:
            file.write(f"{self.lastname};{self.firstname};{self.telephone};{self.order}\n")

class CArgparse:
    def __init__(self):
        self.parser = porc.ArgumentParser()
        self.configure_arguments()

    def configure_arguments(self):
        self.parser.add_argument(
            '--mode', 
            choices=['auto', 'manual'], 
            default='auto'
        )

        self.parser.add_argument('--type', type=str)
        self.parser.add_argument('--lastname', type=str)
        self.parser.add_argument('--firstname', type=str)
        self.parser.add_argument('--telephone', type=str)
        self.parser.add_argument('--address', type=str)
        self.parser.add_argument('--position', type=str)
        self.parser.add_argument('--salary', type=float)
        self.parser.add_argument('--order', type=str)

    def parse(self):
        return self.parser.parse_args()

class CScenario:
    def __init__(self, args):
        self.args = args

    def run(self):
        if self.args.mode == "manual":
            self.run_auto()
        else:
            self.run_manual()

    def run_auto(self):

        if (self.args.type == "employee"):
            user = Employee(
                self.args.lastname,
                self.args.firstname,
                self.args.telephone,
                self.args.address,
                self.args.position,
                self.args.salary
            )
        elif (self.args.type == "client"):
            user = Client(
                self.args.lastname,
                self.args.firstname,
                self.args.telephone,
                self.args.address,
                Order(self.args.order)
            )
        user.create()

    def run_manual(self):
        type = input("Введите тип пользователя: ")
        
        lastname = input("Введите фамилию: ")
        firstname = input("Введите имя: ")
        telephone = input("Введите телефон: ")
        address = input("Введите адрес: ")

        if (type == "employee"):
            position = input("Введите должность: ")
            
            while True:
                try:
                    salary = float(input("Введите зарплату (число): "))
                    break
                except ValueError:
                    print("Ошибка! Зарплата должна быть числом. Попробуйте еще раз.")

            user = Employee(lastname, firstname, telephone, address, position, salary)
        elif (type == "client"):
            order = Order(input("Введите номер заказа: "))
            user = Client(lastname, firstname, telephone, address, order)
        user.create()

parser = CArgparse()
argas = parser.parse()

scene = CScenario(argas)
scene.run()