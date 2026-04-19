# Fleet Manager Refactoring Kata

## Build the project

Use your normal build tools to build the projects in Debug mode.
For example, you can use the `dotnet` command line tool:

``` cmd
dotnet build FleetManager.sln -c Debug
```

## Run the Fleet Manager Command-Line program

For e.g. 10 days:

``` cmd
FleetManager/bin/Debug/net8.0/FleetManager 10
```

## Run all the unit tests

``` cmd
dotnet test
```

Fleet Manager
=============

Hi and welcome to team Fleet Manager. As you know, we are a mid-size vehicle fleet depot with a prime location near the city's logistics hub, managed by a seasoned fleet coordinator named Morgan. We buy, maintain, and lease all kinds of vehicles. Unfortunately, our vehicles are constantly losing reliability as they approach their service deadlines. We have a system in place that updates our fleet status for us. It was developed by a no-nonsense contractor named Jenkins, who has moved on to new adventures. Your task is to add the new feature to our system so that we can begin managing a new category of vehicles. First an introduction to our system:

* All vehicles have a DaysUntilService value which denotes the number of days until the vehicle is due for maintenance
* All vehicles have a Reliability value which denotes how dependable the vehicle currently is
* At the end of each day our system lowers both values for every vehicle

Pretty simple, right? Well this is where it gets interesting:

* Once the service deadline has passed, Reliability degrades twice as fast
* The Reliability of a vehicle is never negative
* "Classic Restoration" vehicles actually increase in Reliability the older they get, as our mechanics learn them better
* The Reliability of a vehicle is never more than 50
* "Tesla Cybertruck Armored Edition", being an indestructible vehicle, never needs servicing and never decreases in Reliability
* "Rental vehicles for FORMULA1 Grand Prix weekend", like classic restorations, increase in Reliability as the event approaches; Reliability increases by 2 when there are 10 days or less and by 3 when there are 5 days or less but Reliability drops to 0 after the event

We have recently acquired a batch of prototype vehicles. This requires an update to our system:

* "Prototype" vehicles degrade in Reliability twice as fast as normal vehicles

Feel free to make any changes to the ProcessDay method and add any new code as long as everything still works correctly. However, do not alter the Vehicle class or Vehicles property as those belong to the regulatory compliance module maintained by the transport authority who will revoke our operating license if those interfaces change (you can make the ProcessDay method and Vehicles property static if you like, we'll cover for you).

Just for clarification, a vehicle can never have its Reliability increase above 50, however "Tesla Cybertruck Armored Edition" is an indestructible vehicle and as such its Reliability is 80 and it never alters.
