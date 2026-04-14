using Microsoft.AspNetCore.Mvc;
using Webcompiler.Repositories;
using Webcompiler.Models;

namespace Webcompiler.Controllers
{
    public class AdminController : Controller
    {
        private readonly IStudentsRepository _studentsRepository;
        private readonly IContainersRepository _containersRepository;
        private readonly ICodeRepository _codeRepository;

        public AdminController(IStudentsRepository studentsRepository, IContainersRepository containersRepository, ICodeRepository codeRepository)
        {
            _studentsRepository = studentsRepository;
            _containersRepository = containersRepository;
            _codeRepository = codeRepository;
        }

        public IActionResult Index()
        {
            var students = _studentsRepository.GetAllStudentsAsync();
            var containers = _containersRepository.GetAllContainersAsync();
            var code = _codeRepository.GetAllCodeExecutionDataAsync();

            var vm = new AdminModel
            {
                Student = students.Result,
                Container = containers.Result,
                Code = code.Result
            };

            return View("Index", vm);
        }
    }
}
