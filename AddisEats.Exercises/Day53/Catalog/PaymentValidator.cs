namespace AddisEats.Catalog;

public static void ValidateAmount(decimal amount)
{
    if (amount <= 0)
    {
        throw new ArgumentOutOfRangeException(
            nameof(amount),
            "Amount must be positive.");
    }

    Console.WriteLine("Valid amount.");
}

//static void TestAmount(decimal amount)
//{
//    try
//    {
//        ValidateAmount(amount);
//    }
//    catch (ArgumentOutOfRangeException ex)
//    {
//        Console.WriteLine(ex.Message);
//    }
//    finally
//    {
//        Console.WriteLine("Finally block executed.");
//    }
//}

//TestAmount(100);
//TestAmount(0);