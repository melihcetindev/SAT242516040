using SAT242516040.Models.MyResource;
using System;
using System.ComponentModel.DataAnnotations;

namespace SAT242516040.Entities
{
    public class Publication
    {
        [Sortable(true)]
        [Editable(false)]
        [Viewable(true)]
        [LocalizedDescription("Id", typeof(MyResource))]
        public int Id { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("Title", typeof(MyResource))]
        public string Title { get; set; } = string.Empty;

        [Sortable(true)] // Uzun metin olsa da şablona uyarak true bıraktım
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("Abstract", typeof(MyResource))]
        public string Abstract { get; set; } = string.Empty;

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("PublicationYear", typeof(MyResource))]
        public int PublicationYear { get; set; }

        [Sortable(true)]
        [Editable(true)]
        [Viewable(true)]
        [LocalizedDescription("DoiNumber", typeof(MyResource))]
        public string DoiNumber { get; set; } = string.Empty;
    }
}