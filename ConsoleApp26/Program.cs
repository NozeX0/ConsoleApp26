using System;
using System.IO;

class FileManager
{
    static void Main()
    {
        string currentDir = "";
        while (true)
        {
            Console.WriteLine("Введіть початкову директорію:");
            Console.Write("> ");
            currentDir = Console.ReadLine();
            if (Directory.Exists(currentDir)) break;
            Console.WriteLine("Директорія не існує. Спробуйте ще раз.");
        }

        while (true)
        {
            Console.Clear();
            ShowDirectoryContent(currentDir);
            Console.WriteLine("\nМеню:");
            Console.WriteLine("1 - Створити файл");
            Console.WriteLine("2 - Видалити файл");
            Console.WriteLine("3 - Створити папку");
            Console.WriteLine("4 - Видалити папку");
            Console.WriteLine("5 - Перейти в попередню директорію");
            Console.WriteLine("6 - Перейти в директорію за номером");
            Console.WriteLine("7 - Перейти в директорію за шляхом");
            Console.WriteLine("8 - Вийти");
            Console.Write("> ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CreateFile(currentDir);
                    break;
                case "2":
                    DeleteFile(currentDir);
                    break;
                case "3":
                    CreateDirectory(currentDir);
                    break;
                case "4":
                    DeleteDirectory(currentDir);
                    break;
                case "5":
                    if (Directory.GetParent(currentDir) != null)
                        currentDir = Directory.GetParent(currentDir).FullName;
                    break;
                case "6":
                    currentDir = GoToDirectoryByNumber(currentDir);
                    break;
                case "7":
                    Console.WriteLine("Введіть шлях директорії:");
                    string path = Console.ReadLine();
                    if (Directory.Exists(path))
                        currentDir = path;
                    else
                        Console.WriteLine("Директорія не існує. Натисніть Enter.");
                    Console.ReadLine();
                    break;
                case "8":
                    return;
                default:
                    Console.WriteLine("Невірний вибір. Натисніть Enter.");
                    Console.ReadLine();
                    break;
            }
        }
    }

    static void ShowDirectoryContent(string path)
    {
        Console.WriteLine($"Вміст директорії {path}:");

        string[] dirs = Directory.GetDirectories(path);
        string[] files = Directory.GetFiles(path);

        Console.WriteLine($"Кількість директорій: {dirs.Length}");
        Console.WriteLine($"Кількість файлів: {files.Length}");

        Console.WriteLine("\nDirectories:");
        if (dirs.Length == 0)
            Console.WriteLine("No dirs");
        else
        {
            for (int i = 0; i < dirs.Length; i++)
            {
                var info = new DirectoryInfo(dirs[i]);
                Console.WriteLine($"{i + 1}. {info.Name} - {info.CreationTime}");
            }
        }

        Console.WriteLine("\nFiles:");
        if (files.Length == 0)
            Console.WriteLine("No files");
        else
        {
            foreach (var file in files)
            {
                var info = new FileInfo(file);
                Console.WriteLine($"{info.Name} - {info.Extension} - {info.CreationTime}");
            }
        }
    }

    static void CreateFile(string path)
    {
        Console.WriteLine("Введіть назву файлу (з розширенням):");
        string fileName = Console.ReadLine();
        string fullPath = Path.Combine(path, fileName);
        if (File.Exists(fullPath))
        {
            Console.WriteLine("Файл вже існує. Натисніть Enter.");
            Console.ReadLine();
            return;
        }
        Console.WriteLine("Введіть текст для файлу:");
        string content = Console.ReadLine();
        File.WriteAllText(fullPath, content);
    }

    static void DeleteFile(string path)
    {
        Console.WriteLine("Введіть назву файлу для видалення:");
        string fileName = Console.ReadLine();
        string fullPath = Path.Combine(path, fileName);
        if (File.Exists(fullPath))
            File.Delete(fullPath);
        else
        {
            Console.WriteLine("Файл не знайдено. Натисніть Enter.");
            Console.ReadLine();
        }
    }

    static void CreateDirectory(string path)
    {
        Console.WriteLine("Введіть назву нової папки:");
        string dirName = Console.ReadLine();
        string fullPath = Path.Combine(path, dirName);
        if (!Directory.Exists(fullPath))
            Directory.CreateDirectory(fullPath);
        else
        {
            Console.WriteLine("Папка вже існує. Натисніть Enter.");
            Console.ReadLine();
        }
    }

    static void DeleteDirectory(string path)
    {
        Console.WriteLine("Введіть назву папки для видалення:");
        string dirName = Console.ReadLine();
        string fullPath = Path.Combine(path, dirName);
        if (Directory.Exists(fullPath))
            Directory.Delete(fullPath, true);
        else
        {
            Console.WriteLine("Папку не знайдено. Натисніть Enter.");
            Console.ReadLine();
        }
    }

    static string GoToDirectoryByNumber(string currentPath)
    {
        string[] dirs = Directory.GetDirectories(currentPath);
        if (dirs.Length == 0)
        {
            Console.WriteLine("Немає директорій для переходу. Натисніть Enter.");
            Console.ReadLine();
            return currentPath;
        }

        Console.WriteLine("Введіть номер директорії:");
        if (int.TryParse(Console.ReadLine(), out int num) && num >= 1 && num <= dirs.Length)
            return dirs[num - 1];

        Console.WriteLine("Невірний номер. Натисніть Enter.");
        Console.ReadLine();
        return currentPath;
    }
}
