using System;
using System.Collections.Generic;
using System.Text;

namespace Laba4
{
    internal static class RecipeManager
    {
        public static List<Recipe> Recipes = [];
        public static void CreateRecipe(List<ItemStack> dic, ItemStack result, int wasted) {
            Recipes.Add(new(dic, result, wasted));
        }

        public static void RegisterRecipes() {
            CreateRecipe([new("Песок",1), new("Растение",1)], new("Растение",2), 3);
            CreateRecipe([new("Железная Руда", 1)], new("Железный Слиток", 1), 2);
            CreateRecipe([new("Медная Руда", 2)], new("Медный Слиток", 1), 1);
            CreateRecipe([new("Кремниевый Кластер", 4)], new("Очищеный Кремний", 1), 1);
            CreateRecipe([new("Песок", 5)], new("Стекло", 1), 2);
            CreateRecipe([new("Растение", 3)], new("Еда", 1, 15), 1);

            CreateRecipe([new("Железный Слиток", 2)], new("Железная Пластина", 1), 2);
            CreateRecipe([new("Железный Слиток", 2)], new("Комплект Металлических Компонентов", 3), 3);
            CreateRecipe([new("Медный Слиток", 1)], new("Медный Провод", 4), 1);
            CreateRecipe([new("Очищеный Кремний", 1)], new("Оптическое Волокно", 6), 4);

            CreateRecipe([new("Очищеный Кремний", 1), new("Медный Провод", 2), new("Оптическое Волокно", 1)], new("Электроника", 1), 5);
            CreateRecipe([new("Железная Пластина", 1), new("Комплект Металлических Компонентов", 2), new("Медный Провод", 3), new("Электроника", 1)], new("Мотор", 1), 7);
            CreateRecipe([new("Железная Пластина", 3), new("Комплект Металлических Компонентов", 2), new("Медный Провод", 5), new("Оптическое Волокно", 2), new("Электроника", 4)], new("Системный Блок Компьютера", 1), 10);
            CreateRecipe([new("Стекло", 2), new("Железная Пластина", 1), new("Комплект Металлических Компонентов", 1), new("Медный Провод", 5), new("Оптическое Волокно", 2), new("Электроника", 4)], new("Экран Вывода", 1), 7);
            CreateRecipe([new("Железная Пластина", 5), new("Комплект Металлических Компонентов", 8), new("Медный Провод", 2), new("Оптическое Волокно", 1), new("Электроника", 1), new("Мотор",4)], new("Двигатель", 1), 15);
            CreateRecipe([new("Железная Пластина", 5), new("Комплект Металлических Компонентов", 8), new("Медный Провод", 6), new("Оптическое Волокно", 5), new("Системный Блок Компьютера", 1), new("Экран Вывода", 2), new("Двигатель",1)], new("Починка Корабля", 1), 16);
        }
    }
}
