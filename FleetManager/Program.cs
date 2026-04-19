using System;
using System.Collections.Generic;

namespace FleetManagerKata;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Welcome to Fleet Manager!");

        IList<Vehicle> vehicles = new List<Vehicle>
        {
            new Vehicle {Model = "Ford Transit Van", DaysUntilService = 10, Reliability = 20},
            new Vehicle {Model = "Classic Restoration", DaysUntilService = 2, Reliability = 0},
            new Vehicle {Model = "Honda Civic Courier", DaysUntilService = 5, Reliability = 7},
            new Vehicle {Model = "Tesla Cybertruck Armored Edition", DaysUntilService = 0, Reliability = 80},
            new Vehicle {Model = "Tesla Cybertruck Armored Edition", DaysUntilService = -1, Reliability = 80},
            new Vehicle
            {
                Model = "Rental vehicles for FORMULA1 Grand Prix weekend",
                DaysUntilService = 15,
                Reliability = 20
            },
            new Vehicle
            {
                Model = "Rental vehicles for FORMULA1 Grand Prix weekend",
                DaysUntilService = 10,
                Reliability = 49
            },
            new Vehicle
            {
                Model = "Rental vehicles for FORMULA1 Grand Prix weekend",
                DaysUntilService = 5,
                Reliability = 49
            },
            // this prototype vehicle does not work properly yet
            new Vehicle {Model = "Prototype Solar Cruiser", DaysUntilService = 3, Reliability = 6}
        };

        var app = new FleetManager(vehicles);

        int days = 2;
        if (args.Length > 0)
        {
            days = int.Parse(args[0]) + 1;
        }

        for (var i = 0; i < days; i++)
        {
            Console.WriteLine("-------- day " + i + " --------");
            Console.WriteLine("model, daysUntilService, reliability");
            for (var j = 0; j < vehicles.Count; j++)
            {
                Console.WriteLine(vehicles[j].Model + ", " + vehicles[j].DaysUntilService + ", " + vehicles[j].Reliability);
            }
            Console.WriteLine("");
            app.ProcessDay();
        }
    }
}
