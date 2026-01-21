System.Console.WriteLine("Привет!");
System.Console.WriteLine("Отобразить:" +
"\n1. фио" +
"\n2. группу" +
"\n3. дату" +
"\n4. выход");
if (Console.ReadLine() == "1")
{
    System.Console.WriteLine("гельмут марк");
}
else if (Console.ReadLine() == "2")
{
    System.Console.WriteLine("исп-233");
}
else
{
    System.Console.WriteLine(Convert.ToString(DateTime.Now));
}

