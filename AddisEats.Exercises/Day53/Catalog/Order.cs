namespace AddisEats.Catalog;

public class Order
{
    public int Id { get; set; }
    public string Area { get; set; } = "";
    public string CustomerName { get; set; } = "";
    public decimal TotalEtb { get; set; }
    public DateTime CreatedAt { get; set; }
}

var result = orders
    .Where(o => o.Area == "Bole" && o.TotalEtb > 500)
    .ToList();

var customers = orders
    .Select(o => o.CustomerName)
    .Distinct()
    .OrderBy(name => name)
    .ToList();

var revenue = orders
    .Where(o => o.Area == "Kazanchis")
    .Sum(o => o.TotalEtb);

var page3 = orders
    .OrderByDescending(o => o.CreatedAt)
    .Skip(20)
    .Take(10)
    .ToList();