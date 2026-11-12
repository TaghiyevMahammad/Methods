//1)Kitab etiketi çap et. Metod kitabın adını və müəllifini qəbul etsin. Etiketdə kitabın adı birinci sətirdə, müəllifi isə ikinci sətirdə göstərilsin.
#region

//Console.Write("Kitabin adini daxil edin : ");
//string bookTitle = Console.ReadLine();
//Console.Write("Kitabin muellifini daxil edin : ");
//string bookAuthor = Console.ReadLine();

// void variant
//PrintBookLabel(bookTitle, bookAuthor);

// return variant
//string label = CreateBookLabel(bookTitle, bookAuthor);
//Console.WriteLine(label);

//static void PrintBookLabel(string title, string author)
//{
//    Console.WriteLine(title);
//    Console.WriteLine(author);
//}

//static string CreateBookLabel(string title, string author)
//{
//    return $"{title}\n{author}";
//}

#endregion

//2)Sifarişin məbləğini hesabla. Metod bir məhsulun qiymətini və sayını qəbul edib sifarişin ümumi məbləğini hesablasın.
#region

//Console.Write("Mehsulun qiymetini daxil edin : ");
//decimal productPrice = decimal.Parse(Console.ReadLine());
//Console.Write("Mehsulun sayini daxil edin : ");
//int productCount = int.Parse(Console.ReadLine());

// void variant
//PrintOrderTotal(productPrice, productCount);

// return variant
//decimal total = CalculateTotal(productPrice, productCount);
//Console.WriteLine($"Umumi mebleg : {total}");

//static void PrintOrderTotal(decimal price, int count)
//{
//    decimal total = price * count;
//    Console.WriteLine($"Umumi mebleg : {total}");
//}

//static decimal CalculateTotal(decimal price, int count)
//{
//    return price * count;
//}

#endregion

//3)Yığım planını göstər. Metod günlərin sayını və hər gün yığılan məbləği qəbul etsin. Dövr vasitəsilə hər günün sonunda yığılan ümumi məbləği hesablasın.
#region

//Console.Write("Gunlerin sayini daxil edin : ");
//int days = int.Parse(Console.ReadLine());
//Console.Write("Her gun yigilan meblegi daxil edin : ");
//decimal dailyAmount = decimal.Parse(Console.ReadLine());

//// void variant
//PrintSavingsPlan(days, dailyAmount);

//// return variant
//string plan = CreateSavingsPlan(days, dailyAmount);
//Console.WriteLine(plan);

//static void PrintSavingsPlan(int days, decimal amount)
//{
//    decimal sum = 0;
//    for (int i = 1; i <= days; i++)
//    {
//        sum = sum + amount;
//        Console.WriteLine($"Gun {i} : {sum}");
//    }
//}

//static string CreateSavingsPlan(int days, decimal amount)
//{
//    decimal sum = 0;
//    string result = "";
//    for (int i = 1; i <= days; i++)
//    {
//        sum = sum + amount;
//        result = result + $"Gun {i} : {sum}\n";
//    }
//    return result;
//}

#endregion

//4)Şifrənin tələblərə uyğunluğunu yoxla. Şifrə ən azı 8 simvoldan ibarətdirsə və içində ən azı bir rəqəm varsa, tələblərə uyğundur.
#region

//Console.Write("Sifreni daxil edin : ");
//string password = Console.ReadLine();

//// void variant
//PrintPasswordResult(password);

//// return variant
//bool isValid = IsValidPassword(password);
//if (isValid)
//{
//    Console.WriteLine("Sifre uygundur.");
//}
//else
//{
//    Console.WriteLine("Sifre uygun deyil.");
//}

//static void PrintPasswordResult(string password)
//{
//    bool hasDigit = false;
//    foreach (char c in password)
//    {
//        if (char.IsDigit(c))
//        {
//            hasDigit = true;
//            break;
//        }
//    }

//    if (password.Length >= 8 && hasDigit)
//    {
//        Console.WriteLine("Sifre uygundur.");
//    }
//    else
//    {
//        Console.WriteLine("Sifre uygun deyil.");
//    }
//}

//static bool IsValidPassword(string password)
//{
//    if (password.Length < 8)
//    {
//        return false;
//    }

//    foreach (char c in password)
//    {
//        if (char.IsDigit(c))
//        {
//            return true;
//        }
//    }
//    return false;
//}

#endregion

//5)Kino biletləri üçün qəbz hazırla. 12 yaşdan kiçiklər üçün 4 AZN, 12–64 yaş aralığı üçün 8 AZN, 65 yaş və yuxarı üçün 6 AZN.
#region

//Console.Write("Tamasaci sayini daxil edin : ");
//int viewerCount = int.Parse(Console.ReadLine());
//int[] ages = new int[viewerCount];
//for (int i = 0; i < viewerCount; i++)
//{
//    Console.Write($"{i + 1}. tamasacinin yasi : ");
//    ages[i] = int.Parse(Console.ReadLine());
//}

//// void variant
//PrintReceipt(ages);

//// return variant
//decimal groupTotal = CalculateGroupTotal(ages);
//Console.WriteLine($"Bilet sayi : {ages.Length}");
//Console.WriteLine($"Umumi mebleg : {groupTotal} AZN");

//static void PrintReceipt(int[] ages)
//{
//    decimal sum = 0;
//    for (int i = 0; i < ages.Length; i++)
//    {
//        if (ages[i] < 12)
//        {
//            sum = sum + 4;
//        }
//        else if (ages[i] <= 64)
//        {
//            sum = sum + 8;
//        }
//        else
//        {
//            sum = sum + 6;
//        }
//    }
//    Console.WriteLine($"Bilet sayi : {ages.Length}");
//    Console.WriteLine($"Umumi mebleg : {sum} AZN");
//}

//static decimal GetTicketPrice(int age)
//{
//    if (age < 12)
//    {
//        return 4;
//    }
//    else if (age <= 64)
//    {
//        return 8;
//    }
//    else
//    {
//        return 6;
//    }
//}

//static decimal CalculateGroupTotal(int[] ages)
//{
//    decimal sum = 0;
//    foreach (int age in ages)
//    {
//        sum = sum + GetTicketPrice(age);
//    }
//    return sum;
//}

#endregion