using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace TaskManagementSystem.DAL.Models
{
    public enum TaskStatus
    {
        [EnumMember(Value ="Pending")]
        Pending,
        [EnumMember(Value = "InProgress")]
        InProgress,
        [EnumMember(Value = "Done")]
        Done
    }
}
