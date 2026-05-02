using System.ComponentModel.DataAnnotations;

namespace demo_back.Model
{
    public class Student
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string FullName { get; set; }

        [Required]
        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        [MaxLength(10)]
        public string Gender { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MaxLength(10)]
        public string MobileNumber { get; set; }

        public string City { get; set; }

        public string Hobby { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.Now;
    }

    public class CreateStudentDto
    {
        [Required]
        [MinLength(3)]
        public string FullName { get; set; }

        [Required]
        [Range(1, 120)]
        public int Age { get; set; }

        [Required]
        public string Gender { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string MobileNumber { get; set; }

        public string City { get; set; }

        public string Hobby { get; set; }
    }


    public class UpdateStudentDto
    {
        [Required]
        public int Id { get; set; }

        [Required]
        public string FullName { get; set; }

        [Range(1, 120)]
        public int Age { get; set; }

        public string Gender { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        public string MobileNumber { get; set; }

        public string City { get; set; }

        public string Hobby { get; set; }
    }

    public class StudentDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = "";
        public int Age { get; set; }
        public string Email { get; set; } = "";
        public string Gender { get; set; } = "";
        public string MobileNumber { get; set; } = "";
        public string City { get; set; } = "";
        public string Hobby { get; set; } = "";
    }
}
    


