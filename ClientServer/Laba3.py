import random as rnd

m = int(input("Введите ширину лабиринта: "))
n = int(input("Введите высоту лабиринта: "))
buff = []
for i in range(n):
    buff.append([])

for i in range(n):
    for j in range(m):
        buff[i].append(' ')

def slice(x, y, w, h, k=0, r=0):
    if w > 3 and h > 3:
        if w > h:
            globals()["wallp"+str(k)] = 2*rnd.randint(1,int(w/2))-1
            globals()["dirkap"+str(k)] = 2*rnd.randint(0,int((h-1)/2))
            for i in range(h):
                if i != globals()["dirkap"+str(k)]:
                    buff[y+i][x+globals()["wallp"+str(k)]] = '#'

            stroka = ""
            print('#'*(m+2))
            for i in range(n):
                for j in range(m):
                    stroka += buff[i][j] 
                print('#'+stroka+'#')
                stroka = ""
            print('#'*(m+2))
            print("")

            slice(x+globals()["wallp"+str(k)]+1, y, w-globals()["wallp"+str(k)]-1, h, k+1, r+1)
            slice(x, y, globals()["wallp"+str(k)], h, k+2, r+1)
        else:
            globals()["wallp"+str(k)] = 2*rnd.randint(1,int(h/2))-1
            globals()["dirkap"+str(k)] = 2*rnd.randint(0,int((w-1)/2))
            for i in range(w):
                if i != globals()["dirkap"+str(k)]:
                    buff[y+globals()["wallp"+str(k)]][x+i] = '#'

            stroka = ""
            print('#'*(m+2))
            for i in range(n):
                for j in range(m):
                    stroka += buff[i][j] 
                print('#'+stroka+'#')
                stroka = ""
            print('#'*(m+2))
            print("")
            
            slice(x, y+globals()["wallp"+str(k)]+1, w, h-globals()["wallp"+str(k)]-1, k+1, r+1)
            slice(x, y, w, globals()["wallp"+str(k)], k+2, r+1)
        
slice(0, 0, m, n)
input()