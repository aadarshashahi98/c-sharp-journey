interface ICustomer {
    int CustomerID{get; set;}
    
    void ApplyLoyalityDiscount() {
        Console.WriteLine("Applying 10% loyalty discount."); 
    }
}

