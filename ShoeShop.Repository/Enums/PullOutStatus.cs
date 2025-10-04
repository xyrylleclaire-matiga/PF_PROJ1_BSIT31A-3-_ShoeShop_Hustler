namespace ShoeShop.Repository.Enums
{
    /// <summary>
    /// Represents the status of a stock pull-out request
    /// </summary>
    public enum PullOutStatus
    {
        Pending = 0,      // Pull-out requested, awaiting approval
        Approved = 1,     // Approved by manager, ready to process
        Completed = 2,    // Pull-out completed, stock removed
        Rejected = 3      // Pull-out rejected by manager
    }
}