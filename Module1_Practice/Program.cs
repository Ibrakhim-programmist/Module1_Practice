

class Vehicle
{
    public string mark;
    public string model;
    public int year;

    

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

    public Car(){}
    public Car(int doors, string transmission)
        
    {
        this.doors = doors;
        this.transmission = transmission;
    }

    
}

class Motorcycle : Vehicle
{
    public string bodyType;
    public bool hasBox;

    public Motorcycle( string bodyType, bool hasBox)
        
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
}

class Program
{
    static void Main(string[] args)
    {
        Car car1 = new Car(4, "Civic");
        Motorcycle moto1 = new Motorcycle("Sport", false);

        Garage garage1 = new Garage();
        garage1.AddVehicle(car1);
        garage1.AddVehicle(moto1);

        Fleet fleet = new Fleet();
        fleet.AddGarage(garage1);

        car1.EngineStart();
        moto1.EngineStart();

    }
}
