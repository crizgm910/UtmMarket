namespace UtmMarket.Core.Entities;

/// <summary>
/// Domain Entity representing a Customer.
/// </summary>
public class Customer(int customerId, string fullName, string email, bool isActive = true)
{
    public int CustomerId { get; init; } = customerId;

    public string FullName
    {
        get => field;
        set => field = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Full name cannot be null or empty.") 
            : value;
    } = fullName;

    public string Email
    {
        get => field;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email cannot be null or empty.");
            
            if (!value.Contains('@'))
                throw new ArgumentException("Invalid email format.");

            field = value;
        }
    } = email;

    public bool IsActive { get; set; } = isActive;
}
