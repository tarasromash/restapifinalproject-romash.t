using Domain.Categories;
using LanguageExt;

namespace Application.Common.Interfaces.Repositories;

public interface ICategoryRepository
{
    Task<Category> Add(Category category, CancellationToken cancellationToken);
    Task<Option<Category>> GetById(CategoryId id, CancellationToken cancellationToken);
    Task<Option<Category>> GetByName(string name, CancellationToken cancellationToken);
    Task<IReadOnlyList<Category>> GetByIds(IReadOnlyCollection<CategoryId> ids, CancellationToken cancellationToken);
}