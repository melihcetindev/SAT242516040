using SAT242516040.Models.MyResource;
using System;
using System.ComponentModel.DataAnnotations;

namespace SAT242516040.Entities
{
    public class Department
    {
        [Sortable(true)]
        [Editable(false)]
        [Viewable(true)]
        [LocalizedDescription("Id", typeof(MyResource))]
        public int Id { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("Name", typeof(MyResource))]
        public string Name { get; set; } = string.Empty;
    }
}