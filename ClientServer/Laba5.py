import sqlite3
import readchar
import subprocess

going = True
dab = sqlite3.connect('basa.db')
c = dab.cursor()

class Appl():

    def __CLS(self):
        subprocess.run('cls', shell=True)

    def __addDrunkType(self):
        name = str(input('введите название нового типа пьяницы: '))
        c.execute("SELECT * FROM [Drunk Species] WHERE name=?", (name,))
        if (len(c.fetchall()) == 0):
            c.execute("INSERT INTO [Drunk Species] (name) VALUES (?)", (name,))
        else:
            print("такой тип уже существует")
            input()
        dab.commit()

    def __addDrunk(self):
        name = str(input('введите имя нового пьяницы для учёта: '))
        c.execute("SELECT * FROM [Drunk Species]")
        types = c.fetchall()
        page = 0
        maxpage = len(types)//20
        selector = 0
        while True:
            self.__CLS()
            maxsel = (20 if len(types)-page*20 >= 20 else len(types)-page*20) - 1

            for i in range(20*page, 20*(page+1)):
                if (i >= len(types)):
                    print("")
                else:
                    if selector == i%20:
                        print(f"[{types[i][1]}]")
                    else:
                        print(f" {types[i][1]} ")
            print(f"{page}/{maxpage}")

            key = readchar.readkey()
            if key == readchar.key.UP:
                selector -= 1
                if (selector < 0):
                    selector = maxsel
            elif key == readchar.key.DOWN:
                selector += 1
                if (selector > maxsel):
                    selector = 0
            elif key == readchar.key.RIGHT and page < maxpage:
                page += 1
            elif key == readchar.key.LEFT and page > 0:
                page -= 1
            elif key == readchar.key.ENTER:
                typo = types[page*20+selector][0]
                break
        c.execute("INSERT INTO [Drunkers] (name, drunk_type) VALUES (?, ?)", (name, typo))
        dab.commit()

    def __addStore(self):
        dab.commit()

    def __addVisit(self):
        dab.commit()
        

    def StartApp(self):
        while (True):
            choice = int(input("Укажите действие, которое вы желаете совершить:" \
            "\n1 - добавить новый тип пьяницы" \
            "\n2 - добавить нового пьяницу в учёт" \
            "\n3 - добавить новый магазин в учёт" \
            "\n4 - добавить новое посещение пьяницей магазина" \
            "\n"))

            if (choice == 1):
                self.__addDrunkType()
            elif (choice == 2):
                self.__addDrunk()
            elif (choice == 3):
                self.__addStore()
            elif (choice == 4):
                self.__addVisit()
            else:
                break
            
            self.__CLS()

app = Appl()
app.StartApp()

dab.close()