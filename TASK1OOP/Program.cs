namespace TASK1OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q01

            // foreach (WeekDays day in Enum.GetValues(typeof(WeekDays)))
            //{
            //    Console.WriteLine(day);
            //}
            #endregion
            #region Q02
            //Person[] people = new Person[3];
            //people[0] = new Person { Name = "Alice", Age = 30 };
            //people[1] = new Person { Name = "Bob", Age = 25 };
            //people[2] = new Person { Name = "Charlie", Age = 35 };

            //foreach (var person in people)
            //{
            //    Console.WriteLine($"Name: {person.Name}, Age: {person.Age}");
            //}
            #endregion
            #region Q03

            //Console.WriteLine("Enter a season (Spring, Summer, Autumn, Winter): ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Seasons season))
            //{
            //    switch (season)
            //    {
            //        case Seasons.Spring:
            //            Console.WriteLine("March to May");
            //            break;
            //        case Seasons.Summer:
            //            Console.WriteLine("June to August");
            //            break;
            //        case Seasons.Autumn:
            //            Console.WriteLine("September to November");
            //            break;
            //        case Seasons.Winter:
            //            Console.WriteLine("December to February");
            //            break;
            //        default:
            //            Console.WriteLine("Invalid season.");
            //            break;
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid season input.");
            //}
            #endregion
            #region Q04

            //Permissions myPermissions = Permissions.Read | Permissions.Write;

            //Console.WriteLine("Current permissions: " + myPermissions);

            //// Add Execute permission
            //myPermissions |= Permissions.Execute;
            //Console.WriteLine("After adding Execute: " + myPermissions);

            //// Remove Write permission
            //myPermissions &= ~Permissions.Write;
            //Console.WriteLine("After removing Write: " + myPermissions);

            //// Check if Delete permission exists
            //if ((myPermissions & Permissions.Delete) != 0)
            //{
            //    Console.WriteLine("Delete permission exists.");
            //}
            //else
            //{
            //    Console.WriteLine("Delete permission does not exist.");
            //}
            #endregion
            #region Q05

            //Console.WriteLine("Enter a color : ");
            //string input = Console.ReadLine();

            //if (Enum.TryParse(input, true, out Colors color))
            //{
            //    if (color == Colors.Red || color == Colors.Green || color == Colors.Blue)
            //    {
            //        Console.WriteLine($"{input} is a primary color.");
            //    }
            //    else
            //    {
            //        Console.WriteLine($"{input} is not a primary color.");
            //    }
            //}
            //else
            //{
            //    Console.WriteLine("Invalid color input.");
            //}
            #endregion
            #region Q06

            //Console.WriteLine("Enter the coordinates of the first point (x y): ");
            //var input1 = Console.ReadLine().Split();
            //Point point1 = new Point(double.Parse(input1[0]), double.Parse(input1[1]));

            //Console.WriteLine("Enter the coordinates of the second point (x y): ");
            //var input2 = Console.ReadLine().Split();
            //Point point2 = new Point(double.Parse(input2[0]), double.Parse(input2[1]));

            //double distance = point1.DistanceTo(point2);
            //Console.WriteLine($"The distance between the points is: {distance}");
            #endregion
            #region Q07
            //Person[] people = new Person[3];
            //for (int i = 0; i < 3; i++)
            //{
            //    Console.WriteLine($"Enter details for person {i + 1}:");
            //    Console.Write("Name: ");
            //    people[i].Name = Console.ReadLine();
            //    Console.Write("Age: ");
            //    people[i].Age = int.Parse(Console.ReadLine());
            //}

            //Person oldestPerson = people[0];
            //foreach (var person in people)
            //{
            //    if (person.Age > oldestPerson.Age)
            //    {
            //        oldestPerson = person;
            //    }
            //}

            //Console.WriteLine($"The oldest person is {oldestPerson.Name}, aged {oldestPerson.Age}.");

            #endregion
        }
    }
}
