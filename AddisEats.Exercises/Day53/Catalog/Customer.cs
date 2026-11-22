namespace AddisEats.Catalog;

public record Customer(string Name, string PhoneNumber);

var customer1 = new Customer("Kalkidan", "0911000000");
var customer2 = new Customer("Kalkidan", "0911000000");

Console.WriteLine(customer1 == customer2); 