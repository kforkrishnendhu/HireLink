using System;
namespace HireLink.Models.DTO
{
    public class PaginatedResult<T>
    {
        public List<T> Users { get; set; } = new List<T>();
        public int TotalCount { get; set; }
    }
}

