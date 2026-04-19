using System.Collections.Generic;

namespace FleetManagerKata;

public class FleetManager
{
    IList<Vehicle> Vehicles;

    public FleetManager(IList<Vehicle> Vehicles)
    {
        this.Vehicles = Vehicles;
    }

    public void ProcessDay()
    {
        for (var i = 0; i < Vehicles.Count; i++)
        {
            if (Vehicles[i].Model != "Classic Restoration" && Vehicles[i].Model != "Rental vehicles for FORMULA1 Grand Prix weekend")
            {
                if (Vehicles[i].Reliability > 0)
                {
                    if (Vehicles[i].Model != "Tesla Cybertruck Armored Edition")
                    {
                        Vehicles[i].Reliability = Vehicles[i].Reliability - 1;
                    }
                }
            }
            else
            {
                if (Vehicles[i].Reliability < 50)
                {
                    Vehicles[i].Reliability = Vehicles[i].Reliability + 1;

                    if (Vehicles[i].Model == "Rental vehicles for FORMULA1 Grand Prix weekend")
                    {
                        if (Vehicles[i].DaysUntilService < 11)
                        {
                            if (Vehicles[i].Reliability < 50)
                            {
                                Vehicles[i].Reliability = Vehicles[i].Reliability + 1;
                            }
                        }

                        if (Vehicles[i].DaysUntilService < 6)
                        {
                            if (Vehicles[i].Reliability < 50)
                            {
                                Vehicles[i].Reliability = Vehicles[i].Reliability + 1;
                            }
                        }
                    }
                }
            }

            if (Vehicles[i].Model != "Tesla Cybertruck Armored Edition")
            {
                Vehicles[i].DaysUntilService = Vehicles[i].DaysUntilService - 1;
            }

            if (Vehicles[i].DaysUntilService < 0)
            {
                if (Vehicles[i].Model != "Classic Restoration")
                {
                    if (Vehicles[i].Model != "Rental vehicles for FORMULA1 Grand Prix weekend")
                    {
                        if (Vehicles[i].Reliability > 0)
                        {
                            if (Vehicles[i].Model != "Tesla Cybertruck Armored Edition")
                            {
                                Vehicles[i].Reliability = Vehicles[i].Reliability - 1;
                            }
                        }
                    }
                    else
                    {
                        Vehicles[i].Reliability = Vehicles[i].Reliability - Vehicles[i].Reliability;
                    }
                }
                else
                {
                    if (Vehicles[i].Reliability < 50)
                    {
                        Vehicles[i].Reliability = Vehicles[i].Reliability + 1;
                    }
                }
            }
        }
    }
}
