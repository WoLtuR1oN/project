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
             * int                    // from -2,1 billion       to 2,1 billion;              // 32-bit     // 4 bytes
             * long                   // from -9,2 quintillion   to 9,2 quintillion;          // 64-bit     // 8 bytes
            */

            // Unsigned integer types:
            /* byte                   // from 0                   to 255;                     // 8-bit      // 1 byte
             * ushort                 // from 0                   to 65,535;                  // 16-bit     // 2 bytes
             * uint                   // from 0                   to 4,2 billion;             // 32-bit     // 4 bytes
             * ulong                  // from 0                   to 18,4 quintillion;        // 64-bit     // 8 bytes
            */

            // Floating-point types:
            /* float                  // approximately 6-9 significant decimal digits         // 32-bit     // 4 bytes
             * double                 // approximately 15-17 significant decimal digits       // 64-bit     // 8 bytes
             * decimal                // approximately 28-29 significant decimal digits       // 128-bit    // 16 bytes
            */

            // Character type:
            /* char                   // a single UTF-16 code unit                            // 16-bit     // 2 bytes
             *                        // some Unicode characters require two code units.
             * sign, letter, digit, symbol
            */

            // Boolean type:
            /* bool                   // true or false;                                       // 8-bit      // 1 byte
            */

            // String type:
            /* string                 // a sequence of UTF-16 code units
             *                        // each code unit is 16 bits (2 bytes)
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
             * Concatenation of strings is the process of combining two or more strings into one string.
             * Interpolation of strings is the process of inserting expressions and their values into a string.
            */

            // TOTAL:
            /* Concatenation of strings, Interpolation of strings
            */


            // Types of loops:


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

            // TIPS:

            /* How loops works:
             * while, do while, for - based on a condition, foreach - based on a collection (array and list)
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


            /* 1 bit   =  1/8 byte
             * 2 bits  =  2/8 byte
             * 3 bits  =  3/8 byte
             * 4 bits  =  4/8 byte
             * 5 bits  =  5/8 byte
             * 6 bits  =  6/8 byte
             * 7 bits  =  7/8 byte
             * 8 bits  =  8/8 byte = 1 byte
            */

            // TOTAL:
            /* 1 bit, 2 bits, 3 bits, 4 bits, 5 bits, 6 bits, 7 bits, 8 bits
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
             * TIP: The rightmost digit represents 1. Each position to the left represents twice the value of the previous position.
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
             * Colors total: 16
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


            /* if       (condition) {code}
             * else if  (condition) {code}
             * else           {code}
             * Rules:
             * if       - mandatory check
             * else if  - optional additional check; can be used multiple times
             * else     - optional final block; executes if no previous condition is true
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
             * Interesting fact: switch is an alternative to a chain of if-else statements.
            */


            // TOTAL:
            /* switch, case, default
            */


            // Null-related operators:

            /* ?.  - Null-conditional member access
             * ?[] - Null-conditional element access
             * ??  - Null-coalescing operator
             * !   - Null-forgiving operator
             */

            // Examples:

            /* string? name = null;
             * Console.WriteLine(name?.Length);  // Prints an empty line if name is null.
             *
             * int[]? numbers = null;
             * Console.WriteLine(numbers?[0]);   // Prints an empty line if numbers is null.
             *
             * string? input = null;
             * string output = input ?? "Default value"; // Uses the default value if input is null.
             *
             * string? nullableString = null!;
             * Console.WriteLine(nullableString.Length); // Can throw NullReferenceException.
             *
             * string userName = Console.ReadLine()!; // Suppresses the warning, but does not guarantee a non-null result.
             */

            // TOTAL:
            /* ?. , ?[] , ?? , !
            */


            // Useful tips:


            /* Commenting out code:
             * 
             * // ...       - Single-line comment
             * /* ...       - Multi-line comment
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
             * int                    // от -2,1 миллиарда       до 2,1 миллиарда;            // 32-бит    // 4 байта
             * long                   // от -9,2 квинтильона     до 9,2 квинтильона;         // 64-бит    // 8 байт
            */

            // Беззнаковые целочисленные типы:
            /* byte                   // от 0                    до 255;                      // 8-бит     // 1 байт
             * ushort                 // от 0                    до 65,535;                   // 16-бит    // 2 байта
             * uint                   // от 0                    до 4,2 миллиарда;            // 32-бит    // 4 байта
             * ulong                  // от 0                    до 18,4 квинтильона;         // 64-бит    // 8 байт
            */

            // Типы с плавающей запятой:
            /* float                  // примерно 6-9 значащих десятичных цифр                // 32-бит    // 4 байта
             * double                 // примерно 15-17 значащих десятичных цифр              // 64-бит    // 8 байт
             * decimal                // примерно 28-29 значащих десятичных цифр              // 128-бит   // 16 байт
            */

            // Символьный тип:
            /* char                   // один кодовый элемент UTF-16                          // 16-бит    // 2 байта
             *                        // некоторые символы Unicode занимают два кодовых элемента.
             * знак, буква, цифра, символ
            */

            // Логический тип:
            /* bool                   // true или false;                                     // 8-бит     // 1 байт
            */

            // Строковый тип:
            /* string                 // последовательность кодовых элементов UTF-16
             *                        // каждый кодовый элемент занимает 16 бит (2 байта)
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
             * Конкатенация строк — это процесс объединения двух или более строк в одну строку.
             * Интерполяция строк — это процесс вставки выражений и их значений в строку.
             */

            // ИТОГО:
            /* Конкатенация строк, Интерполяция строк
            */


            // Типы циклов:


            /* for =
             * for (int i = 0; i < 5; i++) {Console.WriteLine(i);}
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

            // СОВЕТЫ:

            /* Как работают циклы:
             * while, do while, for - завязаны на условии, foreach - на коллекции (массив и список)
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


            /* 1 бит   =  1/8 байта
             * 2 бита  =  2/8 байта
             * 3 бита  =  3/8 байта
             * 4 бита  =  4/8 байта
             * 5 бит   =  5/8 байта
             * 6 бит   =  6/8 байта
             * 7 бит   =  7/8 байта
             * 8 бит   =  8/8 байта = 1 байт
            */

            // ИТОГО:
            /* 1 бит, 2 бита, 3 бита, 4 бита, 5 бит, 6 бит, 7 бит, 8 бит
            */


            // Двоичная система:


            /* 1   = 1
             * 2   = 10
             * 3   = 11
             * 4   = 100
             * 5   = 101
             * 6   = 110
             * 7   = 111
             * 8   = 1000
             * 9   = 1001
             * 10  = 1010
             * 255 = 11111111 (8 единиц)
             * СОВЕТ: Крайняя правая цифра соответствует 1. Каждый следующий разряд слева имеет вдвое большее значение, чем предыдущий.
             * 10000001 = 1 + 128 = 129 (крайняя правая цифра — 1, крайняя левая — 128)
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
             * 
             */

            // Пример:
            /* Console.BackgroundColor = ConsoleColor.Yellow;
             * Console.WriteLine("Hello, World!");
             * Console.ResetColor();
            */

            // ИТОГО:
            /* Black, Blue, DarkBlue, Cyan, DarkCyan, Gray, DarkGray, Green, DarkGreen, Magenta, DarkMagenta, Red, DarkRed, White, Yellow, DarkYellow
             * Суммарно цветов: 16
            */


            // Логические операторы:


            /* && - Логическое И   (Двойной амперсанд)
             * || - Логическое ИЛИ (Две вертикальные черты, также «дабл пайп»)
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


            /* if       (условие) {код}
             * else if  (условие) {код}
             * else           {код}
             * Правила:
             * if       - обязательная проверка.
             * else if  - необязательная дополнительная проверка; можно использовать несколько раз.
             * else     - необязательный последний блок; выполняется, если предыдущие условия ложны.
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
             * Интересный факт: switch является альтернативой цепочке условий if-else.
            */

            // ИТОГО:
            /* switch, case, default
            */


            // Операторы, связанные с null:

            /* ?.  - Null-условный доступ к члену объекта.
             * ?[] - Null-условный доступ к элементу.
             * ??  - Оператор объединения с null.
             * !   - Оператор подавления предупреждений о null.
             */

            // Примеры:

            /* string? name = null;
             * Console.WriteLine(name?.Length);  // Выведет пустую строку, если name равен null.
             *
             * int[]? numbers = null;
             * Console.WriteLine(numbers?[0]);   // Выведет пустую строку, если numbers равен null.
             *
             * string? input = null;
             * string output = input ?? "Default value"; // Использует значение по умолчанию, если input равен null.
             *
             * string? nullableString = null!;
             * Console.WriteLine(nullableString.Length); // Может вызвать NullReferenceException.
             *
             * string userName = Console.ReadLine()!; // Подавляет предупреждение, но не гарантирует получение строки.
             */

            // ИТОГО:
            /* ?. , ?[] , ?? , !
            */


            // Полезные советы:


            /* Комментирование кода:
             * 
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
             * TryParse() - более гибкий, чем Parse(), так как не выбрасывает исключение при ошибке парсинга.
             * 
            */
        }
    }
}