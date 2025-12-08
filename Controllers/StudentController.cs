using Crud2Operation.Data;
using Crud2Operation.Models;
using Crud2Operation.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Crud2Operation.Controllers
{
	public class StudentController : Controller
	{
		private readonly IStudentRepository _studentRepository;
		private readonly ILogger<HomeController> _logger;


		public StudentController(IStudentRepository studentRepository, ILogger<HomeController> logger)
		{
			_studentRepository = studentRepository;
			_logger = logger;
		}

		// GET: StudentController
		public ActionResult Index()
		{
			_logger.LogInformation("Get Student List");
			List<Student> students = _studentRepository.GetAllStudents();
			return View(students);
		}

		// GET: StudentController/Details/5
		public ActionResult Details(int id)
		{
			Student student = _studentRepository.GetStudent(id);
			return View(student);
		}

		// GET: StudentController/Create
		public ActionResult Create()
		{
			return View();
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		//IFormCollection collection
		[HttpPost]

		public ActionResult Create(Student student)
		{
			try
			{
				_studentRepository.CreateStudent(student);
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: StudentController/Edit/5
		public ActionResult Edit(int id)
		{
			Student student = _studentRepository.GetStudent(id);
			return View(student);
		}

		// POST: StudentController/Edit/5
		[HttpPost]
		public ActionResult Edit(Student student)
		{
			try
			{
				_studentRepository.UpdateStudent(student);
				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		// GET: StudentController/Delete/5
		public ActionResult Delete(int id)
		{
			return View();
		}

		// POST: StudentController/Delete/5
		[HttpPost]
		[ValidateAntiForgeryToken]
		public ActionResult Delete(int id, IFormCollection collection)
		{
			try
			{
				_studentRepository.DeleteStudent(id);

				return RedirectToAction(nameof(Index));
			}
			catch
			{
				return View();
			}
		}

		[HttpPost]
		[ValidateAntiForgeryToken]
		public async Task<IActionResult> DeleteMultiple(List<int> studentIds)
		{
			if (studentIds == null || !studentIds.Any())
			{
				TempData["Error"] = "Please select at least one student to delete.";
				return RedirectToAction(nameof(Index));
			}

			try
			{
				await _studentRepository.DeleteMultipleStudentsAsync(studentIds);
				TempData["Success"] = $"{studentIds.Count} student(s) deleted successfully.";
			}
			catch (Exception ex)
			{
				TempData["Error"] = $"Error deleting students: {ex.Message}";
			}

			return RedirectToAction(nameof(Index));
		}

	}
}
