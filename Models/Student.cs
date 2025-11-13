using System.ComponentModel.DataAnnotations;

namespace Crud2Operation.Models
{
	public class Student
	{
		public int Id { get; set; }

		[Required,MaxLength(100),MinLength(3)]
		public string Name { get; set; }
		[Required]
		public int RollNumber { get; set; }
		[Required]
		public string Course { get; set; }
		[Required]
		public string MobileNumber { get; set; }
	}
}
