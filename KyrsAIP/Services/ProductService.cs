using KyrsAIP.Models;
using KyrsAIP.Services;
using Microsoft.EntityFrameworkCore;

namespace KyrsAIP.Services
{
    public class ProductService : IService<Product>
    {
        private readonly MmaContext db;
        public ProductService(MmaContext _db) => this.db = _db;
        public async Task<IEnumerable<Product>> GetAll()
        {
            return await db.Product.ToListAsync();
        }
        public async Task<Product> GetById(int id)
        {
            return await db.Product.FindAsync(id);
        }
        public async Task Create(Product entity)
        {
            db.Product.Add(entity);
            await db.SaveChangesAsync();
        }
        public async Task Delete(int id)
        {
            var chit = await db.Product.FindAsync(id);
            if (chit != null)
            {
                db.Product.Remove(chit);
                await db.SaveChangesAsync();
            }
        }
        public async Task Update(Product entity)
        {
            db.Entry(entity).State = EntityState.Modified;
            db.Product.Update(entity);
            await db.SaveChangesAsync();
        }
    }
}
