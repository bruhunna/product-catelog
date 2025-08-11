namespace Domain.Entities;

public class Product
{
    // Unique identifier for the product.
    public Guid Id { get; set; }

    // The name of the product.
    public string Name { get; set; } = string.Empty; // Initialize to avoid null warnings

    // A detailed description of the product.
    public string Description { get; set; } = string.Empty;

    // The price of the product. Using decimal for monetary values to avoid floating-point inaccuracies.
    public decimal Price { get; set; }

    // Dimensions of the product (e.g., "W:179cm D:88cm H:65cm").
    public string Dimensions { get; set; } = string.Empty;

    // URL to the product image.
    public string ImageUrl { get; set; } = string.Empty;

    // Timestamp when the product record was created.
    public DateTime CreatedAt { get; set; }

    // Timestamp when the product record was last updated.
    public DateTime UpdatedAt { get; set; }
}