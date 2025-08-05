using System.ComponentModel.DataAnnotations;
namespace CodeFirst_Example.Models
{
    public class Fees
    {
        [Key]
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsPaid { get; set; }
        // Navigation property to link to the Student
        public int StudentId { get; set; }
    }
}
