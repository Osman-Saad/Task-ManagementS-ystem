using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.BLL.Specification
{
    public interface ISpecification<T> where T : class
    {
        public Expression<Func<T,bool>>? Criteria { get; set; }
        public ICollection<Expression<Func<T,object>>> Includes { get; set; }
        public Expression<Func<T,object>>? OrderByASC { get; set; }
        public Expression<Func<T,object>>? OrderByDESC { get; set; }

    }
}
