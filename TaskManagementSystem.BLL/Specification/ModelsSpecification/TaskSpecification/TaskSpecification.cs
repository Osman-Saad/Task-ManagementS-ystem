using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Task = TaskManagementSystem.DAL.Models.Task;
namespace TaskManagementSystem.BLL.Specification.ModelsSpecification.TaskSpecification
{
    public class TaskSpecification:BaseSpecification<Task>
    {
        public TaskSpecification()
        {
            setOrderByASC(T=>T.CreatedDate);
        }
        public TaskSpecification(string search)
            :base(
                 T=>(T.Title.Contains(search)) || (T.Description.Contains(search))
                 )
        {
            setOrderByASC(T => T.CreatedDate);
        }
    }
}
