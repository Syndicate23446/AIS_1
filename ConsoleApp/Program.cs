using System;
using System.Collections.Generic;
using System.Linq;
using Model;

namespace ConsoleApp
{
    internal class Program
    {

        static void Main(string[] args)
        {
            Logic logic = new Logic();

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"<=====> ГЛАВНОЕ МЕНЮ <=====> Золото: {logic.Gold} <=====>");
                Console.WriteLine("1. Магазин");
                Console.WriteLine("2. Моя армия");
                Console.WriteLine("0. Выход");
                Console.Write("\nВыберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShopMenu(logic);
                        break;
                    case "2":
                        ArmyMenu(logic);
                        break;
                    case "0":
                        return;
                    default:
                        Console.WriteLine("Неверный ввод. Нажмите любую клавишу...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        /// <summary>
        /// Метод магазина
        /// </summary>
        /// <param name="logic">На вход идёт экземпляр логики</param>
        static void ShopMenu(Logic logic)
        {
            List<Entity> filtered = null;

            while (true)
            {
                Console.Clear();
                Console.WriteLine("<=====> МАГАЗИН ЮНИТОВ <+====>");

                List<Entity> catalog;
                if (filtered == null)
                    catalog = logic.GetUnitCatalog().ToList();
                else
                    catalog = filtered;

                if (catalog.Count == 0)
                {
                    Console.WriteLine("Каталог пуст.");
                }
                else
                {
                    for (int i = 0; i < catalog.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {catalog[i].Info()}");
                    }
                }

                Console.WriteLine($"\nВаше золото: {logic.Gold}\n");
                if (filtered != null)
                    Console.WriteLine("Фильтр: ВКЛ (нажмите 'R' для сброса)");

                Console.WriteLine("Введите номер юнита для покупки");
                Console.WriteLine("Или введите 'A', чтобы добавить своего юнита в каталог");
                Console.WriteLine("'F' - фильтр | 'R' - сбросить фильтр");
                Console.WriteLine("Или '0' для выхода в главное меню");
                Console.Write("\nВаш выбор: ");

                string input = Console.ReadLine();

                if (input == "0") break;

                if (input.ToUpper() == "A")
                {
                    AddCustomUnit(logic);
                    continue;
                }

                if (input.ToUpper() == "E") { EditCatalogUnit(logic, catalog); continue; }

                if (input.ToUpper() == "R") { filtered = null; continue; }

                if (input.ToUpper() == "F") { filtered = FilterMenu(logic); continue; }

                if (int.TryParse(input, out int index) && index > 0 && index <= catalog.Count)
                {
                    var selectedUnit = catalog[index - 1];
                    bool success = logic.BuyUnit(selectedUnit.id);

                    if (success)
                    {
                        Console.WriteLine($"\nУспешно куплен: {selectedUnit.Name}!");
                    }
                    else
                    {
                        Console.WriteLine("\nОшибка: Не хватает золота!");
                    }
                }
                else
                {
                    Console.WriteLine("\nНеверный ввод.");
                }

                Console.WriteLine("Нажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }
        /// <summary>
        /// Диалог со списком армии игрока
        /// </summary>
        /// <param name="logic">На вход идёт экземпляр логики</param>
        static void ArmyMenu(Logic logic)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("<====> МОЯ АРМИЯ <=====?");
                var units = logic.GetPlayerUnits();

                if (units.Count == 0)
                {
                    Console.WriteLine("У вас пока нет юнитов. Купите кого-нибудь в магазине!");
                    Console.WriteLine("\nНажмите любую клавишу для возврата...");
                    Console.ReadKey();
                    return;
                }

                for (int i = 0; i < units.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {units[i].Info()}");
                }

                Console.WriteLine("\nДействия:");
                Console.WriteLine("1. Отсортировать армию");
                Console.WriteLine("2. Сгруппировать армию");
                Console.WriteLine("3. Продать юнита");
                Console.WriteLine("0. Назад в главное меню");
                Console.Write("\nВыберите действие: ");

                switch (Console.ReadLine())
                {
                    case "0": return;
                    case "1": ShowSortMenu(logic); break;
                    case "2": ShowGroupingMenu(logic); break;
                    case "3":
                        Console.Write("\nНомер юнита для удаления: ");
                        if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= units.Count)
                        {
                            var u = units[idx - 1];
                            logic.SellPlayerUnit(u.id);
                            Console.WriteLine($"\nЮнит {u.Name} продан.");
                        }
                        else
                        {
                            Console.WriteLine("\nНеверный номер.");
                        }
                        Console.ReadKey();
                        break;
                }
            }
        }
        /// <summary>
        /// Подменю выбора сортировки армии. Сортирует список через LINQ и выводит результат.
        /// </summary>
        /// <param name="logic">На вход идёт экземпляр логики</param>
        static void ShowSortMenu(Logic logic)
        {
            Console.Clear();
            Console.WriteLine("=== СОРТИРОВКА ===");
            Console.WriteLine("1. По имени (А-Я)");
            Console.WriteLine("2. По имени (Я-А)");
            Console.WriteLine("3. По цене (возр.)");
            Console.WriteLine("4. По цене (убыв.)");
            Console.WriteLine("5. По здоровью (возр.)");
            Console.WriteLine("6. По здоровью (убыв.)");
            Console.WriteLine("7. По урону (возр.)");
            Console.WriteLine("8. По урону (убыв.)");
            Console.WriteLine("9. По защите (возр.)");
            Console.WriteLine("10. По уровню (возр.)");
            Console.Write("\nВаш выбор: ");

            var units = logic.GetPlayerUnits();
            IEnumerable<Entity> sorted;

            switch (Console.ReadLine())
            {
                case "1": sorted = units.OrderBy(u => u.Name); break;
                case "2": sorted = units.OrderByDescending(u => u.Name); break;
                case "3": sorted = units.OrderBy(u => u.Price); break;
                case "4": sorted = units.OrderByDescending(u => u.Price); break;
                case "5": sorted = units.OrderBy(u => u.Health); break;
                case "6": sorted = units.OrderByDescending(u => u.Health); break;
                case "7": sorted = units.OrderBy(u => u.Damage); break;
                case "8": sorted = units.OrderByDescending(u => u.Damage); break;
                case "9": sorted = units.OrderBy(u => u.Defense); break;
                case "10": sorted = units.OrderBy(u => u.Level); break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Console.ReadKey();
                    return;
            }

            Console.WriteLine("\n--- РЕЗУЛЬТАТ ---");
            foreach (var u in sorted)
                Console.WriteLine($" - {u.Info()}");

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
        /// <summary>
        /// Диалог создания нового юнита: запрашивает характеристики с проверкой ввода
        /// и передаёт их в <see cref="Logic.AddUnitToCatalog"
        /// </summary>
        /// <param name="logic">На вход идёт экземпляр логики</param>
        static void AddCustomUnit(Logic logic)
        {
            Console.Clear();
            Console.WriteLine("--- СОЗДАНИЕ СВОЕГО ЮНИТА ---");

            string name = ReadNonEmptyString("Введите имя: ");
            Race race = ReadEnum<Race>("Раса");
            Rank rank = ReadEnum<Rank>("Ранг");
            int health = ReadIntMin("Здоровье (мин. 1): ", 1);
            int damage = ReadIntMin("Урон (мин. 0): ", 0);
            int defense = ReadIntMin("Защита (мин. 0): ", 0);
            int price = ReadIntMin("Цена (мин. 1): ", 1);

            logic.AddUnitToCatalog(name, race, rank, health, damage, defense, price);
            Console.WriteLine("\nЮнит успешно добавлен!");
            Console.WriteLine("Нажмите любую клавишу...");
            Console.ReadKey();
        }
        /// <summary>
        /// Подменю фильтрации каталога. Возвращает отфильтрованный список
        /// или null, если пользователь отменил выбор.
        /// </summary>
        /// <param name="logic">На вход идёт экземпляр логики</param>
        /// <returns></returns>
        static List<Entity> FilterMenu(Logic logic)
        {
            Console.Clear();
            Console.WriteLine("=== ФИЛЬТР КАТАЛОГА ===");
            Console.WriteLine("1. Только то, что я могу купить");
            Console.WriteLine("2. Только определённой расы");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВаш выбор: ");

            string input = Console.ReadLine();

            if (input == "1")
            {
                return logic.GetAffordableUnits();
            }
            if (input == "2")
            {
                Console.Write("Раса (Человек, Эльф, Нежить, Небожитель, Демон): ");
                string raceInput = Console.ReadLine();

                Race race;
                if (Enum.TryParse(raceInput, true, out race))
                    return logic.GetUnitsByRace(race);

                Console.WriteLine("Неверная раса.");
                Console.ReadKey();
                return null;
            }

            return null;
        }
        /// <summary>
        /// Диалог редактирования юнита каталога. Пустое поле — «оставить прежнее значение».
        /// </summary>
        /// <param name="logic">Экземпляр логики</param>
        /// <param name="catalog">Каталог юнитов</param>
        static void EditCatalogUnit(Logic logic, IReadOnlyList<Entity> catalog)
        {
            Console.Clear();
            Console.WriteLine("--- РЕДАКТИРОВАНИЕ ЮНИТА ---");

            if (catalog.Count == 0)
            {
                Console.WriteLine("Каталог пуст.");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < catalog.Count; i++)
                Console.WriteLine($"{i + 1}. {catalog[i].Info()}");

            Console.Write("\nНомер юнита (0 - отмена): ");
            if (!int.TryParse(Console.ReadLine(), out int idx) || idx <= 0 || idx > catalog.Count)
            {
                Console.WriteLine("Отменено.");
                Console.ReadKey();
                return;
            }

            var old = catalog[idx - 1];
            Console.WriteLine($"\nРедактирование: {old.Name} (оставьте пустым — не менять)\n");

            Console.Write($"Здоровье [{old.Health}]: ");
            string s1 = Console.ReadLine();
            int health = old.Health;
            if (!string.IsNullOrWhiteSpace(s1) && int.TryParse(s1, out int h))
                health = h;

            Console.Write($"Урон [{old.Damage}]: ");
            string s2 = Console.ReadLine();
            int damage = old.Damage;
            if (!string.IsNullOrWhiteSpace(s2) && int.TryParse(s2, out int d))
                damage = d;

            Console.Write($"Защита [{old.Defense}]: ");
            string s3 = Console.ReadLine();
            int defense = old.Defense;
            if (!string.IsNullOrWhiteSpace(s3) && int.TryParse(s3, out int df))
                defense = df;

            Console.Write($"Цена [{old.Price}]: ");
            string s4 = Console.ReadLine();
            int price = old.Price;
            if (!string.IsNullOrWhiteSpace(s4) && int.TryParse(s4, out int p))
                price = p;

            bool ok = logic.EditCatalogUnit(old.id, health, damage, defense, price);
            Console.WriteLine(ok ? "\nЮнит обновлён!" : "\nОшибка: юнит не найден.");
            Console.ReadKey();
        }
        /// <summary>
        /// Подменю выбора группировки армии (по расе или рангу).
        /// </summary>
        /// <param name="logic">Экземпляр логики</param>
        static void ShowGroupingMenu(Logic logic)
        {
            Console.Clear();
            Console.WriteLine("=== ГРУППИРОВКА ===");
            Console.WriteLine("1. По расе");
            Console.WriteLine("2. По рангу");
            Console.Write("\nВаш выбор: ");

            switch (Console.ReadLine())
            {
                case "1": PrintGroupedUnits(logic.GetPlayerUnitsByRace()); break;
                case "2": PrintGroupedUnits(logic.GetPlayerUnitsByRank()); break;
                default:
                    Console.WriteLine("Неверный выбор.");
                    Console.ReadKey();
                    return;
            }

            Console.WriteLine("\nНажмите любую клавишу...");
            Console.ReadKey();
        }
        static void PrintGroupedUnits<TKey>(Dictionary<TKey, List<Entity>> groupedUnits)
        {
            Console.WriteLine("\n--- РЕЗУЛЬТАТ ГРУППИРОВКИ ---");
            foreach (var group in groupedUnits)
            {
                Console.WriteLine($"\nГруппа: {group.Key} (Всего: {group.Value.Count})");
                foreach (var unit in group.Value)
                    Console.WriteLine($" - {unit.Name}");
            }
        }
        /// <summary>
        /// Читает введённую из консоли строку и выводит сообщение, если она пуста, пока не будет введена непустая строка
        /// </summary>
        /// <param name="prompt">Сообщение на вывод пользователю</param>
        /// <returns>Строку</returns>
        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    return input.Trim();
                Console.WriteLine("Ошибка: строка не может быть пустой. Повторите.");
            }
        }
        /// <summary>
        /// Выводит сообщение на экран и принимает число из строки до тех пор, пока она не будет больше минимального
        /// </summary>
        /// <param name="prompt">Сообщение пользователю</param>
        /// <param name="min">Минимальное значение</param>
        /// <returns>Целое число</returns>
        static int ReadIntMin(string prompt, int min)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                int value;
                if (int.TryParse(input, out value) && value >= min)
                    return value;
                Console.WriteLine($"Ошибка: нужно целое число >= {min}. Повторите.");
            }
        }
        /// <summary>
        /// Выводит сообщение пользователю и список доступных Enum для ввода, также читает строку до тех пор, 
        /// пока не будет введён корректный Enum
        /// </summary>
        /// <typeparam name="T">Enum, который должен быть введён</typeparam>
        /// <param name="label">Сообщение пользователю</param>
        /// <returns>Enum</returns>
        static T ReadEnum<T>(string label) where T : struct, Enum
        {
            string options = string.Join(", ", Enum.GetNames(typeof(T)));
            while (true)
            {
                Console.Write($"{label} ({options}): ");
                string input = Console.ReadLine();

                T result;
                if (Enum.TryParse<T>(input, true, out result) && Enum.IsDefined(typeof(T), result))
                    return result;

                Console.WriteLine($"Ошибка: неверное значение. Доступные: {options}");
            }
        }
    }
}