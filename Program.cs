/*
// Задание 1 В вашем main классе должны присутствовать 2 int числа(a, b). Необходимо вывести True, если a>b. False, если a < b//
using System.Text;

int a = 5;
int b = 6; 

Console.WriteLine(a < b); // 5 < 6

//Задание 2 Программа при запуске должна генерировать целое число, после этого на вход необходимо принять значения двух переменных (a и b)Если a или b меньше сгенерированного числа, вывести False. Если оба значения больше, то вывести true.//

Random random = new Random();

int randomNumber = random.Next(1, 101);
Console.WriteLine($"generated number : {randomNumber}");

Console.WriteLine("enter the number");
int random1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the new number");
int random2 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("result");

Console.WriteLine((random1 > randomNumber) & (random2 > randomNumber));

// Задание 3 Введите числа x и y. Если сумма x и y равна 98, выведите сообщение, что все true. Если сумма x и y не равна 98, выведите сообщение false//

Console.WriteLine("Enter x");
int x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter y");
int y = Convert.ToInt32(Console.ReadLine());

if (x + y == 98)
{
    Console.WriteLine("true");
}
else
{
    Console.WriteLine("false");
}

//Задание 4 Введите числа x и y и z. Если x + y равняется z, выведите об этом сообщение//

Console.WriteLine("Enter x");
x = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter y");
y = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("Enter z");
int z = Convert.ToInt32(Console.ReadLine());

if (x + y == z)
{
    Console.WriteLine("True, x+y=z");
}
else
{
    Console.WriteLine("False, x+y != z");
}

// Задание 5 Введите строку. Если длина строки больше 13 символов, выведите об этом сообщение.//

Console.WriteLine("Enter any line");
string line = Console.ReadLine();

if (line.Length > 13)
{
    Console.WriteLine("your line has more than 13 characters");
}

else
{
    Console.WriteLine("your line has less than 13 characters");
}

//ДОДЕЛАЛА ЗАМЕНУ! Что-то по строкам.Заменить в строке все вхождения 'child' на 'children'. Удалить из текста все символы, являющиеся цифрами.//

Console.WriteLine("Enter the text");
string text = Console.ReadLine();

text = text.Replace("child", "children");

string text1 = "";

for (int i = 0; i < text.Length; i ++)
{
    char delet = text[i];
    if (delet < '0' || delet > '9')
    {
        text1 += delet;
    }
}
Console.WriteLine(text1);

/*
// Используя метод вывода значения в консоль, выполните конкатенацию слов и выведите на экран следующую фразу:Welcome to the godel team.
//Каждое слово должно бытьзаписано отдельно и взято в кавычки, например "Welcome". Не забывайте о пробелах после каждого слова

string s1 = ("Welcome");
string s2 = ("to");
string s3 = ("the");
string s4 = ("godel");
string s5 = ("time");

string s6 = s1 + " " + s2 + " " + s3 + " " + s4 + " " + s5;

Console.WriteLine(s6);


//Godelteamwithsomeofexcersicesabcwanttomakeitbetter.
//Необходимо найти в данной строке "abc", записав всё что до этих символов в первую переменную, а также всё, что после них во вторую. 
//Результат вывести в консоль. 

string text1 = ("Godelteamwithsomeofexcersicesabcwanttomakeitbetter");

string[] search = text1.Split(new string[] {"abc"}, StringSplitOptions.None);

string firstPart = search[0];

string secondPart = search[1]; 

Console.WriteLine("first part: " + firstPart);
Console.WriteLine("second part: " + secondPart);


/*
// Плохой день.
//Необходимо с помощью метода substring удалить слово "плохой".
//После чего необходимо используя команду insert создать строку со значением:
//Хороший день!!!!!!!!!.
//Заменить последний "!" на "?"



string day = "Плохой день";

Console.WriteLine(day);

day = day.Substring(6);

Console.WriteLine(day);

string insert1 = "Хороший";
string insert2 = "!!!!!!!!!";

day = day.Insert(0, insert1);
day = day.Insert(12, insert2);

Console.WriteLine(day);

day = day.Remove(20);
day = day.Insert(20, "?");

Console.WriteLine(day);


// Задание 1.1 Напишите консольную программу, пользователь вводит с клавиатуры число. Программа проверяет и выводит на консоль результат ""Число четное"" либо ""Число нечетное"", либо ""Введено некорректное значение"".

Console.WriteLine("enter the number x");
int x = Convert.ToInt32(Console.ReadLine());

if (x % 2 == 0)
{
    Console.WriteLine("even number");
}
else if (x % 2 == 1)
{
    Console.WriteLine("odd number");
}
else
{
    Console.WriteLine("incorrect value");
}


// Задание 1.2 Пользователь вводит номер месяца (от 1 до 12). Вывести на консоль время года.// Сократить с 12 до 4

Console.WriteLine("Enter the month number from 1 to 12");
int numberMonth = Convert.ToInt32(Console.ReadLine());

if ((numberMonth == 12) & (numberMonth <= 2))
{
    Console.WriteLine("winter");
}
else if ((numberMonth >= 3) & (numberMonth <= 5))
{
    Console.WriteLine("spring ");
}
else if ((numberMonth >= 6) & (numberMonth <= 8))
{
    Console.WriteLine("summer");
}
else if ((numberMonth >= 9) & (numberMonth <= 11))
{
    Console.WriteLine("autumn ");
}
else 
{
    Console.WriteLine("not found");
}


// Задание 1.3 Напишите консольную программу, пользователь вводит с клавиатуры поочередно три числа a, b, c. Проверить: выполняется ли неравенство a < b < c; выполняется ли неравенство b > a > c.//

Console.WriteLine("enter the number а1");
int a1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the number b1");
int b1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine("enter the number c1");
int c1 = Convert.ToInt32(Console.ReadLine());

Console.WriteLine(a1 < b1 && b1 < c1);
Console.WriteLine(b1 > a1 && a1 > c1);


//Задание 1.4  Пользователь вводит с клавиатуры любую строку (предложение). Проверить и вывести на консоль результат, содержит ли строка подстроку ""тест"".//

Console.WriteLine("Enter any string consisting of a sentence");
string name = Console.ReadLine();

if (name.Contains("test"))
{
    Console.WriteLine("the string contains the substring 'test'"); 
}
else
    {
    Console.WriteLine("the string does not contain the substring 'test'");
}
   
*/

// ДОДЕЛАЛА Задание 1.5 Пользователь вводит с консоли строку, которая может принимать 2 значения: 'ru' либо 'en'. Если она имеет значение 'ru', то вывести на консоль слово ""Брест"", а если имеет значение 'en' – то ""Brest"".  Решите задачу через if, через switch-case (должно быть 2 решения). Обработайте ситуацию, когда введенное значение не равно 'ru' либо 'en'. //
/*
Console.WriteLine("Enter the language in which you want to see the city name (en or ru)");
string language = Console.ReadLine();


if (language == "en")
{
    Console.WriteLine("Brest");
}
else if (language == "ru")
{
    Console.WriteLine("Брест");
}
else
{
    Console.WriteLine("there is no such language in the selection");
}


switch (language)
{
    case "en":
        Console.WriteLine("Brest");
        break;

    case "ru":
        Console.WriteLine("Брест");
        break;
}

// Задание 1.6 Используя тернарную операцию проверить, делится ли введенное с клавиатуры число на 8 без остатка.//

Console.WriteLine("Enter any number and I'll check if it's a multiple of 8.");
int number = Convert.ToInt32(Console.ReadLine());

string result = (number % 8 == 0) ? "shares" : "no shares";
    Console.WriteLine($"{result}");

 
//Задание 2

//ПЕРЕДЕЛАЛА Определить число, полученное выписыванием в обратном порядке цифр четырехзначного натурального числа n.

Console.WriteLine("enter a four-digit number");
int number = Convert.ToInt32(Console.ReadLine());

int reserv = 0;
int temp = number;

while (temp > 0)
{
    int digit = temp % 10;
    reserv = reserv * 10 + digit;
    temp = temp / 10;
}
Console.WriteLine(reserv);


//Дано четырехзначное натуральное n. Верно ли, что это число содержит
//ровно две цифры 7?

Console.WriteLine("enter a four-digit number");
int number = Convert.ToInt32(Console.ReadLine());

int  seven = 0;

for (int i = 0; i < 4; i++)
{
    if (number % 10 == 7)
    seven++;

    number /= 10;
}
    Console.WriteLine(seven == 2 ? "Yes, two sevens" : "No, there are no two sevens");



//ПЕРЕДЕЛАЛА Дано четырехзначное натуральное n. Верно ли, что сумма первых двух
//цифр равна сумме двух оставшихся цифр числа?



Console.WriteLine("enter a four-digit number");
 int number = Convert.ToInt32(Console.ReadLine());

    int n1 = number / 1000;
    int n2 = (number / 100) % 10;
    int n3 = (number / 10) % 10;
    int n4 = number % 10;

        if (n1 + n2 == n3 + n4)
    { 
            Console.WriteLine("Yes, the sum of the first two and the last two is equal to");
    }

        else
    {
        Console.WriteLine("Passed, the sum is not equal");
    }

/*

*/

//ДОДЕЛАLA Определить, есть ли среди первых пяти цифр дробной части заданного положительного вещественного числа, цифра 0.
/*
Console.WriteLine("Enter a positive real number");
double number = Convert.ToDouble(Console.ReadLine());

double drobn = number - (int)number;

bool zero = false;

for (int i = 0; i <= 5; i++)
{
    drobn = drobn * 10;

    int digit = (int)drobn;

    if (digit == 0)
        zero = true;

    drobn = drobn - digit;

    if (drobn == 0)
        break;

}
        Console.WriteLine(zero ? "In number 0" : "In number no 0");
    
/*
Console.WriteLine("Enter a positive real number");
double number = Convert.ToDouble(Console.ReadLine());
double number1 = number - Math.Truncate(number);
double number2 = number1 * 100000;
string number3 = Convert.ToString(number2);
if (number3.Contains("0"))
{
    Console.WriteLine("Yes, there is a zero in the fractional part.");
}
else if (!(number3.Contains("0")))
{
    Console.WriteLine("No, the drone part does not contain zero.");
}

// Определить, есть ли среди первых четырех цифр дробной части заданного положительного вещественного числа, цифра 9.

if (number3.Contains("9"))
{
    Console.WriteLine("Yes, there is nine in the fractional part");
}
else if (!(number3.Contains("9")))
{
    Console.WriteLine("No, the drone part does not contain nine");
}

// Определить, равна ли первая цифра дробной части заданного положительного вещественного числа четвертой цифре. 


if (number3[0] == number3[3])
{ 
    Console.WriteLine("Yes, the first number is equal to the fourth");
}
else if (number3[0] != number3[3])
{
    Console.WriteLine("No, the first number is not equal to the fourth.");
}
else
{
    Console.WriteLine("The number entered is incorrect.");
}


// Задание год с порядковым номером y является високосным

Console.WriteLine("Enter the year:");
int year = Convert.ToInt32(Console.ReadLine());
bool visYEar = (year % 4 == 0);
if (visYEar)
{
   Console.WriteLine("Yes, the introduced year is a leap year!");
}
else
{
   Console.WriteLine("Sorry, but no...");
}



// целые числа x, y, z равны между собо
Console.WriteLine("Enter the integer numbers x, y i z");
Console.Write("x = ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("y = ");
int y = Convert.ToInt32(Console.ReadLine());
Console.Write("z = ");
int z = Convert.ToInt32(Console.ReadLine());

if (x == y && y == z)
{
    Console.WriteLine("The condition is met, the numbers are equal");
}
else
{
    Console.WriteLine("Everything is crap, redo it");
}


//И ИЛИ РАВНО ПЕРЕСМОТРЕТЬ только одно из целых чисел x, y, z положительно


Console.WriteLine("Enter the integer numbers x, y i z");
Console.Write("x = ");
int x = Convert.ToInt32(Console.ReadLine());
Console.Write("y = ");
int y = Convert.ToInt32(Console.ReadLine());
Console.Write("z = ");
int z = Convert.ToInt32(Console.ReadLine());

if ((x > 0 && y <= 0 && z <= 0) || (x <= 0 && y <= 0 && z > 0) || (x <= 0 && y > 0 && z <= 0))
{
    Console.WriteLine("Yes, only one number is positive.");
}

else
{ 
    Console.WriteLine("No, the condition is not met."); 
}




//!!!!!


// 1.Даны действительные числа x, y, z. Поменять значения переменных так, чтобы x < y < z;


// IF ELSE 
Console.WriteLine("Enter x: ");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter y: ");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter z: ");
double z = Convert.ToDouble(Console.ReadLine());

double t;

if (x > y)
{
    t = x;
    x = y;
    y = t;
}
else if (x > z)
{
    t = x;
    x = z;
    z = t;
}
else if (y > z)
{
    t = y;
    y = z;
    z = t;
}
else
{
}

    Console.WriteLine($"{x} < {y} < {z}");



// Ternarne

Console.WriteLine("Enter x: ");
double x = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter y: ");
double y = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter z: ");
double z = Convert.ToDouble(Console.ReadLine());

(x, y) = (x > y) ? (y, x) : (x, y);
(x, z) = (x > z) ? (z, x) : (x, z);
(y, z) = (y > z) ? (z, y) : (y, z);

Console.WriteLine($"{x} < {y} < {z}");

//Даны вещественные x1, x2, x3, x4. Поменять значения переменных так, чтобы x1 < x3 < x2 < x4 .

// IF ELSE 


Console.WriteLine("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x3: ");
double x3 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x4: ");
double x4 = Convert.ToDouble(Console.ReadLine());

string result = "x1 < x3 < x2 < x4";

double t;

if (x1 > x3)
{
    t = x1;
    x1 = x3;
    x3 = x1;

}
 if (x1 > x2)
{
    t = x1;
    x1 = x2;
    x2 = t;
}
 if (x1 > x4)
{
    t = x1;
    x1 = x4;
    x4 = t;
}
if (x3 > x2)
{
    t = x3;
    x3 = x2;
    x2 = t;
}
if (x3 > x4)
{
    t = x3;
    x3 = x4;
    x4 = t;
}
if (x2 > x4)
{
    t = x2;
    x2 = x4;
    x4 = t;
}
    Console.WriteLine($"{x1} < {x3} < {x2} < {x4}");


// Ternarne
Console.WriteLine("Enter x1: ");
double x1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x2: ");
double x2 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x3: ");
double x3 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Enter x4: ");
double x4 = Convert.ToDouble(Console.ReadLine());

(x1, x3) = (x1 > x3) ? (x3, x1) : (x1, x3);
(x1, x2) = (x1 > x2) ? (x2, x1) : (x1, x2);
(x1, x4) = (x1 > x4) ? (x4, x1) : (x1,x4);
(x3, x2) = (x3 > x2) ? (x2, x3) : (x3, x2);
(x3, x4) = (x3 > x4) ? (x4, x3) : (x3,x4);
(x2, x4) = (x2 > x4) ? (x4, x2) : (x2, x4);

Console.WriteLine($"{x1} < {x3} < {x2} < {x4}");





// ЦИКЛЫ

//Выведите столбец чисел от 1 до 50.

int i = 1;
while (i <= 50)
{
    Console.WriteLine(i);
    i++;
}

for (int i = 1; i <= 50; i++)
    Console.WriteLine(i);


// Напишите программу, которая считает сумму первых 10 натуральных чисел.


int sum1 = 0;
int i = 1;
while (i <= 10)
{
    sum1 += i;
    i++;
}
Console.WriteLine(sum1);


int sum2 = 0;
for (int a = 1; a <= 10; a ++)
{ 
sum2 += a; 
}
Console.WriteLine(sum2);


//Дано число n=1000. Делите его на 2 столько раз, пока результат деления не станет меньше 50. 
//Какое число получится? Посчитайте количество итераций, необходимых для этого (итерация - это проход цикла).

int n = 1000;
int delen = 0;
while (n > 50)
{
    n = n / 2;
    delen++;
}
    Console.WriteLine($"After dividing by 2 we get the number {n}");
    Console.WriteLine($"Number of divisions (iterations) {delen}"); 


int delen1 = 0;
for (int n1 = 1000; n1 >= 50; delen1++)
{
    n1 = n1 / 2;
    Console.WriteLine($"After dividing by 2 we get the number {n1}");
}
Console.WriteLine($"Number of divisions (iterations) {delen1}");



//Пользователь вводит число. Выведите n строк, добавляя следующее натуральное число на каждой строке. Пример 

// While

Console.WriteLine("Enter the number of lines: ");
int number = Convert.ToInt32(Console.ReadLine());
int i = 1;
while (i <= number)
{
    int j = 1;
        while (j <= i)
    {
        Console.Write(j + "");
        j ++;
    }
    Console.WriteLine();
    i ++;
}
*/ 

// FOR
/*
Console.WriteLine("Enter the number of lines: ");
int number = Convert.ToInt32(Console.ReadLine());
string s = "";
for (int i = 1; i <= number; i++)
{
    s = s + i;
    Console.WriteLine(s);
}



// Написать консольный калькулятоr

/*
while (true)
{
    Console.WriteLine("choose what you need to do with two numbers: ");
    Console.WriteLine(" 1. Add two numbers");
    Console.WriteLine(" 2. Subtract two numbers");
    Console.WriteLine(" 3. Multiply two numbers");
    Console.WriteLine(" 4. Divide two numbers");
    Console.WriteLine(" 5. Exit the program");

    int operation = Convert.ToInt32(Console.ReadLine());

    if (operation == 5)
    {
        Console.WriteLine("you have logged out of the program");
        break;
    }

    Console.WriteLine("enter the first number");
    int x1 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine("enter the second number");
    int x2 = Convert.ToInt32(Console.ReadLine());
    Console.WriteLine("result:");
    
    if (operation == 1)
    {
        Console.WriteLine(x1 + x2);
    }
    
    else if (operation == 2)
    {
        Console.WriteLine(x2 - x1);
    }
    
    else if (operation == 3)
    {
        Console.WriteLine(x1 * x2);
    }
    
    else if (operation == 4)
    {
        Console.WriteLine(x1 / x2);
    }
    else
    {
        Console.WriteLine("Please select a valid operation");
    }
}
*/


// Написать игру "Угадай число".

/*

    Random random = new Random();
    int randomNumber = random.Next(0, 100);

while (true)
{
    Console.WriteLine("Enter any number from 0 to 100 and I'll tell you if you guessed it.");
    int number = Convert.ToInt32(Console.ReadLine());

    if (number < randomNumber)
    {
        Console.WriteLine("your number is less than the guessed one");
    }
    else if (number > randomNumber)
    {
        Console.WriteLine("your number is higher than the guessed one");
    }
    else if (number == randomNumber)
    {
        Console.WriteLine("yes they are equal");
        Console.WriteLine(randomNumber);
        break;
    }
}

*/

// Массивы
/*
//Дан массив целых чисел.
//1.Вывести все чётные числа массива в одну строку через пробел.


int[] numbers = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
        Console.Write(numbers[i] + " ");
}
Console.WriteLine();
// 2. Посчитать среднее арифметическое всех чётных элементов.

int sum = 0;
int quantity = 0;

for (int i = 0; i < numbers.Length; i++)
{
    if (numbers[i] % 2 == 0)
    {
        sum = sum + numbers[i];
        quantity = quantity + 1;
    }
}
// Если чётных нет — вывести сообщение "Нет чётных чисел".
if (quantity > 0)
{
    double quantifyDetla = (double) sum / quantity;
    Console.WriteLine("arithmetic mean: " + quantifyDetla);
}
else
{ 
    Console.WriteLine("there are no even numbers");
}
*/



// Дан массив строк (например, имена, слова и т.п.).
/*
string[] words = { "home", "house", "dog", "funny", "wowwowwow", "mamamamam"};

//1.Найти строку с максимальной длиной.
//2. Если таких несколько — взять первую, которая встретилась.
//3. Вывести:• саму строку • её длину
string longeWords = words[0];

for (int i = 1; i < words.Length; i++)
{ 
    if (words[i].Length > longeWords.Length)
    {
        longeWords = words[i];
    }
}

Console.WriteLine("Max longe string: " + longeWords);

Console.WriteLine(" Lenght max string: " + longeWords.Length);
*/

/*
//Дан массив целых чисел и число N (можно считать, что N >= 0).
//1.Сдвинуть элементы массива вправо на N позиций.
// 2. Элементы, “выталкиваемые” за пределы массива, должны переходить в начало.
// 3. Вывести новый массив


int[] numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

int N = Convert.ToInt32(Console.ReadLine());

int[] result = new int[numbers.Length];

for (int i = 0; i < numbers.Length; i++)
{
    int element = i + N;

    if (element >= numbers.Length)
    {
        element = element - numbers.Length;
    }

    result[element] = numbers[i];
}

Console.Write("Result: ");
for (int i = 0; i < result.Length; i++)
{
    Console.Write(result[i]);
}
*/



//Дан массив строк и одна отдельная строка pattern.
// 1.Найти все элементы массива, которые содержат pattern как подстроку.
// 2. Вывести их индексы и сами строки.
// 3. Если ни одна строка не содержит pattern — вывести "Совпадений не найдено".

/*
string[] word = { "design", "weavy", "piece", "pattern", "kkpatternpp" };
string pattern = ("pattern");

for (int i = 0; i < word.Length; i++)
{
    if (word[i].Contains(pattern))
    {
        Console.WriteLine($"Srting number {i}: {word[i]}");
    }
    else
    {
        Console.WriteLine("the string does not contain the substring "pattern"");
    }
}
*/

//Дан массив целых чисел.
// • остаются только первые вхождения каждого числа,
// • все последующие дубликаты удаляются,
// • порядок сохраняется
/*
int[] numbers = { 1, 2, 2, 3, 3, 4, 5, 5, 8, 9 };
int[] massive2 = { };

var result = numbers.Union(massive2);
foreach (int i in result)
    Console.Write(i + " ");
*/

//Дан массив строк. ["cat", "hello"] → ["tac", "olleh"]
// • каждую строку развернуть 
// • вывести новый массив.
/*
string[] word = { "cat", "hello" };
string[] newWord = new string [word.Length];

for (int i = 0; i < word.Length; i++)
{
    if (word[i] == "cat")
    {
        word[i] = "tac";
    }
    if (word[i] == "hello")
    {
        word[i] = "hello";
    }
    newWord[i] = word[i];
    Console.Write(newWord[i]+ " ");
}
*/
//Проверка, является ли массив палиндромом
//Массив считается палиндромом, если читается одинаково слева направо и справа налево.

// АНДРЕЙ КАК МНЕ ВЫВЕСТИ НЕ ТРИ РАЗА ВЕРНОЕ

/*
int[] massiv = { 1, 2, 3, 4, 5, 6, 7, 8 };
int[] massiv1 = { 1, 2, 3, 4, 3, 2, 1 };

for (int i = 0; i < massiv.Length/2; i++)
{
    if (massiv[i] == massiv[massiv.Length - i -1])
    {
        Console.WriteLine($"{massiv} palindrom");
    }
    else if (massiv[i] != massiv[massiv.Length - i - 1])
    {
        Console.WriteLine($"{massiv} no palindrom");
        break;
    }
}
for (int i = 0; i < massiv1.Length / 2; i++)
{
    if (massiv1[i] == massiv1[massiv1.Length - i - 1])
    {
        Console.WriteLine($"{massiv1} palindrom");
    }
    else if (massiv1[i] != massiv1[massiv1.Length - i - 1])
    {
        Console.WriteLine($"{massiv1} no palindrom");
        break;
    }
}
*/


//Дан массив чисел 
//Нужно вывести на экран сколько раз определенное число встречается в этот массиве 
//Пример [1,1,2,3,3,3]
//1 → 2 раза
//2 → 1 раз
//3 → 3 разаДан массив чисел 
/*
int[] numbers = { 1, 1, 2, 3, 3, 3 };
int result1 = 0;
int result2 = 0;
int result3 = 0;
foreach (int number in numbers)
{
    if (number == 1)
    {
        result1++;
    }
    else if (number == 2)
    {
        result2++;
    }
    else if (number == 3)
    {
        result3++;
    }
}
    Console.WriteLine($"1 - {result1}");
    Console.WriteLine($"2 - {result2}");
    Console.WriteLine($"3 - {result3}");
*/


// Объединение двух массивов без дубликатов
/*
int[] massiv1 = { 1, 2, 3, 3, 4, 4 };
int[] massive2 = {3, 3, 4, 5, 5 };

var result = massiv1.Union(massive2);
foreach (int i in result)
    Console.Write(i + " ");
*/
/*
//Проверить, что в массиве нет двух соседних одинаковых чисел
//Если есть две одинаковые подряд — вывести их индекс.
//[1, 2, 2, 3] → “Повтор на позиции: 2”

int[] massiv = { 1, 2, 3, 3, 4, 4, 5 };
for (int i = 1; i < massiv.Length; i++)
    if (massiv[i] == massiv[i-1])
    {
        Console.WriteLine($"Повтор на позиции: {massiv[i]}");
    }
*/