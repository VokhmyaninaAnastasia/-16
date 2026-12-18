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
        public void Input()
        {
            while (true)
            {
                Console.Write("Введите название файла: ");
                string fileName = Console.ReadLine();
                if (!String.IsNullOrWhiteSpace(fileName))
                {
                    FileName = fileName;
                    break;
                }
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Ошибка: Название файла не может быть пустым! Попробуйте снова.");
                Console.ResetColor();
            }

            while (true)
            {
                Console.Write("Введите размер файла (МБ): ");
                string fileSizeInput = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(fileSizeInput))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Размер файла не может быть пустым! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                if (!Double.TryParse(fileSizeInput, out double fileSize))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Размер должен быть числом! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                if (fileSize <= 0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Размер должен быть больше нуля! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                FileSize = fileSize;
                break;
            }

            while (true)
            {
                Console.Write("Введите уровень опасности (1-5): ");
                string level = Console.ReadLine();
                if (String.IsNullOrWhiteSpace(level))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Уровень опасности не может быть пустым! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                if (!Int32.TryParse(level, out int threatLevel))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Уровень опасности должен быть целым числом! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                if (threatLevel < 1 || threatLevel > 5)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка: Уровень опасности должен быть от 1 до 5! Попробуйте снова.");
                    Console.ResetColor();
                    continue;
                }
                ThreatLevel = threatLevel;
                break;
            }
        }
        public void Output()
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("\n--- Информация о вредоносном файле ---");
            Console.ResetColor();
            Console.WriteLine("Название: " + FileName);
            Console.WriteLine("Размер: " + FileSize + " МБ");
            Console.WriteLine("Уровень опасности: " + ThreatLevel);
        }

        // расчетный метод условного индекса опасности файла
        public double CalculateRisk()
        {
            return FileSize * ThreatLevel;
        }
    }
    class Program
    {
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.DarkRed;
            Console.WriteLine("Ошибка: " + ex.Message);
            Console.ForegroundColor = ConsoleColor.White;
        }

        static void Main(string[] args)
        {
            Console.Clear();
            Console.Title = "Практическая работа 16";
            Console.BackgroundColor = ConsoleColor.Black;
            Console.ForegroundColor = ConsoleColor.White;

            Console.WriteLine("---Программа вредоносный файл---");
            Console.WriteLine("Здравствуйте!");

            bool repeat = true;
            try
            {
                do
                {
                    Console.Clear();

                    Console.WriteLine("---ВРЕДОНОСНЫЙ ФАЙЛ---");

                    MaliciousFile file = new MaliciousFile();
                    file.Input();
                    file.Output();
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("\n---Вредность файла ---");
                    Console.WriteLine("Название файла: " + file.FileName);
                    Console.WriteLine("Размер файла: " + file.FileSize + " МБ");
                    Console.WriteLine("Условный индекс опасности: " + file.CalculateRisk());
                    Console.ResetColor();

                    Console.Write("\nВведите любой символ для продолжения (Enter - выход): ");
                    string answer = Console.ReadLine();
                    repeat = !String.IsNullOrEmpty(answer);

                } while (repeat);
            }
            catch (ArgumentException aex)
            {
                HandleError(aex);
            }
            catch (Exception ex)
            {
                HandleError(ex);
            }
            Console.ReadKey();
        }
    }
}
