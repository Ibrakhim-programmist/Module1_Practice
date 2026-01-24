

class Vehicle
{
    public string mark;
    public string model;
    public int year;

    public Vehicle(string mark, string model, int year)
    {
        this.mark = mark;
        this.model = model;
        this.year = year;
    }


    public void EngineStart()
    {
        Console.WriteLine("Engine started");
    }

    public void EngineStop()
    {
        Console.WriteLine(" Engine stopped");
    }
}


class Car : Vehicle
{
    public int doors;
    public string transmission;

    public Car(string mark, string model, int year, int doors, string transmission)
    : base(mark, model, year)
    {
        this.doors = doors;
        this.transmission = transmission;
    }



}

class Motorcycle : Vehicle
{
    public string bodyType;
    public bool hasBox;

    public Motorcycle(string mark, string model, int year, string bodyType, bool hasBox)
    : base(mark, model, year)
    {
        this.bodyType = bodyType;
        this.hasBox = hasBox;
    }



}


class Garage
{
    private List<Vehicle> garages = new List<Vehicle>();

    

    public void AddVehicle(Vehicle garage)
    {
        garages.Add(garage);
        Console.WriteLine("added to garage");
    }

    public void RemoveVehicle(Vehicle garage)
    {
        garages.Remove(garage);
        Console.WriteLine("removed from garage");
    }

    public List<Vehicle> GetVehicles()
    {
        return garages;
    }
}

class Fleet
{
    private List<Garage> garages = new List<Garage>();

    public void AddGarage(Garage garage)
    {
        garages.Add(garage);
        Console.WriteLine("Garage added to fleet");
    }

    public void RemoveGarage(Garage garage)
    {
        garages.Remove(garage);
        Console.WriteLine("Garage removed from fleet");
    }

    public Vehicle FindVehicle(string model)
    {
        foreach (var garage in garages)
        {
            foreach (var vehicle in garage.GetVehicles())
            {
                if (vehicle.model == model)
                    return vehicle;
            }
        }
        return null;
    }


}

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car("Honda", "Civic", 2020, 4, "Automatic");
        Motorcycle moto1 = new Motorcycle("Yamaha", "R1", 2022, "Sport", false);

        Garage garage1 = new Garage();
        garage1.AddVehicle(car1);
        garage1.AddVehicle(moto1);

        Fleet fleet = new Fleet();
        fleet.AddGarage(garage1);

        garage1.RemoveVehicle(car1);
        fleet.RemoveGarage(garage1);
    }
}

