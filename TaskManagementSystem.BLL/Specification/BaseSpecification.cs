using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.BLL.Specification
{
    public class BaseSpecification<T> : ISpecification<T> where T : class
    {
        public Expression<Func<T, bool>>? Criteria { get; set; } = null;
        public ICollection<Expression<Func<T, object>>> Includes { get; set; } = new List<Expression<Func<T, object>>>();
        public Expression<Func<T, object>>? OrderByASC { get; set; } = null;
        public Expression<Func<T, object>>? OrderByDESC { get; set; } = null;
        public BaseSpecification()
        {
            
        }

        public BaseSpecification(Expression<Func<T,bool>> Criteria)
        {
            this.Criteria = Criteria;
        }

        public void setOrderByASC(Expression<Func<T,object>> expression)
        {
            this.OrderByASC = expression;
        }

        public void setOrderByDESC(Expression<Func<T, object>> expression)
        {
            this.OrderByDESC = expression;
        }
    }
}
