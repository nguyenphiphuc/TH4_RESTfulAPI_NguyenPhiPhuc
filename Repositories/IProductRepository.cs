using _2387701131_NguyenPhiPhuc_TH4.Models;

namespace _2387701131_NguyenPhiPhuc_TH4.Repositories
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task UpdateAsync(Product product);
        Task DeleteAsync(int id);
    }
}