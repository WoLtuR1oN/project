namespace project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // C# language basics:


            // English version:


            // Data types:


            // Signed integer types:
            /* sbyte                  // from -128               to 127;                      // 8-bit      // 1 byte
             * short                  // from -32,768            to 32,767;                   // 16-bit     // 2 bytes
             * int                    // from -2,1 million       to 2,1 million;              // 32-bit     // 4 bytes
             * long                   // from -9,2 quintillion   to 9,2 quintillion;          // 64-bit     // 8 bytes
            */

            // Unsigned integer types:
            /* byte                   // from 0                   to 255;                     // 8-bit      // 1 byte
             * ushort                 // from 0                   to 65,535;                  // 16-bit     // 2 bytes
             * uint                   // from 0                   to 4,2 billion;             // 32-bit     // 4 bytes
             * ulong                  // from 0                   to 18,4 quintillion;        // 64-bit     // 8 bytes
            */

            // Floating-point types:
            /* float                  // from 6                    to 9;                      // 32-bit     // 4 bytes
             * double                 // from 15                   to 16;                     // 64-bit     // 8 bytes
             * decimal                // from 28                   to 29;                     // 128-bit    // 16 bytes
            */

            // Character type:
            /* char                   // from sign                 to number                  // 16-bit     // 2 bytes
             * sign, letter, digit, symbol
            */

            // Boolean type:
            /* bool                   // true or false;                                       // 8-bit      // 1 byte
            */

            // String type:
            /* string                 // a sequence of characters;                            // 16-bit per character  // 2 bytes per character
            */

            // TOTAL:
            /* sbyte, byte, short, ushort, int, uint, long, ulong, float, double, decimal, char, bool, string
            */


            // Concatenation and interpolation of strings:


            /* string name = "John";
             * Console.Write("Hello, " + name + "!"); - Concatenation of strings
             * Console.WriteLine($"Hello, {name}!");  - Interpolation of strings
             * 
             * The difference between them:
             * Concatenation of strings is the process of combining two or more strings into one string.  (High byte consumption)
             * Interpolation of strings is the process of inserting variable values into a string.        (Low byte consumption)
            */

            // TOTAL:
            /* Concatenation of strings, Interpolation of strings
            */

            // Cycle of types:


            /* for =
             * for (int i = 0; i < 5; i++) {Console.WriteLine(i);}
             * 
             * foreach =
             * string[] fruits = { "Apple", "Banana", "Orange" }; foreach (string fruit in fruits) {Console.WriteLine(fruit);}
             * 
             * while =
             * int i = 0; while (i < 5) {Console.WriteLine(i); i++;}
             * 
             * do while =
             * int i = 0; do {Console.WriteLine(i); i++;} while (i < 5);
            */

            // TOTAL:
            /* for, foreach, while, do while
            */


            // Bytes:

            /* 1 byte = 8 bits
             * 2 bytes = 16 bits
             * 3 bytes = 24 bits
             * 4 bytes = 32 bits
             * 5 bytes = 40 bits
             * 6 bytes = 48 bits
             * 7 bytes = 56 bits
             * 8 bytes = 64 bits
             * 9 bytes = 72 bits
             * 10 bytes = 80 bits
            */

            // TOTAL:
            /* 1 byte, 2 bytes, 3 bytes, 4 bytes, 5 bytes, 6 bytes, 7 bytes, 8 bytes, 9 bytes, 10 bytes
            */


            // Bits:


            /* 1 bit  =  1/8 byte
             * 2 bits =  2/8 byte
             * 3 bits =  3/8 byte
             * 4 bits =  4/8 byte
             * 5 bits =  5/8 byte
             * 6 bits =  6/8 byte
             * 7 bits =  7/8 byte
             * 8 bits =  8/8 byte = 1 byte
            /*

            // TOTAL:
             * 1 bit, 2 bits, 3 bits, 4 bits, 5 bits, 6 bits, 7 bits, 8 bits
            */


            // Binary system:


            /* 1 = 1
             * 2 = 10
             * 3 = 11
             * 4 = 100
             * 5 = 101
             * 6 = 110
             * 7 = 111
             * 8 = 1000
             * 9 = 1001
             * 10 = 1010
             * 255 = 11111111 (8 1s)
             * TIP: numbers are read from right to left, the last digit on the right is one, the digits that go to the left become twice as large.
             * 10000001 = 1 + 128 = 129 (the digit on the right is one, the digit on the left is 128)
            */

            // TOTAL:
            /* 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 255
            */


            // Work with console:


            /* Console.Write("Hello, World!");      - Write without a new line
             * Console.WriteLine("Hello, World!");  - Write with a new line
             * 
             * Console.ReadLine();                  - Read a line of input from the console
            */

            // TOTAL:
            /* Console.Write, Console.WriteLine, Console.ReadLine
            */


            // Work with colors in the console:


            /* Console.BackgroundColor = ConsoleColor.Color;
             * 
             * Possible colors:
             * 
             * Black
             * 
             * Blue
             * DarkBlue
             *
             * Cyan
             * DarkCyan
             *
             * Gray
             * DarkGray
             *
             * Green
             * DarkGreen
             *
             * Magenta
             * DarkMagenta
             *
             * Red
             * DarkRed
             *
             * White
             *
             * Yellow
             * DarkYellow
             */

            // Example:
            /* Console.BackgroundColor = ConsoleColor.Yellow;
             * Console.WriteLine("Hello, World!");
             * Console.ResetColor();
             */

            // TOTAL:
            /* Black, Blue, DarkBlue, Cyan, DarkCyan, Gray, DarkGray, Green, DarkGreen, Magenta, DarkMagenta, Red, DarkRed, White, Yellow, DarkYellow
            */


            // Logical operators:


            /* && - Logical AND  (Double ampersand)
             * || - Logical OR   (Double pipe)
             * ! - Logical  NOT  (Exclamation mark)
            */

            // TOTAL:
            /* &&, ||, !
            */


            // Comparison operators:


            /* == - Equal
             * != - Not equal
             * >  - Greater than
             * <  - Less than
             * >= - Greater than or equal to
             * <= - Less than or equal to
            */

            // TOTAL:
            /* ==, !=, >, <, >=, <=
            */


            // Escape sequences:
            /* \n - New line
             * \t - Tab
             * \\ - Backslash
            */

            // TOTAL:
            /* \n, \t, \\
            */


            // if, else if, else:


            /* if       (condition) {code_if_condition_is_true;}
             * else if  (condition) {code_if_condition_is_true;}
             * else     (end)       {code_if_condition_is_false;}
             * Rule: if - mandatory check, else if - always after if, else - always after else if
            */

            // TOTAL:
            /* if, else if, else
            */


            // switch, case, default:

            /* switch (expression) {
             * case value_1:
             *     code_if_expression_equals_value_1;
             *     break;
             * case value_2:
             *     code_if_expression_equals_value_2;
             *     break;
             * default:
             *     code_if_expression_does_not_equal_any_value;
             *     break;
             * }
             * Interesting fact: switch is under the hood if, else if, else.
            */


            // Useful tips:


            /* Commenting out selected code:
             * 
             * Ctrl + Shift + / - Commenting out selected code with a multi-line comment.
             * // - Single-line comment
             * /* - Multi-line comment
             * 
             * Code construction:
             * 
             * Format: data_type variable_name = variable_value;
             * string name = "John";
             * 
             * Flexibility of code:
             * TryParse() - more flexible than Parse(), as it does not throw an exception when parsing fails.
             * 
            */


            // Russian version:


            // Типы данных:


            // Знаковые целочисленные типы:
            /* sbyte                  // от -128                 до 127;                     // 8-бит     // 1 байт
             * short                  // от -32,768              до 32,767;                  // 16-бит    // 2 байта
             * int                    // от -2,1 миллиона        до 2,1 миллиона;            // 32-бит    // 4 байта
             * long                   // от -9,2 квинтильона     до 9,2 квинтильона;         // 64-бит    // 8 байт
            */

            // Беззнаковые целочисленные типы:
            /* byte                   // от 0                    до 255;                      // 8-бит     // 1 байт
             * ushort                 // от 0                    до 65,535;                   // 16-бит    // 2 байта
             * uint                   // от 0                    до 4,2 миллиарда;            // 32-бит    // 4 байта
             * ulong                  // от 0                    до 18,4 квинтильона;         // 64-бит    // 8 байт
            */

            // Типы с плавающей запятой:
            /* float                  // от 6                    до 9;                        // 32-бит    // 4 байта
             * double                 // от 15                   до 16;                       // 64-бит    // 8 байт
             * decimal                // от 28                   до 29;                       // 128-бит   // 16 байт
            */

            // Символьный тип:
            /* char                   // от знаков               до цифр;                     // 16-бит    // 2 байта
             * знак, буква, цифра, символ
            */

            // Логический тип:
            /* bool                   // true или false;                                     // 8-бит     // 1 байт
            */

            // Строковый тип:
            /* string                 // последовательность символов;                        // 16-бит на символ  // 2 байта на символ
            */

            // ИТОГО:
            /* sbyte, byte, short, ushort, int, uint, long, ulong, float, double, decimal, char, bool, string
            */


            // Конкатенация и интерполяция строк:
            /* string name = "John";
             * Console.Write("Hello, " + name + "!"); - Конкатенация строк
             * Console.WriteLine($"Hello, {name}!");  - Интерполяция строк
             * 
             * Разница между ними:
             * Конктаенация строк - это процесс объединения двух или более строк в одну строку.  (Высокое потребление байтов)
             * Интерполяция строк - это процесс вставки значений переменных в строку.            (Низкое потребление байтов)
            */

            // ИТОГО:
            /* Конкатенация строк, Интерполяция строк
            */


            // Цикл типов:


            /* for =
             * for (int i = 0; i < 5; i++) {Console
             * 
             * foreach =
             * string[] fruits = { "Яблоко", "Банан", "Апельсин" }; foreach (string fruit in fruits) {Console.WriteLine(fruit);}
             * 
             * while =
             * int i = 0; while (i < 5) {Console.WriteLine(i); i++;}
             * 
             * do while =
             * int i = 0; do {Console.WriteLine(i); i++;} while (i < 5);
            */

            // ИТОГО:
            /* for, foreach, while, do while
            */


            // Байты:


            /* 1 байт = 8 бит
             * 2 байта = 16 бит
             * 3 байта = 24 бита
             * 4 байта = 32 бита
             * 5 байт = 40 бит
             * 6 байт = 48 бит
             * 7 байт = 56 бит
             * 8 байт = 64 бита
             * 9 байт = 72 бита
             * 10 байт = 80 бит
            */

            // ИТОГО:
            /* 1 байт, 2 байта, 3 байта, 4 байта, 5 байт, 6 байт, 7 байт, 8 байт, 9 байт, 10 байт
            */


            // Биты:


            /* 1 бит  =  1/8 байта
             * 2 бита =  2/8 байта
             * 3 бита =  3/8 байта
             * 4 бита =  4/8 байта
             * 5 бит   = 5/8 байта
             * 6 бит   = 6/8 байта
             * 7 бит   = 7/8 байта
             * 8 бит   = 8/8 байта = 1 байт
            */

            // ИТОГО:
            /* 1 бит, 2 бита, 3 бита, 4 бита, 5 бит, 6 бит, 7 бит, 8 бит
            */


            // Двоичная система:


            /* 1 = 1
             * 2 = 10
             * 3 = 11
             * 4 = 100
             * 5 = 101
             * 6 = 110
             * 7 = 111
             * 8 = 1000
             * 9 = 1001
             * 10 = 1010
             * 255 = 11111111 (8 единиц)
             * СОВЕТ: цифры читаются справо налево, последняя цифра справа - это единица, цифры, которые идут левее становятся вдвое больше.
             * 10000001 = 1 + 128 = 129 (цифра справа это единица, цифра слева - 128)
            */

            // ИТОГО:
            /* 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 255
            */


            // Работа с консолью:


            /* Console.Write("Hello, World!");      - Вывод без новой строки
             * Console.WriteLine("Hello, World!");  - Вывод с новой строкой
             * 
             * Console.ReadLine();                  - Чтение строки ввода из консоли
            */

            // ИТОГО:
            /* Console.Write, Console.WriteLine, Console.ReadLine
            */


            // Работа с цветами в консоли:


            /* Console.BackgroundColor = ConsoleColor.Color;
             * 
             * Возможные цвета:
             * 
             * Black
             * 
             * Blue
             * DarkBlue
             *
             * Cyan
             * DarkCyan
             *
             * Gray
             * DarkGray
             *
             * Green
             * DarkGreen
             *
             * Magenta
             * DarkMagenta
             *
             * Red
             * DarkRed
             *
             * White
             *
             * Yellow
             * DarkYellow
             */

            // Пример:
            /* Console.BackgroundColor = ConsoleColor.Yellow;
             * Console.WriteLine("Hello, World!");
             * Console.ResetColor();
            */

            // ИТОГО:
            /* Black, Blue, DarkBlue, Cyan, DarkCyan, Gray, DarkGray, Green, DarkGreen, Magenta, DarkMagenta, Red, DarkRed, White, Yellow, DarkYellow
            */


            // Логические операторы:

            /* && - Логическое И   (Дабл амперсанд)
             * || - Логическое ИЛИ (Дабл пайп)
             * ! - Логическое  НЕ  (Восклицательный знак)
            */

            // ИТОГО:
            /* &&, ||, !
            */


            // Операторы сравнения:


            /* == - Равно
             * != - Не равно
             * >  - Больше
             * <  - Меньше
             * >= - Больше или равно
             * <= - Меньше или равно
            */

            // ИТОГО:
            /* ==, !=, >, <, >=, <=
            */


            // Escape-последовательности:
            /* \n - Новая строка
             * \t - Табуляция
             * \\ - Обратный слеш
            */

            // ИТОГО:
            /* \n, \t, \\
            */


            // if, else if, else:


            /* if       (условие) {код_если_условие_истинно;}
             * else if  (условие) {код_если_условие_истинно;}
             * else     (конец)   {код_если_условие_ложно;}
             * Правило: if - обязательная проверка, else if - всегда после if, else - всегда после else if
            */

            // ИТОГО:
            /* if, else if, else
            */


            // switch, case, default:

            /* switch (выражение) {
             * case значение_1:
             *     код_если_выражение_равно_значению_1;
             *     break;
             * case значение_2:
             *     код_если_выражение_равно_значению_2;
             *     break;
             * default:
             *     код_если_выражение_неравно_ни_одному_значению;
             *     break;
             * }
             * Интересный факт: switch - под капотом if, else if, else.
            */

            // ИТОГО:
            /* switch, case, default
            */


            // Полезные советы:


            /* Комментирование выделенного кода:
             * 
             * Ctrl + Shift + / - Комментирование выделенного кода многострочным комментарием
             * // - Однострочный комментарий
             * /* - Многострочный комментарий
             * 
             * Построение кода:
             * 
             * тип_данных имя_переменной = значение_переменной;
             * string name = "John";
             * 
             * Гибкость кода:
             * 
             * TryParse() - более гибкий чем Parse(), так как не выбрасывает исключение при ошибке парсинга.
             * 
            */

        }
    }
}