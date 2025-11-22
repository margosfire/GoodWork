// Задание 1 В вашем main классе должны присутствовать 2 int числа(a, b). Необходимо вывести True, если a>b. False, если a < b//
int a = 5;
int b = 6;
bool c = a > b;
bool e = a < b;
Console.WriteLine($"{a} > {b} = {c}");
Console.WriteLine($"{a} < {b} = {e}");

//Задание 2 Программа при запуске должна генерировать целое число, после этого на вход необходимо принять значения двух переменных (a и b)Если a или b меньше сгенерированного числа, вывести False. Если оба значения больше, то вывести true.//
Random random = new Random();
int randomNumber = random.Next(1, 101);
Console.WriteLine($"Сгенерированное число : {randomNumber}");
Console.WriteLine("Введи число");
int random1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введи новое число");
int random2 = Convert.ToInt32(Console.ReadLine());
bool x1 = (random1 > randomNumber) & (random2 > randomNumber);
Console.WriteLine("Итог");
Console.WriteLine(x1);
// Задание 3 Введите числа x и y. Если сумма x и y равна 98, выведите сообщение, что все true. Если сумма x и y не равна 98, выведите сообщение false//
Console.WriteLine("Введи x");
int x = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введи y");
int y = Convert.ToInt32(Console.ReadLine());
bool p = (x + y == 98);
if (x + y == 98)
{
    Console.WriteLine(p);
}
else
{
    Console.WriteLine(p);
}
// Задание 4 Введите числа x и y и z. Если x + y равняется z, выведите об этом сообщение//
Console.WriteLine("Введи x");
x = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введи y");
y = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введи z");
int z = Convert.ToInt32(Console.ReadLine());
if (x + y == z)
{
    Console.WriteLine("Верно, x+y=z");
}
else
{
    Console.WriteLine("x+y не равняется z");
}

// Задание 5 Введите строку. Если длина строки больше 13 символов, выведите об этом сообщение.//
Console.WriteLine("Введите любую строчку");
string line = Console.ReadLine();
if (line.Length > 13)
{
    Console.WriteLine("В вашей строке больше 13 символов");
}
else if (line.Length == 13)
{
    Console.WriteLine("Длина строк равняется 13 символов");
}
else
{
    Console.WriteLine("В вашей строке меньше 13 символов");
}

// Задание 1.1 Напишите консольную программу, пользователь вводит с клавиатуры число. Программа проверяет и выводит на консоль результат ""Число четное"" либо ""Число нечетное"", либо ""Введено некорректное значение"".
Console.WriteLine("Введи числовое значение x");
x = Convert.ToInt32(Console.ReadLine());
if (x % 2 == 0)
{
    Console.WriteLine("Четное число");
}
else if (x % 2 == 1)
{
    Console.WriteLine("Нечетное число");
}
else
{
    Console.WriteLine("Некорректное значение");
}

// Задание 1.2 Пользователь вводит номер месяца (от 1 до 12). Вывести на консоль время года.//
Console.WriteLine("Введите номер месяца от 1 до 12");
int numberMonth = Convert.ToInt32(Console.ReadLine());
if (numberMonth == 1)
{
    Console.WriteLine("Зима - Январь");
}
else if (numberMonth == 2)
{
    Console.WriteLine("Зима - Февраль");
}
else if (numberMonth == 3)
{
    Console.WriteLine("Весна - Март");
}
else if (numberMonth == 4)
{
    Console.WriteLine("Весна - Апрель");
}
else if (numberMonth == 5)
{
    Console.WriteLine("Весна - Май");
}
else if (numberMonth == 6)
{
    Console.WriteLine("Лето - Июнь");
}
else if (numberMonth == 7)
{
    Console.WriteLine("Лето - Июль");
}
else if (numberMonth == 8)
{
    Console.WriteLine("Лето - Август");
}
else if (numberMonth == 9)
{
    Console.WriteLine("Осень - Сентябрь");
}
else if (numberMonth == 10)
{
    Console.WriteLine("Осень - Октябрь");
}
else if (numberMonth == 11)
{
    Console.WriteLine("Осень - Ноябрь");
}
else if (numberMonth == 12)
{
    Console.WriteLine("Зима - Декабрь");
}
else
{
    Console.WriteLine("Такого месяца нет");
}
// Задание 1.3Напишите консольную программу, пользователь вводит с клавиатуры поочередно три числа a, b, c. Проверить: выполняется ли неравенство a < b < c; выполняется ли неравенство b > a > c.//
Console.WriteLine("Введите число а");
int a1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите число b");
int b1 = Convert.ToInt32(Console.ReadLine());
Console.WriteLine("Введите число c");
int c1 = Convert.ToInt32(Console.ReadLine());
bool result = (a1 < b1) && (b1 < c1);
Console.WriteLine($"Неравенство a < b < c: {result}");
bool result1 = (b1 > a1) && (a1 > c1);
Console.WriteLine($"Неравенство b > a > c: {result1}");

//Задание 1.4  Пользователь вводит с клавиатуры любую строку (предложение). Проверить и вывести на консоль результат, содержит ли строка подстроку ""тест"".//
Console.WriteLine("Введите любую строку, состоящую из предложения");
string name = Console.ReadLine();
bool test = name.IndexOf("тест") != -1;
Console.WriteLine($"Строка содержит подстроку 'тест': {test}");

//Задание 1.5 Пользователь вводит с консоли строку, которая может принимать 2 значения: 'ru' либо 'en'. Если она имеет значение 'ru', то вывести на консоль слово ""Брест"", а если имеет значение 'en' – то ""Brest"".  Решите задачу через if, через switch-case (должно быть 2 решения). Обработайте ситуацию, когда введенное значение не равно 'ru' либо 'en'. //
Console.WriteLine("Введи язык, на котором хочешь увидеть название города en или ru");
string language = Console.ReadLine();
string language1 = ("en");
string language2 = ("ru");
if (language == language1)
{
    Console.WriteLine("Brest");
}
else if (language == language2)
{
    Console.WriteLine("Брест");
}
else
{
    Console.WriteLine("Упс, я пока не выучила");
}
// Задание 1.6 Используя тернарную операцию проверить, делится ли введенное с клавиатуры число на 8 без остатка.//
Console.WriteLine("Введи любое число, а я проверю, кратно ли оно 8");
int number = Convert.ToInt32(Console.ReadLine());   
if (number % 2 == 0)
{
    Console.WriteLine("Да ты везучик! угадал!");
}
else
{
    Console.WriteLine("Сегодня интуиция тебя подвела((");
}
//Что-то по строкам. Заменить в строке все вхождения 'child' на 'children'. Удалить из текста все символы, являющиеся цифрами.//


