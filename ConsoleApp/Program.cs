using System;
using System.Collections.Generic;
using BusinessLogic;

namespace ConsoleApp
{
    internal class Program
    {
        static Logic logic = new Logic();
        static void Main(string[] args)
        {
            bool exit = false;
            while (!exit)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Показать все сущности");
                Console.WriteLine("2. Создать сущность");
                Console.WriteLine("3. Редактировать сущность");
                Console.WriteLine("4. Удалить сущность");
                Console.WriteLine("5. Вызвать бизнес-функцию");
                Console.WriteLine("0. Выход");
                Console.Write("Выбор: ");
                switch (Console.ReadLine())
                {
                    case "1": ShowAll(); break;
                    case "2": CreateEntity(); break;
                    case "3": EditEntity(); break;
                    case "4": DeleteEntity(); break;
                    case "5": ExecuteFunction(); break;
                    case "0": exit = true; break;
                }
            }
        }

        static bool ShowAll()
        {
            var infos = logic.GetAllEntityInfos();
            if (infos.Count == 0)
            {
                Console.WriteLine("Список пуст.");
                return false;
            }
            for (int i = 0; i < infos.Count; i++)
            {
                Console.WriteLine($"{i + 1}: {infos[i]}");
            }
            return true;
        }

        static void CreateEntity()
        {
            var typeNames = logic.GetAvailableEntityTypeNames();
            if (typeNames.Count == 0)
            {
                Console.WriteLine("Нет доступных типов.");
                return;
            }

            Console.WriteLine("Доступные типы:");
            for (int i = 0; i < typeNames.Count; i++)
                Console.WriteLine($"{i + 1}: {typeNames[i]}");

            Console.Write("Выберите тип (номер): ");
            if (!int.TryParse(Console.ReadLine(), out int typeIndex) || typeIndex < 0 || typeIndex > typeNames.Count)
                return;

            string typeName = typeNames[typeIndex - 1];
            var descriptor = logic.GetEntityTypeDescriptor(typeName);

            var args = new string[descriptor.ConstructorParameters.Count];
            for (int i = 0; i < descriptor.ConstructorParameters.Count; i++)
            {
                var param = descriptor.ConstructorParameters[i];
                Console.Write($"Введите {param.DisplayName}: ");
                args[i] = Console.ReadLine();
            }

            try
            {
                if (logic.CreateEntityFromStrings(typeName, args, out string info))
                    Console.WriteLine($"Создано: {info}");
                else
                    Console.WriteLine("Не удалось создать.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void EditEntity()
        {
            if (!ShowAll()) return;
            Console.Write("Введите индекс для редактирования: ");
            if (!int.TryParse(Console.ReadLine(), out int index))
                return;

            var properties = logic.GetEntityProperties(index - 1);
            if (properties == null)
            {
                Console.WriteLine("Неверный индекс.");
                return;
            }

            var newValues = new Dictionary<string, string>();
            foreach (var prop in properties)
            {
                Console.Write($"Свойство '{prop.DisplayName}' = {prop.CurrentValue} ({prop.TypeName}). Новое значение (пусто – пропустить): ");
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                    newValues[prop.Name] = input;
            }

            if (newValues.Count > 0)
            {
                if (logic.UpdateEntityFromStrings(index - 1, newValues))
                    Console.WriteLine("Обновлено.");
                else
                    Console.WriteLine("Ошибка обновления.");
            }
            else
            {
                Console.WriteLine("Ничего не изменено.");
            }
        }

        static void DeleteEntity()
        {
            if (!ShowAll()) return;
            Console.Write("Введите индекс для удаления: ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                if (logic.RemoveEntity(index - 1))
                    Console.WriteLine("Удалено.");
                else
                    Console.WriteLine("Неверный индекс.");
            }
        }

        static void ExecuteFunction()
        {
            if (!ShowAll()) return;
            Console.Write("Введите индекс сущности: ");
            if (!int.TryParse(Console.ReadLine(), out int index)) return;

            var methodNames = logic.GetEntityMethodNames(index - 1);
            if (methodNames.Count == 0)
            {
                Console.WriteLine("Нет доступных методов.");
                return;
            }

            Console.WriteLine("Доступные методы:");
            for (int i = 0; i < methodNames.Count; i++)
                Console.WriteLine($"{i + 1}: {methodNames[i]}");

            Console.Write("Выберите метод (номер): ");
            if (!int.TryParse(Console.ReadLine(), out int methodIndex) ||
                methodIndex < 0 || methodIndex > methodNames.Count)
                return;

            string methodName = methodNames[methodIndex - 1];
            string result = logic.ExecuteFunction(index - 1, methodName);
            Console.WriteLine(result);
        }
    }
}
