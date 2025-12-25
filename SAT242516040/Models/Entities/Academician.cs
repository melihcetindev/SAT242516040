using SAT242516040.Models.MyResource;
using System;
using System.ComponentModel.DataAnnotations;

namespace SAT242516040.Entities
{
    public class Academician
    {
        [Sortable(true)]
        [Editable(false)]
        [Viewable(true)]
        [LocalizedDescription("Id", typeof(MyResource))]
        public int Id { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("FirstName", typeof(MyResource))]
        public string FirstName { get; set; } = string.Empty;

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("LastName", typeof(MyResource))]
        public string LastName { get; set; } = string.Empty;

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("Title", typeof(MyResource))]
        public string Title { get; set; } = string.Empty;

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("Email", typeof(MyResource))]
        public string Email { get; set; } = string.Empty;
    }
}