using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Лаба1
{
    internal class LoopList<T> {
        private static int counter = 0;
        public int Length { get; private set; }
        private LoopItem<T> item;

        public LoopList(T value) {
            LoopItem<T> looper = new LoopItem<T>(value);
            item = looper;
            Length++;
        }

        public LoopList() {
            Length = 0;
        }

        public void addNext(T value) {

            LoopItem<T> item = new LoopItem<T>(value);
            if (this.item == null) {
                this.item = item;
            } else if (Length == 1) {
                this.item.next = item;
                this.item.prev = item;
                item.next = this.item;
                item.prev = this.item;
            } else {
                item.prev = this.item;
                item.next = this.item.next;
                this.item.next.prev = item;
                this.item.next = item;
            }
            Length++;
        }

        public void addPrev(T value) {

            LoopItem<T> itema = new LoopItem<T>(value);
            if (this.item == null) {
                this.item = itema;
            } else if (Length == 1) {
                this.item.next = itema;
                this.item.prev = itema;
                itema.next = this.item;
                itema.prev = this.item;
            } else {
                itema.next = this.item;
                itema.prev = this.item.prev;
                this.item.prev.next = itema;
                this.item.prev = itema;
            }

            Console.SetCursorPosition(0, 0);
            if (item.next == item)
            {
                Console.WriteLine(1);
            } else if (item.next.next == item)
            {
                Console.WriteLine(2);
            } else if (item.prev == item)
            {
                Console.WriteLine(3);
            }

                Length++;
        }

        public void RemoveNext() {
             if (Length > 1) {
                item.next = item.next.next;
                item.next.prev = item;
            } else {
                item.next = null;
            }
             Length--;
        }

        public void RemoveCurrent() {
            PrevItem();
            RemoveNext();
        }

        public void RemovePrev()
        {
            if (Length > 1)
            {
                item.prev = item.prev.prev;
                item.prev.next = item;
            }
            else
            {
                item.prev = null;
            }
            Length--;
        }

        public T getValue() {
            return item.value;
        }

        public LoopList<T> NextItem() {
            item = item.next;
            return this;
        }

        public LoopList<T> NextItem(int steps) {
            for (int i = 0; i < steps; i++)
            {
                NextItem();
            }
            return this;
        }

        public LoopList<T> PrevItem() {
            item = item.prev;
            return this;
        }

        public LoopList<T> PrevItem(int steps)
        {
            for (int i = 0; i < steps; i++)
            {
                item = item.prev;
            }
            return this;
        }

        public override string ToString() {
            string ret = "";

            for (int i = 0; i < Length; i++) {
                ret += getValue().ToString();
                ret += ", ";
                this.NextItem();
            }
            return ret;
        }
    }

    internal class LoopItem<T> {
        public LoopItem<T> prev;
        public T value;
        private static int count;
        public int id;
        public LoopItem<T> next;
        public LoopItem(LoopItem<T> pprev, LoopItem<T> pnext, T value) {
            this.prev = pprev;
            this.next = pnext;
            this.value = value;
        }

        public LoopItem(LoopItem<T> ita, T value)
        {
            id = count;
            count++;
            this.prev = ita;
            this.next = ita;
            this.value = value;
        }

        public LoopItem(T value) { 
            this.value = value;
            prev = this;
            next = this;
        }

        public override string ToString() {
            return base.ToString();
        }

        public override bool Equals(object obj)
        {
            if (obj is LoopItem<T> lu)
            {
                return this.id == lu.id;
            }

            return base.Equals(obj);
        }
    }
}
