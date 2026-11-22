public static decimal DeliveryFee(string area, bool isVip = false)
{
    if (isVip) return 0m;

    return area switch
    {
        "Bole" => 50m,
        "Kazanchis" => 40m,
        "Piassa" => 30m,
        _ => 60m
    };
}

// Positional
Console.WriteLine(DeliveryFee("Bole", false));

// Named argument
Console.WriteLine(DeliveryFee(area: "Bole", isVip: true));

// Relying on default (isVip = false)
Console.WriteLine(DeliveryFee("Kazanchis"));



public static void Describe(int value)
{
    Console.WriteLine("Integer overload");
}

public static void Describe(string value)
{
    Console.WriteLine("String overload");
}

public static void Describe(decimal value)
{
    Console.WriteLine("Decimal overload");
}

// Calls
Describe(10);
Describe("Addis Eats");
Describe(10.5m);



