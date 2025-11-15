using System;
using System.IO;
using System.Text;
using System.Collections.Generic;

namespace TextEditorConsole
{
    class Program
    {
        private static string currentFile = "";
        private static StringBuilder text = new StringBuilder();
        private static bool isModified = false;
        private static ConsoleColor currentColor = ConsoleColor.White;
        private static int fontSize = 12;
        private static string fontFamily = "Arial";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            Console.WriteLine(" ТЕКСТОВЫЙ РЕДАКТОР С ФОРМАТИРОВАНИЕМ ");
            ShowMenu();

            while (true)
            {
                Console.Write("\nВыберите действие: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": NewFile(); break;
                    case "2": OpenFile(); break;
                    case "3": SaveFile(); break;
                    case "4": SaveAsHtml(); break;
                    case "5": ShowText(); break;
                    case "6": EditText(); break;
                    case "7": FindText(); break;
                    case "8": FileInfo(); break;
                    case "9": FormattingMenu(); break;
                    case "10": ShowMenu(); break;
                    case "0": Exit(); return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine(" ТЕКСТОВЫЙ РЕДАКТОР С ФОРМАТИРОВАНИЕМ ");
            Console.WriteLine("1 - Создать новый файл");
            Console.WriteLine("2 - Открыть файл");
            Console.WriteLine("3 - Сохранить файл (текстовый)");
            Console.WriteLine("4 - Сохранить как HTML (с форматированием)");
            Console.WriteLine("5 - Просмотреть текст");
            Console.WriteLine("6 - Редактировать текст");
            Console.WriteLine("7 - Найти текст");
            Console.WriteLine("8 - Информация о файле");
            Console.WriteLine("9 - Меню форматирования");
            Console.WriteLine("10 - Показать меню");
            Console.WriteLine("0 - Выход");
            Console.WriteLine("");
        }

        static void FormattingMenu()
        {
            Console.Clear();
            Console.WriteLine(" МЕНЮ ФОРМАТИРОВАНИЯ ");
            Console.WriteLine("1 - Изменить цвет текста");
            Console.WriteLine("2 - Изменить размер шрифта");
            Console.WriteLine("3 - Изменить семейство шрифтов");
            Console.WriteLine("4 - Показать текущие настройки");
            Console.WriteLine("5 - Вернуться в главное меню");
            Console.WriteLine("");

            while (true)
            {
                Console.Write("\nВыберите действие форматирования: ");
                var choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ChangeColor(); break;
                    case "2": ChangeFontSize(); break;
                    case "3": ChangeFontFamily(); break;
                    case "4": ShowFormattingSettings(); break;
                    case "5": ShowMenu(); return;
                    default: Console.WriteLine("Неверный выбор!"); break;
                }
            }
        }

        static void ChangeColor()
        {
            Console.WriteLine("\nДоступные цвета:");
            Console.WriteLine("1 - Черный");
            Console.WriteLine("2 - Красный");
            Console.WriteLine("3 - Зеленый");
            Console.WriteLine("4 - Желтый");
            Console.WriteLine("5 - Синий");
            Console.WriteLine("6 - Фиолетовый");
            Console.WriteLine("7 - Голубой");
            Console.WriteLine("8 - Белый");

            Console.Write("Выберите цвет: ");
            var colorChoice = Console.ReadLine();

            currentColor = colorChoice switch
            {
                "1" => ConsoleColor.Black,
                "2" => ConsoleColor.Red,
                "3" => ConsoleColor.Green,
                "4" => ConsoleColor.Yellow,
                "5" => ConsoleColor.Blue,
                "6" => ConsoleColor.Magenta,
                "7" => ConsoleColor.Cyan,
                "8" => ConsoleColor.White,
                _ => currentColor
            };

            Console.ForegroundColor = currentColor;
            Console.WriteLine($"Цвет текста изменен на: {currentColor}");
            Console.ResetColor();
        }

        static void ChangeFontSize()
        {
            Console.Write("Введите размер шрифта (8-72): ");
            if (int.TryParse(Console.ReadLine(), out int size) && size >= 8 && size <= 72)
            {
                fontSize = size;
                Console.WriteLine($"Размер шрифта изменен на: {fontSize}");
            }
            else
            {
                Console.WriteLine("Неверный размер шрифта!");
            }
        }

        static void ChangeFontFamily()
        {
            Console.WriteLine("\nДоступные шрифты:");
            Console.WriteLine("1 - Arial");
            Console.WriteLine("2 - Times New Roman");
            Console.WriteLine("3 - Courier New");
            Console.WriteLine("4 - Verdana");
            Console.WriteLine("5 - Georgia");

            Console.Write("Выберите шрифт: ");
            var fontChoice = Console.ReadLine();

            fontFamily = fontChoice switch
            {
                "1" => "Arial",
                "2" => "Times New Roman",
                "3" => "Courier New",
                "4" => "Verdana",
                "5" => "Georgia",
                _ => fontFamily
            };

            Console.WriteLine($"Семейство шрифтов изменено на: {fontFamily}");
        }

        static void ShowFormattingSettings()
        {
            Console.WriteLine("\n ТЕКУЩИЕ НАСТРОЙКИ ФОРМАТИРОВАНИЯ ");
            Console.WriteLine($"Цвет текста: {currentColor}");
            Console.WriteLine($"Размер шрифта: {fontSize}");
            Console.WriteLine($"Семейство шрифтов: {fontFamily}");
            Console.WriteLine("");
        }

        static void NewFile()
        {
            if (isModified && text.Length > 0)
            {
                Console.Write("Сохранить текущий файл? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    SaveFile();
                }
            }

            text.Clear();
            currentFile = "";
            isModified = false;
            currentColor = ConsoleColor.White;
            fontSize = 12;
            fontFamily = "Arial";
            Console.ResetColor();
            Console.WriteLine("Создан новый файл");
        }

        static void OpenFile()
        {
            Console.Write("Введите путь к файлу: ");
            string path = Console.ReadLine();

            try
            {
                if (File.Exists(path))
                {
                    text.Clear();
                    text.Append(File.ReadAllText(path, Encoding.UTF8));
                    currentFile = path;
                    isModified = false;
                    Console.WriteLine($"Файл открыт: {path}");
                    Console.WriteLine($"Размер: {text.Length} символов");
                }
                else
                {
                    Console.WriteLine("Файл не найден!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void SaveFile()
        {
            try
            {
                if (string.IsNullOrEmpty(currentFile))
                {
                    Console.Write("Введите путь для сохранения: ");
                    currentFile = Console.ReadLine();
                }

                File.WriteAllText(currentFile, text.ToString(), Encoding.UTF8);
                isModified = false;
                Console.WriteLine($"Файл сохранен: {currentFile}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения: {ex.Message}");
            }
        }

        static void SaveAsHtml()
        {
            try
            {
                Console.Write("Введите путь для сохранения HTML файла: ");
                string htmlPath = Console.ReadLine();

                if (!htmlPath.EndsWith(".html") && !htmlPath.EndsWith(".htm"))
                {
                    htmlPath += ".html";
                }

                string colorName = currentColor switch
                {
                    ConsoleColor.Black => "black",
                    ConsoleColor.Red => "red",
                    ConsoleColor.Green => "green",
                    ConsoleColor.Yellow => "yellow",
                    ConsoleColor.Blue => "blue",
                    ConsoleColor.Magenta => "magenta",
                    ConsoleColor.Cyan => "cyan",
                    ConsoleColor.White => "black", // белый на белом фоне не виден, поэтому black
                    _ => "black"
                };

                string htmlContent = $@"<!DOCTYPE html>
<html>
<head>
    <meta charset='utf-8'>
    <title>Текстовый документ</title>
    <style>
        body {{
            font-family: {fontFamily};
            font-size: {fontSize}px;
            color: {colorName};
            line-height: 1.6;
            margin: 20px;
            background-color: #f5f5f5;
        }}
        .content {{
            background-color: white;
            padding: 20px;
            border-radius: 5px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }}
    </style>
</head>
<body>
    <div class='content'>
        <h1>Текстовый документ</h1>
        <pre>{System.Net.WebUtility.HtmlEncode(text.ToString())}</pre>
        <hr>
        <p><small>Создано в текстовом редактор: {DateTime.Now}</small></p>
        <p><small>Форматирование: шрифт {fontFamily}, размер {fontSize}px, цвет {colorName}</small></p>
    </div>
</body>
</html>";

                File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                Console.WriteLine($"HTML файл сохранен: {htmlPath}");
                Console.WriteLine("Форматирование применено: цвет, размер и семейство шрифтов");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения HTML: {ex.Message}");
            }
        }

        static void ShowText()
        {
            if (text.Length == 0)
            {
                Console.WriteLine("Текст пуст");
                return;
            }

            Console.WriteLine("\n СОДЕРЖИМОЕ ФАЙЛА ");
            Console.ForegroundColor = currentColor;
            Console.WriteLine(text.ToString());
            Console.ResetColor();
            Console.WriteLine("");
            Console.WriteLine($"Всего символов: {text.Length}");
        }

        static void EditText()
        {
            Console.WriteLine("\nРежим редактирования (для выхода введите 'exit')");
            Console.WriteLine($"Текущий цвет: {currentColor}, Шрифт: {fontFamily}, Размер: {fontSize}");

            while (true)
            {
                Console.ForegroundColor = currentColor;
                Console.Write(">> ");
                string input = Console.ReadLine();
                Console.ResetColor();

                if (input.ToLower() == "exit")
                    break;

                text.AppendLine(input);
                isModified = true;
            }

            Console.WriteLine("Редактирование завершено");
        }

        static void FindText()
        {
            if (text.Length == 0)
            {
                Console.WriteLine("Текст пуст");
                return;
            }

            Console.Write("Введите текст для поиска: ");
            string searchText = Console.ReadLine();

            if (string.IsNullOrEmpty(searchText))
            {
                Console.WriteLine("Пустой поисковый запрос");
                return;
            }

            string fullText = text.ToString();
            int count = 0;
            int index = 0;

            Console.WriteLine("\nРезультаты поиска:");
            while ((index = fullText.IndexOf(searchText, index, StringComparison.OrdinalIgnoreCase)) >= 0)
            {
                Console.WriteLine($"Найдено в позиции {index}");
                index += searchText.Length;
                count++;
            }

            Console.WriteLine($"Всего найдено: {count} совпадений");
        }

        static void FileInfo()
        {
            Console.WriteLine("\n ИНФОРМАЦИЯ О ФАЙЛЕ ");
            Console.WriteLine($"Текущий файл: {(string.IsNullOrEmpty(currentFile) ? "Не сохранен" : currentFile)}");
            Console.WriteLine($"Размер текста: {text.Length} символов");
            Console.WriteLine($"Количество строк: {text.ToString().Split('\n').Length}");
            Console.WriteLine($"Изменен: {(isModified ? "Да" : "Нет")}");
            Console.WriteLine($"Текущее форматирование:");
            Console.WriteLine($"  Цвет: {currentColor}");
            Console.WriteLine($"  Размер шрифта: {fontSize}");
            Console.WriteLine($"  Семейство шрифтов: {fontFamily}");

            if (!string.IsNullOrEmpty(currentFile) && File.Exists(currentFile))
            {
                FileInfo info = new FileInfo(currentFile);
                Console.WriteLine($"Размер файла: {info.Length} байт");
                Console.WriteLine($"Создан: {info.CreationTime}");
                Console.WriteLine($"Изменен: {info.LastWriteTime}");
            }
            Console.WriteLine("");
        }

        static void Exit()
        {
            if (isModified)
            {
                Console.Write("Сохранить изменения перед выходом? (y/n): ");
                if (Console.ReadLine().ToLower() == "y")
                {
                    SaveFile();
                }
            }

            Console.WriteLine("До свидания!");
        }
    }
}