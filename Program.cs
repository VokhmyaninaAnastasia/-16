//*************************************************************************************
//*Практическая работа №16                                                            *
//* Выполнила: Вохмянина А.Р., группа 2-ИСП                                           *
//* Задание: Разработка класса: объявление, создания экхемпляров класса               *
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
        // Конструктор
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
            string FileSize = Console.ReadLine();
            if (String.IsNullOrWhiteSpace(FileSize))
                throw new ArgumentException("Размер файла не может быть пустым!");
            if (!Double.TryParse(FileSize, out double fileSize))
                throw new FormatException("Размер должен быть числом!");
            if (fileSize <= 0)
                throw new ArgumentOutOfRangeException("Размер должен быть больше нуля!");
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
            Console.WriteLine("\nИнформация о вредоносном файле:");
            Console.WriteLine("Название: " + FileName);
            Console.WriteLine("Размер: " + FileSize + " МБ");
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
        // Обработка ошибок
        static void HandleError(Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("\nОшибка: " + ex.Message);
            Console.ResetColor();
        }
        static void Main(string[] args)
        {
                Console.Clear();
                Console.BackgroundColor = ConsoleColor.Black;
                Console.ForegroundColor = ConsoleColor.White;
                Console.Title = "Практическая работа №16";
            string answer = "да";
            while (answer.ToLower() == "да")
            {
                try
                {
                    Console.WriteLine("--ВРЕДОНОСНЫЙ ФАЙЛ--");
                    MaliciousFile file = new MaliciousFile();
                    file.Input();
                    file.Output();
                    Console.WriteLine("\nУсловный индекс опасности: " + file.CalculateRisk());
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

                Console.Write("\nПовторить программу? (да/нет): ");
                answer = Console.ReadLine();
                while (string.IsNullOrWhiteSpace(answer) ||
                       (answer.ToLower() != "да" &&
                        answer.ToLower() != "нет"))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Ошибка! Введите да или нет.");
                    Console.ResetColor();
                    Console.Write("Повторить программу? (да/нет): ");
                    answer = Console.ReadLine();
                }
            }
            Console.ReadKey();
        }
    }
}
