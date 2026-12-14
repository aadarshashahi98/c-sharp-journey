interface ICustomer {
    int CustomerID{get; set;}
    
    void ApplyLoyalityDiscount() {
        Console.WriteLine("Applying 10% loyalty discount."); 
    }
}

class VIPCustomer : ICustomer {
    public int CustomerID{get; set;}

    void iCustomer.ApplyLoyalityDiscount() {
        Console.WriteLine($"Applying 20% loyalty discount for VIP customer with ID {CustomerId}.");
    }
}
