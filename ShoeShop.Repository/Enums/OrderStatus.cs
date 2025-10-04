namespace ShoeShop.Repository.Enums
{
    /// <summary>
    /// Represents the status of a purchase order
    /// </summary>
    public enum OrderStatus
    {
        Pending = 0,      // Order created, awaiting confirmation
        Confirmed = 1,    // Order confirmed by supplier
        Shipped = 2,      // Order shipped by supplier
        Received = 3,     // Order received and stock updated
        Cancelled = 4     // Order cancelled
    }
}