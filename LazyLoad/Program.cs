using System;
public class Person
{
    public string Name { get; set; }
    public int Age { get; set; }
    public string City { get; set; }
}

class Program
{
    static void Main()
    {
        List<Person> person = new List<Person>()
        {
            new Person(){ Name = "Andrey", Age = 24, City = "Kyiv"},
            new Person(){ Name = "Liza", Age = 18, City = "Odesa"},
            new Person(){ Name = "Oleg", Age = 15, City = "London"},
            new Person(){ Name = "Sergey", Age = 55, City = "Kyiv"},
            new Person(){ Name = "Sergey", Age = 32, City = "Lviv"}
        };

        var res = person.Where(p => p.Age > 25);
        foreach (var p in res)
            Console.WriteLine($"{p.Name}, {p.Age}, {p.City}");

        var city = person.Where(p => p.City != "London");
        foreach (var p in city)
            Console.WriteLine($"{p.Name} живе у {p.City}");

        var cityK = person.Where(p => p.City == "Kyiv");
        foreach (var p in cityK)
            Console.WriteLine($"{p.Name} живе у Києві");

        var Serg = person.Where(p => p.Age > 35 && p.Name == "Sergey");
        foreach (var p in Serg)
            Console.WriteLine($"{p.Name}, {p.Age}, {p.City}");

        var cityOdes = person.Where(p => p.City == "Odesa");
        foreach (var p in cityOdes)
            Console.WriteLine($"{p.Name} живе в Одесі");


       //var res = from p in person
        //           where p.Age >= 25
        //           select p;

        //var city = from p in person
        //            where p.City != "London"
        //            select p;

        //var cityK = from p in person
        //             where p.City == "Kyiv"
        //             select p.Name;

        //var Serg = from p in person
        //            where p.Age > 35 && p.Name == "Sergey"
        //            select p;

        //var cityOdes = from p in person
        //                where p.City == "Odesa"
        //                select p;

    }
}

