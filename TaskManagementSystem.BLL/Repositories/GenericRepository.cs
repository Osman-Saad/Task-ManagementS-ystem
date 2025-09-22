using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.BLL.IRepositories;
using TaskManagementSystem.BLL.Specification;
using TaskManagementSystem.DAL.Data;

namespace TaskManagementSystem.BLL.Repositories
{
    public class GenericRepository<Model> : IGenericRepository<Model> where Model : class
    {
        private readonly AppDbContext appDbContext;

        public GenericRepository(AppDbContext appDbContext)
        {
            this.appDbContext = appDbContext;
        }
        public async Task AddAsync(Model model) =>
           await appDbContext.Set<Model>().AddAsync(model);

        public void DeleteAsync(Model model) =>
            appDbContext.Set<Model>().Remove(model);

        public async Task<IEnumerable<Model>> GetAllAsync() =>
            await appDbContext.Set<Model>().ToListAsync();

        public async Task<IEnumerable<Model>> GetAllWithSpecificationAsync(ISpecification<Model> spec) =>
           await ApplySpecification(spec).ToListAsync();

        public async Task<Model?> GetByIdAsync(int id) =>
            await appDbContext.Set<Model>().FindAsync(id);


        public void UpdateAsync(Model model) =>
            appDbContext.Set<Model>().Update(model);

        private IQueryable<Model> ApplySpecification(ISpecification<Model> spec)=>
            SpecificationEveluator<Model>.GetQuery(appDbContext.Set<Model>(), spec);

    }
}
