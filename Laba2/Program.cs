using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace Laba2
{
    internal class Program
    {
        static void Main()
        {
            Console.Write("Введите тип обьекта, чтобы создать обьект и изменить его свойства: ");
            Type tipa = Type.GetType($"Laba2.{Convert.ToString(Console.ReadLine())}");
            if (tipa != null) {
                object conf = Activator.CreateInstance(tipa);
                PropertyInfo[] props = tipa.GetProperties();

                foreach(PropertyInfo prop in props) {
                    RangeAttribute range = prop.GetCustomAttribute<RangeAttribute>();
                    if (prop.IsDefined(typeof(HideAttribute), false)) continue;

                    again:
                    Console.Write($"Введите {prop.Name}: ");
                    string val = Console.ReadLine();

                    try {
                        object converted = Convert.ChangeType(val, prop.PropertyType);

                        if (prop.IsDefined(typeof(RangeAttribute), false) && (range.Smaller > (int)converted || range.Higher < (int)converted))
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("Значение вне рамок!");
                            Console.ForegroundColor = ConsoleColor.White;
                            goto again;
                        }

                        prop.SetValue(conf, converted);
                    } catch {
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine($"твой '{val}' не может быть {prop.PropertyType}");
                        Console.ForegroundColor = ConsoleColor.White;
                        goto again;
                    }
                }

                Console.WriteLine("-----------------");

                foreach(PropertyInfo prop in props) {
                    Console.WriteLine($"{prop.Name} {prop.GetValue(conf)}");
                }
            }
        }
    }
}
