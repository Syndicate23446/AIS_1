using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using Model;

namespace ConsoleApp
{
    internal class Program
    {
        static readonly Logic logic = new Logic();
        static bool tickHappened = false;
        static bool gameOver = false;
        static string currentTitle = "";

        static void Main(string[] args)
        {
            logic.SubsribeToTick(() => tickHappened = true);
            logic.GameOver += () => gameOver = true;
            try { Console.OutputEncoding = Encoding.UTF8; } catch { }

            logic.SubsribeToTick(() => tickHappened = true);

            MainMenu();

            logic.Dispose();
        }

        /// <summary>
        /// Заменяет Console.ReadLine: пока пользователь печатает,
        /// на каждый тик перерисовывает верхнюю строку с золотом.
        /// </summary>
        static string ReadLineLive()
        {
            var sb = new StringBuilder();
            while (true)
            {
                if (gameOver) HandleGameOver();
                if (tickHappened)
                {
                    tickHappened = false;
                    RefreshHeader();
                }

                if (Console.KeyAvailable)
                {
                    var k = Console.ReadKey(true);
                    if (k.Key == ConsoleKey.Enter)
                    {
                        Console.WriteLine();
                        return sb.ToString();
                    }
                    if (k.Key == ConsoleKey.Backspace)
                    {
                        if (sb.Length > 0)
                        {
                            sb.Length--;
                            Console.Write("\b \b");
                        }
                    }
                    else if (!char.IsControl(k.KeyChar))
                    {
                        sb.Append(k.KeyChar);
                        Console.Write(k.KeyChar);
                    }
                }
                else
                {
                    Thread.Sleep(20);
                }
            }
        }

        /// <summary>
        /// Заменяет Console.ReadKey: ждёт любую клавишу,
        /// попутно обновляя шапку по тику.
        /// </summary>
        static void ReadKeyLive()
        {
            while (!Console.KeyAvailable)
            {
                if (gameOver) HandleGameOver();
                if (tickHappened)
                {
                    tickHappened = false;
                    RefreshHeader();
                }
                Thread.Sleep(20);
            }
            Console.ReadKey(true);
        }

        static void Pause()
        {
            Console.WriteLine("\nНажмите любую клавишу...");
            ReadKeyLive();
        }
        static void HandleGameOver()
        {
            try { Console.Clear(); } catch { }
            Console.WriteLine("================================================");
            Console.WriteLine("                 ВЫ ПРОИГРАЛИ!");
            Console.WriteLine("================================================");
            Console.WriteLine("У вас закончилось золото, и нет дохода от армии. Как вы вообще умумдрились?!");
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
            logic.Dispose();
            Environment.Exit(0);
        }

        static string BuildHeader(string title)
        {
            return $"<==> {title} <==> Золото: {logic.Gold} <==> Доход/тик: {logic.GoldPerTick} <==> Цена генерации: {logic.RandomUnitCost} <==>";
        }

        /// <summary>Печатает заголовок и подчёркивание, ставит курсор в начало следующей строки.</summary>
        static void BeginScreen(string title)
        {
            currentTitle = title;
            Console.Clear();
            Console.WriteLine(BuildHeader(title));
            Console.WriteLine(new string('-', Math.Min(BuildHeader(title).Length, SafeWidth)));
        }

        /// <summary>Перерисовывает только строку 0 (заголовок с золотом), не трогая ввод.</summary>
        static void RefreshHeader()
        {
            int x, y;
            try { x = Console.CursorLeft; y = Console.CursorTop; }
            catch { return; }

            try
            {
                Console.SetCursorPosition(0, 0);
                string line = BuildHeader(currentTitle);
                if (line.Length > SafeWidth) line = line.Substring(0, SafeWidth);
                Console.Write(line.PadRight(SafeWidth));
                Console.SetCursorPosition(x, y);
            }
            catch { }
        }

        static int SafeWidth
        {
            get
            {
                try { return Math.Max(40, Console.WindowWidth - 1); }
                catch { return 79; }
            }
        }

        static void MainMenu()
        {
            while (true)
            {
                BeginScreen("ГЛАВНОЕ МЕНЮ");
                Console.WriteLine("1. Моя армия");
                Console.WriteLine("2. Магазин");
                string prestigeTag;
                if (logic.IsMaxPrestige)
                {
                    prestigeTag = "(макс.)";
                }
                else if (logic.CanPrestige)
                {
                    prestigeTag = "(доступен)";
                }
                else
                {
                    prestigeTag = "(нужно " + logic.PrestigeIncomeRequirement + "/тик)";
                }

                Console.WriteLine("3. Престиж ×" + logic.IncomeMultiplier + " " + prestigeTag);
                Console.WriteLine("0. Выход");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "1": ArmyMenu(); break;
                    case "2": ShopMenu(); break;
                    case "3": PrestigeMenu(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("\nНеверный ввод.");
                        Pause();
                        break;
                }
            }
        }

        static void ArmyMenu()
        {
            string sortBy = null;
            string groupBy = null;
            bool descending = false;

            while (true)
            {
                BeginScreen("МОЯ АРМИЯ");

                var display = BuildDisplay(logic.GetPlayerUnits(), sortBy, descending, groupBy);

                if (display.Count == 0)
                {
                    Console.WriteLine("У вас пока нет юнитов. Купите кого-нибудь в магазине!");
                    Pause();
                    return;
                }

                PrintUnits(display, groupBy, sellPrice: true);

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine($"Сортировка:  {(sortBy ?? "нет")} ({(descending ? "убыв." : "возр.")})");
                Console.WriteLine($"Группировка: {(groupBy ?? "нет")}");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Продать юнита");
                Console.WriteLine("2. Изменить сортировку");
                Console.WriteLine("3. Изменить группировку");
                Console.WriteLine("4. Переключить направление сортировки");
                Console.WriteLine("0. Назад");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "0": return;
                    case "1": SellUnit(display); break;
                    case "2": sortBy = ChooseSort(); break;
                    case "3": groupBy = ChooseGroup(); break;
                    case "4": descending = !descending; break;
                }
            }
        }

        static void SellUnit(List<Entity> display)
        {
            Console.Write("\nНомер юнита для продажи: ");
            if (int.TryParse(ReadLineLive(), out int idx) && idx > 0 && idx <= display.Count)
            {
                var unit = display[idx - 1];
                if (logic.SellPlayerUnit(unit.id))
                    Console.WriteLine($"\n{unit.Name} продан за {unit.Price / 2} золота.");
                else
                    Console.WriteLine("\nНе удалось продать юнита.");
            }
            else
                Console.WriteLine("\nНеверный номер.");
            Pause();
        }

        static void ShopMenu()
        {
            string sortBy = null;
            string groupBy = null;
            bool descending = false;

            while (true)
            {
                BeginScreen("МАГАЗИН ЮНИТОВ");

                var display = BuildDisplay(logic.GetUnitCatalog(), sortBy, descending, groupBy);

                if (display.Count == 0)
                    Console.WriteLine("Каталог пуст.");
                else
                    PrintUnits(display, groupBy, sellPrice: false);

                Console.WriteLine("\n--------------------------------------------------");
                Console.WriteLine($"Сортировка:  {(sortBy ?? "нет")} ({(descending ? "убыв." : "возр.")})");
                Console.WriteLine($"Группировка: {(groupBy ?? "нет")}");
                Console.WriteLine("--------------------------------------------------");
                Console.WriteLine("1. Купить юнита");
                Console.WriteLine($"2. Добавить случайного юнита (цена: {logic.RandomUnitCost})");
                Console.WriteLine("3. Редактировать юнита");
                Console.WriteLine("4. Удалить юнита из каталога");
                Console.WriteLine("5. Изменить сортировку");
                Console.WriteLine("6. Изменить группировку");
                Console.WriteLine("7. Переключить направление сортировки");
                Console.WriteLine("0. Назад");
                Console.Write("\nВаш выбор: ");

                switch (ReadLineLive())
                {
                    case "0": return;
                    case "1": BuyUnit(display); break;
                    case "2": AddRandomUnit(); break;
                    case "3": EditCatalogUnit(display); break;
                    case "4": RemoveCatalogUnit(display); break;
                    case "5": sortBy = ChooseSort(); break;
                    case "6": groupBy = ChooseGroup(); break;
                    case "7": descending = !descending; break;
                }
            }
        }

        static void PrestigeMenu()
        {
            BeginScreen("ПРЕСТИЖ");

            Console.WriteLine("Текущий уровень:  " + logic.PrestigeLevel);
            Console.WriteLine("Множитель дохода: ×" + logic.IncomeMultiplier);
            Console.WriteLine("Доход сейчас:     " + logic.GoldPerTick + "/тик");

            if (logic.IsMaxPrestige)
            {
                Console.WriteLine("\nДостигнут максимальный уровень престижа.");
                Pause();
                return;
            }

            Console.WriteLine("Требуется доход:  " + logic.PrestigeIncomeRequirement + "/тик");

            if (!logic.CanPrestige)
            {
                Console.WriteLine("\nНедостаточный доход для престижа.");
                Pause();
                return;
            }

            Console.Write("\nВыполнить престиж? (y/n): ");
            string answer = ReadLineLive().Trim().ToLower();
            if (answer == "y")
            {
                logic.Prestige();
                Console.WriteLine("\nПрестиж выполнен! Новый множитель: ×" + logic.IncomeMultiplier);
            }
            else
            {
                Console.WriteLine("\nОтменено.");
            }
            Pause();
        }

        static void BuyUnit(List<Entity> display)
        {
            Console.Write("\nНомер юнита для покупки: ");
            if (int.TryParse(ReadLineLive(), out int idx) && idx > 0 && idx <= display.Count)
            {
                var unit = display[idx - 1];
                if (logic.BuyUnit(unit.id))
                    Console.WriteLine($"\n{unit.Name} успешно куплен!");
                else
                    Console.WriteLine("\nОшибка: недостаточно золота.");
            }
            else
                Console.WriteLine("\nНеверный номер.");
            Pause();
        }

        static void AddRandomUnit()
        {
            BeginScreen("СЛУЧАЙНЫЙ ЮНИТ");

            Console.WriteLine($"Стоимость генерации: {logic.RandomUnitCost} золота");
            Console.WriteLine($"Ваше золото:        {logic.Gold}");
            Console.WriteLine();

            Race race = ReadEnum<Race>("Раса");

            var result = logic.AddRandomUnitToCatalog(race);

            switch (result)
            {
                case AddRandomResult.Success:
                    Console.WriteLine($"\nСлучайный юнит добавлен в каталог!");
                    Console.WriteLine($"Следующая генерация будет стоить {logic.RandomUnitCost} золота.");
                    break;

                case AddRandomResult.NotEnoughGold:
                    Console.WriteLine($"\nНедостаточно золота. Нужно {logic.RandomUnitCost}, у вас {logic.Gold}.");
                    break;

                case AddRandomResult.NoMoreUnits:
                    Console.WriteLine(
                        $"\nБольше нельзя сгенерировать юнитов расы «{race}» — все возможные варианты уже есть в каталоге.");
                    break;
            }

            Pause();
        }

        static void EditCatalogUnit(List<Entity> display)
        {
            if (display.Count == 0) return;

            Console.Write("\nНомер юнита для редактирования: ");
            if (!int.TryParse(ReadLineLive(), out int idx) || idx <= 0 || idx > display.Count)
            {
                Console.WriteLine("\nНеверный номер.");
                Pause();
                return;
            }

            var unit = display[idx - 1];
            Console.WriteLine($"\nРедактирование: {unit.Name}");
            Console.WriteLine($"Текущий доход: {unit.GetBaseYield()}, текущая цена: {unit.Price}");

            int newYield = ReadIntMin("Новый доход (>= 0): ", 0);
            int newPrice = ReadIntMin("Новая цена (>= 1): ", 1);

            if (logic.EditCatalogUnit(unit.id, newYield, newPrice))
                Console.WriteLine("\nЮнит обновлён!");
            else
                Console.WriteLine("\nНе удалось обновить юнита.");
            Pause();
        }

        static void RemoveCatalogUnit(List<Entity> display)
        {
            Console.Write("\nНомер юнита для удаления: ");
            if (int.TryParse(ReadLineLive(), out int idx) && idx > 0 && idx <= display.Count)
            {
                var unit = display[idx - 1];
                logic.RemoveCatalogUnit(unit.id);
                Console.WriteLine($"\n{unit.Name} удалён из каталога.");
            }
            else
                Console.WriteLine("\nНеверный номер.");
            Pause();
        }

        static List<Entity> BuildDisplay(IReadOnlyList<Entity> entities, string sortBy, bool descending, string groupBy)
        {
            IEnumerable<Entity> sorted = entities;
            switch (sortBy)
            {
                case "Name": sorted = entities.OrderBy(e => e.Name); break;
                case "Level": sorted = entities.OrderBy(e => e.Level); break;
                case "Yield": sorted = entities.OrderBy(e => e.Yield); break;
                case "Price": sorted = entities.OrderBy(e => e.Price); break;
            }
            if (descending) sorted = sorted.Reverse();
            var list = sorted.ToList();

            if (groupBy == null) return list;

            var result = new List<Entity>();
            var groups = groupBy == "Race"
                ? list.GroupBy(e => e.Race.ToString())
                : list.GroupBy(e => e.Rank.ToString());
            foreach (var g in groups)
                result.AddRange(g);
            return result;
        }

        static void PrintUnits(List<Entity> display, string groupBy, bool sellPrice)
        {
            string currentGroup = null;
            for (int i = 0; i < display.Count; i++)
            {
                var unit = display[i];

                if (groupBy != null)
                {
                    string g = groupBy == "Race" ? unit.Race.ToString() : unit.Rank.ToString();
                    if (g != currentGroup)
                    {
                        currentGroup = g;
                        Console.WriteLine($"\n--- {g} ---");
                    }
                }

                int price = sellPrice ? unit.Price / 2 : unit.Price;
                string priceLabel = sellPrice ? "Продажа" : "Цена";
                Console.WriteLine(
                    $"  {i + 1,3}. {unit.Name,-25} | Ур: {unit.Level,3} | Доход: {unit.Yield,6} | {priceLabel}: {price}");
            }
        }

        static string ChooseSort()
        {
            BeginScreen("СОРТИРОВКА");
            Console.WriteLine("1. По имени");
            Console.WriteLine("2. По уровню");
            Console.WriteLine("3. По доходу");
            Console.WriteLine("4. По цене");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВыбор: ");
            switch (ReadLineLive())
            {
                case "1": return "Name";
                case "2": return "Level";
                case "3": return "Yield";
                case "4": return "Price";
                default: return null;
            }
        }

        static string ChooseGroup()
        {
            BeginScreen("ГРУППИРОВКА");
            Console.WriteLine("1. По расе");
            Console.WriteLine("2. По рангу");
            Console.WriteLine("0. Отмена");
            Console.Write("\nВыбор: ");
            switch (ReadLineLive())
            {
                case "1": return "Race";
                case "2": return "Rank";
                default: return null;
            }
        }

        static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = ReadLineLive();
                if (!string.IsNullOrWhiteSpace(input)) return input.Trim();
                Console.WriteLine("Ошибка: строка не может быть пустой.");
            }
        }

        static int ReadIntMin(string prompt, int min)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(ReadLineLive(), out int v) && v >= min)
                    return v;
                Console.WriteLine($"Ошибка: нужно целое число >= {min}.");
            }
        }

        static T ReadEnum<T>(string label) where T : struct, Enum
        {
            string options = string.Join(", ", Enum.GetNames(typeof(T)));
            while (true)
            {
                Console.Write($"{label} ({options}): ");
                if (Enum.TryParse<T>(ReadLineLive(), true, out var r) && Enum.IsDefined(typeof(T), r))
                    return r;
                Console.WriteLine($"Ошибка: неверное значение. Доступные: {options}");
            }
        }
    }
}