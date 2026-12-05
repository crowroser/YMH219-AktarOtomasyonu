using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Enums;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class MixtureService : IMixtureService
{
    private const decimal Markup = 1.25m;

    private readonly IRepository<Product> _products;
    private readonly IRepository<RecipeItem> _recipes;
    private readonly IUnitOfWork _unitOfWork;

    public MixtureService(
        IRepository<Product> products,
        IRepository<RecipeItem> recipes,
        IUnitOfWork unitOfWork)
    {
        _products = products;
        _recipes = recipes;
        _unitOfWork = unitOfWork;
    }

    public Task<List<RecipeItem>> GetRecipeAsync(int mixtureProductId, CancellationToken cancellationToken = default) =>
        _recipes.Query()
            .AsNoTracking()
            .Include(r => r.IngredientProduct)
            .Where(r => r.MixtureProductId == mixtureProductId)
            .OrderBy(r => r.IngredientProduct.Name)
            .ToListAsync(cancellationToken);

    public async Task<decimal> CalculatePriceAsync(int mixtureProductId, CancellationToken cancellationToken = default)
    {
        var recipe = await _recipes.Query()
            .Include(r => r.IngredientProduct)
            .Where(r => r.MixtureProductId == mixtureProductId)
            .ToListAsync(cancellationToken);

        return CalculatePrice(recipe);
    }

    public async Task SetRecipeAsync(int mixtureProductId, IReadOnlyList<RecipeLineRequest> lines, CancellationToken cancellationToken = default)
    {
        var mixture = await _products.GetByIdAsync(mixtureProductId, cancellationToken)
                      ?? throw new NotFoundException("Karışım ürünü bulunamadı.");

        if (mixture.Kind != ProductKind.Mixture)
            throw new ValidationException("Reçete yalnızca karışım türündeki ürünlere tanımlanabilir.");

        if (lines is null || lines.Count == 0)
            throw new ValidationException("Reçete en az bir malzeme içermelidir.");

        if (lines.Select(l => l.IngredientProductId).Distinct().Count() != lines.Count)
            throw new ValidationException("Aynı malzeme reçeteye iki kez eklenemez.");

        var existing = await _recipes.Query()
            .Where(r => r.MixtureProductId == mixtureProductId)
            .ToListAsync(cancellationToken);

        foreach (var item in existing)
            _recipes.Remove(item);

        var recipe = new List<RecipeItem>();
        foreach (var line in lines)
        {
            if (line.Quantity <= 0)
                throw new ValidationException("Malzeme miktarı sıfırdan büyük olmalıdır.");

            var ingredient = await _products.GetByIdAsync(line.IngredientProductId, cancellationToken)
                             ?? throw new NotFoundException("Reçetedeki malzeme bulunamadı.");
            if (ingredient.Id == mixtureProductId)
                throw new ValidationException("Karışım kendi reçetesine malzeme olamaz.");

            var item = new RecipeItem(mixture, ingredient, line.Quantity);
            recipe.Add(item);
            await _recipes.AddAsync(item, cancellationToken);
        }

        mixture.ChangePrice(CalculatePrice(recipe));
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private static decimal CalculatePrice(IReadOnlyCollection<RecipeItem> recipe)
    {
        var totalQuantity = recipe.Sum(r => r.Quantity);
        if (totalQuantity <= 0)
            throw new ValidationException("Reçete miktarı sıfır olamaz.");

        var totalCost = recipe.Sum(r => r.IngredientProduct.UnitPrice * r.Quantity);
        var unitPrice = totalCost / totalQuantity * Markup;
        return Numbers.RoundMoney(unitPrice);
    }
}
