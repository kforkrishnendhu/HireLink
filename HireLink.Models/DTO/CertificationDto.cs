using System;
namespace HireLink.Models.DTO
{
    public class CertificationDto
    {
        public int? CertificationId { get; set; }
        public string CertificationName { get; set; }
        public string IssuedBy { get; set; }
        public int YearReceived { get; set; }
    }
}