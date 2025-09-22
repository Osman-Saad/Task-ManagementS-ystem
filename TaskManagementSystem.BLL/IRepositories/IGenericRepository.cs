using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.BLL.Specification;

namespace TaskManagementSystem.BLL.IRepositories
{
    public interface IGenericRepository<Model> where Model : class
    {
        public Task AddAsync(Model model);
        public Task<IEnumerable<Model>> GetAllAsync();
        public Task<Model?> GetByIdAsync(int id);
        public void DeleteAsync(Model model);
        public void UpdateAsync(Model model);
        public Task<IEnumerable<Model>> GetAllWithSpecificationAsync(ISpecification<Model> spec);
    }
}
