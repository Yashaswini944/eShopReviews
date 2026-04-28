using System;

namespace ApplicationCore.Entities
{
    public class Review
    {
        public int Id { get; set; }

        public int ProductId { get; set; }

        public int Rating { get; set; } // 1–5 stars

        public string Comment { get; set; }

        public string UserName { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
