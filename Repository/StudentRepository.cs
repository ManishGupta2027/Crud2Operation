using Crud2Operation.Data;
using Crud2Operation.Models;
using Microsoft.EntityFrameworkCore;

namespace Crud2Operation.Repository
{
	public class StudentRepository : IStudentRepository
	{
		private readonly ApplicationDbContext _dbContext;

		public StudentRepository(ApplicationDbContext dbContext) {
			_dbContext = dbContext;
		}
		public void CreateStudent(Student student)
		{
			_dbContext.Students.Add(student);
			_dbContext.SaveChanges();
		}
		public List<Student> GetAllStudents() 
		{ 
		return _dbContext.Students.ToList();
		}

		public Student GetStudent(int id)
		{
			var studentDetails = _dbContext.Students.Find(id);
			return studentDetails;
		}

		public void UpdateStudent(Student student) { 
			_dbContext.Students.Update(student);
			_dbContext.SaveChanges();
		}

		public void DeleteStudent(int id) 
		{
			Student? student = _dbContext.Students.Find(id);
			if (student != null)
			{
				_dbContext.Students.Remove(student);
				_dbContext.SaveChanges();
			}
		}

		public async Task DeleteMultipleStudentsAsync(List<int> studentIds)
		{
			var students = await _dbContext.Students
				.Where(s => studentIds.Contains(s.Id))
				.ToListAsync();

			if (students.Any())
			{
				_dbContext.Students.RemoveRange(students);
				await _dbContext.SaveChangesAsync();
			}
		}
	}

}
