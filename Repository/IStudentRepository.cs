using Crud2Operation.Models;

namespace Crud2Operation.Repository
{
	public interface IStudentRepository
	{
		void CreateStudent(Student student);
		List<Student> GetAllStudents();

		Student GetStudent(int id);

		void UpdateStudent(Student student);

		void DeleteStudent(int id);
		Task DeleteMultipleStudentsAsync(List<int> studentIds);
	}
}
