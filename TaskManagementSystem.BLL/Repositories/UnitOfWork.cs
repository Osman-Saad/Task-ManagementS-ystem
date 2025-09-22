using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskManagementSystem.BLL.IRepositories;
using TaskManagementSystem.DAL.Data;

namespace TaskManagementSystem.BLL.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable repositories;
        public AppDbContext AppDbContext { get; }

        public UnitOfWork(AppDbContext appDbContext)
        {
            AppDbContext = appDbContext;
            repositories = new Hashtable();
        }


        public async Task<int> CompleteAsync() =>
            await AppDbContext.SaveChangesAsync();

        public ValueTask DisposeAsync()=>
            AppDbContext.DisposeAsync();

        public IGenericRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T).Name;
            if (!repositories.ContainsKey(type))
            {
                repositories[type] = new GenericRepository<T>(AppDbContext);    
            }
            return repositories[type] as IGenericRepository<T>;
        }
    }
}
