using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.BLL.Specification
{
    public class SpecificationEveluator<T> where T : class
    {
        public static IQueryable<T> GetQuery(IQueryable<T> table,ISpecification<T> specification)
        {
            var query = table;
            if(specification.Criteria !=null)
                query = query.Where(specification.Criteria);
            if (specification.OrderByASC != null)
                query = query.OrderBy(specification.OrderByASC);
            if (specification.OrderByDESC != null)
                query = query.OrderByDescending(specification.OrderByDESC);
            query = specification.Includes.Aggregate(query, (currentQuery, includeExprstion) => currentQuery.Include(includeExprstion));
            return query;   
        }
    }
}
