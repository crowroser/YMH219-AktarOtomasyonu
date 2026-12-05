using Aktar.Core.Common;

namespace Aktar.Core.Entities;

/// <summary>Karışım ürününün içindeki malzeme ve miktarı.</summary>
public class RecipeItem : BaseEntity
{
    public int MixtureProductId { get; private set; }
    public Product MixtureProduct { get; private set; } = null!;

    public int IngredientProductId { get; private set; }
    public Product IngredientProduct { get; private set; } = null!;

    public decimal Quantity { get; private set; }

    protected RecipeItem() { }

    public RecipeItem(Product mixtureProduct, Product ingredientProduct, decimal quantity)
    {
        MixtureProduct = mixtureProduct ?? throw new ValidationException("Karışım ürünü zorunludur.");
        IngredientProduct = ingredientProduct ?? throw new ValidationException("Karışım malzemesi zorunludur.");
        MixtureProductId = mixtureProduct.Id;
        IngredientProductId = ingredientProduct.Id;
        ChangeQuantity(quantity);
    }

    public void ChangeQuantity(decimal quantity)
    {
        if (quantity <= 0)
            throw new ValidationException("Karışım malzeme miktarı sıfırdan büyük olmalıdır.");
        Quantity = Numbers.RoundQuantity(quantity);
    }
}
