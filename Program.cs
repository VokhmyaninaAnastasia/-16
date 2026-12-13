//*************************************************************************************
//*Практическая работа №16                                                            *
//* Выполнила: Вохмянина А.Р., группа 2-ИСП                                           *
//* Задание: Разработка класса: объявление, создания экземпляров класса               *
//*************************************************************************************
using System;

namespace работа_16
{
    class MaliciousFile
    {
        // Свойства класса
        public string FileName { get; set; }
        public double FileSize { get; set; }
        public int ThreatLevel { get; set; }
        // Конструктор по умолчанию
        public MaliciousFile()
        {
            FileName = " ";
            FileSize = 0;
            ThreatLevel = 0;
        }
        // Метод ввода данных
        public void Input()
        {
            Console.Write("Введите название файла: ");
            FileName = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(FileName))
                throw new ArgumentException("Название файла не может быть пустым!");

            Console.Write("Введите размер файла (МБ): ");
            string fileSizeInput = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(fileSizeInput))
                throw new ArgumentException("Размер файла не может быть пустым!");
            if (!Double.TryParse(fileSizeInput, out double fileSize))
                throw new FormatException("Размер должен быть числом!");
            if (fileSize <= 0)
                throw new ArgumentOutOfRangeException("Размер должен быть больше нуля!");
            FileSize = fileSize; // ИСПРАВЛЕНО: записываем в свойство класса

            Console.Write("Введите уровень опасности (1-5): ");
            string level = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(level))
                throw new ArgumentException("Уровень опасности не может быть пустым!");
            if (!Int32.TryParse(level, out int threatLevel))
                throw new FormatException("Уровень опасности должен быть целым числом!");
            if (threatLevel < 1 || threatLevel > 5)
                throw new ArgumentOutOfRangeException("Уровень опасности должен быть от 1 до 5!");
            ThreatLevel = threatLevel;
        }
        // Метод вывода информации
        public void Output()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- Информация о вредоносном файле ---");
            Console.ResetColor();
            Console.WriteLine("Название:          " + FileName);
            Console.WriteLine("Размер:            " + FileSize + " МБ");
            Console.WriteLine("Уровень опасности: " + ThreatLevel);
        }
        // Единственный расчетный метод
        public double CalculateRisk()
        {
            return FileSize * ThreatLevel;
        }
    }

    class Program
    {
        // Отдельная функция обработки ошибок (согласно заданию)
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\n[ОШИБКА]: " + ex.Message);
            Console.ResetColor();
        }
        // Вспомогательный метод: запрос на повтор
        static string AskToRepeat()
        {
            string answer = "";
            while (true)
            {
                Console.Write("\nПовторить программу? (да/нет): ");
                answer = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(answer))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка! Введите 'да' или 'нет'.");
                    Console.ResetColor();
                    continue;
                }

                if (String.Equals(answer, "да", StringComparison.OrdinalIgnoreCase) || String.Equals(answer, "нет", StringComparison.OrdinalIgnoreCase))
                {
                    return answer;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка! Введите 'да' или 'нет'.");
                Console.ResetColor();
            }
        }
        static void Main(string[] args)
        {
            Console.Clear();
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;
            Console.Title = "Практическая работа №16";

            string answer = "да";
            while (string.Equals(answer, "да", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("=== ВРЕДОНОСНЫЙ ФАЙЛ ===");
                    Console.ResetColor();

                    MaliciousFile file = new MaliciousFile();
                    file.Input();
                    file.Output();

                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\nУсловный индекс опасности: " + file.CalculateRisk());
                    Console.ResetColor();
                }
                catch (FormatException fex)
                {
                    HandleError(fex);
                }
                catch (ArgumentOutOfRangeException aoorex)
                {
                    HandleError(aoorex);
                }
                catch (ArgumentException aex)
                {
                    HandleError(aex);
                }
                catch (Exception ex)
                {
                    HandleError(ex);
                }
                answer = AskToRepeat();
            }
            Console.ReadKey();
        }
    }
}
