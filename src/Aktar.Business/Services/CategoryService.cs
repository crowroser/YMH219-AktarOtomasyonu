using Aktar.Core.Common;
using Aktar.Core.Dtos;
using Aktar.Core.Entities;
using Aktar.Core.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aktar.Business.Services;

public class CategoryService : ICategoryService
{
    private readonly IRepository<Category> _categories;
    private readonly IUnitOfWork _unitOfWork;

    public CategoryService(IRepository<Category> categories, IUnitOfWork unitOfWork)
    {
        _categories = categories;
        _unitOfWork = unitOfWork;
    }

    public Task<List<Category>> GetAllAsync(bool includeInactive = false, CancellationToken cancellationToken = default) =>
        _categories.Query()
            .AsNoTracking()
            .Where(c => includeInactive || c.IsActive)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);

    public async Task<Category> CreateAsync(CategoryInput input, CancellationToken cancellationToken = default)
    {
        await EnsureNameAvailableAsync(input.Name, null, cancellationToken);

        var category = new Category(input.Name, input.Description);
        await _categories.AddAsync(category, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return category;
    }

    public async Task UpdateAsync(int id, CategoryInput input, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Kategori bulunamadı.");

        await EnsureNameAvailableAsync(input.Name, id, cancellationToken);
        category.Update(input.Name, input.Description);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task SetActiveAsync(int id, bool isActive, CancellationToken cancellationToken = default)
    {
        var category = await _categories.GetByIdAsync(id, cancellationToken)
                       ?? throw new NotFoundException("Kategori bulunamadı.");
        category.SetActive(isActive);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task EnsureNameAvailableAsync(string name, int? excludingId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ValidationException("Kategori adı boş olamaz.");

        var trimmed = name.Trim();
        var exists = await _categories.Query()
            .AnyAsync(c => c.Name == trimmed && c.Id != excludingId, cancellationToken);

        if (exists)
            throw new ValidationException($"'{trimmed}' adlı kategori zaten var.");
    }
}
