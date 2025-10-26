// See https://aka.ms/new-console-template for more information
//________________________________________________________________________ Assigmint 1 _____________________________________________________________________
Console.WriteLine("Enter A Day Number ");

int DayNum = Convert.ToInt32(Console.ReadLine());

if (DayNum > 7 || DayNum < 1)
{
    Console.WriteLine("UnValiedInput!!");

}

else
{
    switch (DayNum)
    {

        case 1:
            Console.WriteLine("Sunday");
            break;

        case 2:
            Console.WriteLine("Monday");
            break;

        case 3:
            Console.WriteLine("Tuesday");
            break;

        case 4:
            Console.WriteLine("Wednesday");
            break;


        case 5:
            Console.WriteLine("Thursday");
            break;

        case 6:
            Console.WriteLine("Friday");
            break;

        case 7:
            Console.WriteLine("Saturday");
            break;
    }

}
*/
//________________________________________________________________________ Assigmint 2 _____________________________________________________________________


Console.WriteLine("Enter A Month Number");

int monthNum = Convert.ToInt32(Console.ReadLine());


if (monthNum > 12 || monthNum < 1)
{
    Console.WriteLine("UnValiedInput!!");

}

else

{
    switch (monthNum)

    { case 1:
        Console.WriteLine($"Thes Is January => 31 days long");
        break;
    

      case 2:
        Console.WriteLine($"Thes Is February => 28 days long");
        break;

    case 3:
        Console.WriteLine($"Thes Is March => 31 days long");
        break;

    case 4:
        Console.WriteLine($"Thes Is April => 30 days long");
        break;

    case 5:
        Console.WriteLine($"Thes Is May => 31 days long");
        break;

    case 6:
        Console.WriteLine($"Thes Is June => 30 days long");
        break;

    case 7:
        Console.WriteLine($"Thes Is July => 31 days long");
        break;

    case 8:
        Console.WriteLine($"Thes Is August => 31 days long");
        break;

    case 9:
        Console.WriteLine($"Thes Is September => 30 days long");
        break;

    case 10:
        Console.WriteLine($"Thes Is October => 31 days long");
        break;

    case 11:
        Console.WriteLine($"Thes Is November => 30 days long");
        break;

    case 12:
        Console.WriteLine($"Thes Is December => 31 days long");
        break;
    }
 
}

       
