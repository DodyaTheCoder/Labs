import sqlite3
import readchar
import subprocess

going = True
dab = sqlite3.connect('basa.db')
c = dab.cursor()

c.execute("""
    CREATE TABLE IF NOT EXISTS [Drunk Species] (
        ID INTEGER NOT NULL PRIMARY KEY,
        name TEXT
    )
""")

c.execute("""
    CREATE TABLE IF NOT EXISTS Drunkers (
        ID INTEGER NOT NULL PRIMARY KEY,
        name TEXT,
        drunk_id INTEGER,
        FOREIGN KEY (drunk_id) REFERENCES [Drunk Species] (ID) ON DELETE CASCADE ON UPDATE CASCADE
    )
""")

c.execute("""
    CREATE TABLE IF NOT EXISTS Stores (
        ID INTEGER NOT NULL PRIMARY KEY,
        name TEXT
    )
""")

c.execute("""
    CREATE TABLE IF NOT EXISTS Visisted (
        drunk_id INTEGER,
        store_id INTEGER,
        PRIMARY KEY (drunk_id, store_id),
        FOREIGN KEY (drunk_id) REFERENCES Drunkers (ID) ON DELETE CASCADE ON UPDATE CASCADE,
        FOREIGN KEY (store_id) REFERENCES Stores (ID) ON DELETE CASCADE ON UPDATE CASCADE
    )
""")

class Appl():

    def __CLS(self):
        subprocess.run('cls', shell=True)

    def SelectFrom(self, types, isdrunkers=False):
        self.__CLS()
        page = 0
        maxpage = len(types)//20
        selector = 0
        while True:
            maxsel = (20 if len(types)-page*20 >= 20 else len(types)-page*20) - 1

            for i in range(20*page, 20*(page+1)):
                if (i >= len(types)):
                    print("")
                else:
                    if (isdrunkers): c.execute("SELECT name FROM [Drunk Species] WHERE ID=?", (types[i][2],))
                    if selector == i%20:
                        print(f"[{types[i][1]}]" if not isdrunkers else f"[{types[i][1]}] {c.fetchone()[0]}")
                    else:
                        print(f" {types[i][1]} " if not isdrunkers else f" {types[i][1]}  {c.fetchone()[0]}")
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
                selector = 0
            elif key == readchar.key.LEFT and page > 0:
                page -= 1
                selector = 0
            elif key == readchar.key.ENTER:
                return types[page*20 + selector][0]
            self.__CLS()

    def __addDrunkType(self):
        self.__CLS()
        name = str(input('введите название нового типа пьяницы: '))
        c.execute("SELECT * FROM [Drunk Species] WHERE name=?", (name,))
        if (len(c.fetchall()) == 0):
            c.execute("INSERT INTO [Drunk Species] (name) VALUES (?)", (name,))
        else:
            print("такой тип уже существует")

        dab.commit()

    def __addDrunk(self):
        self.__CLS()
        name = str(input('введите имя нового пьяницы для учёта: '))
        c.execute("SELECT * FROM [Drunk Species]")
        types = c.fetchall()

        c.execute("INSERT INTO Drunkers (name, drunk_id) VALUES (?,?)", (name, self.SelectFrom(types)))
        
        dab.commit()

    def __addStore(self):
        self.__CLS()
        name = str(input('введите название нового магазина: '))
        c.execute("INSERT INTO Stores (name) VALUES (?)", (name,))

        dab.commit()

    def __addVisit(self):
        self.__CLS()
        c.execute("SELECT * FROM Drunkers")
        drunks = c.fetchall()
        c.execute("SELECT * FROM Stores")
        stores = c.fetchall()

        c.execute("INSERT INTO Visited (drunk_id, store_id) VALUES (?,?)", (self.SelectFrom(drunks, True), self.SelectFrom(stores)))
        
        dab.commit()

    def StartApp(self):
        while (True):
            self.__CLS()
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
            

app = Appl()
app.StartApp()

dab.close()