using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Infinity_Edu.Models
{
    [Table("CareerApplications")]
    public class CareerApplication
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string FirstName { get; set; }

        [Required, MaxLength(100)]
        public string LastName { get; set; }

        [MaxLength(20)]
        public string Gender { get; set; }

        [MaxLength(50)]
        public string MaritalStatus { get; set; }

        [Required, MaxLength(200)]
        public string Email { get; set; }

        [MaxLength(50)]
        public string Phone { get; set; }

        public string CVPath { get; set; }

        public string CoverLetterPath { get; set; }

        public DateTime SubmittedAt { get; set; }

        [MaxLength(50)]
        public string Status { get; set; }
    }
}