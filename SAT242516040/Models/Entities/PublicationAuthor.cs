using SAT242516040.Models.MyResource;
using System;
using System.ComponentModel.DataAnnotations;

namespace SAT242516040.Entities
{
    public class PublicationAuthor
    {
        [Sortable(true)]
        [Editable(false)]
        [Viewable(true)]
        [LocalizedDescription("Id", typeof(MyResource))]
        public int Id { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("PublicationId", typeof(MyResource))]
        public int PublicationId { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("AcademicianId", typeof(MyResource))]
        public int AcademicianId { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("AuthorOrder", typeof(MyResource))]
        public int AuthorOrder { get; set; }
    }
}