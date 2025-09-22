using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Threading.Tasks;
using TaskManagementSystem.BLL.IRepositories;
using TaskManagementSystem.BLL.Specification.ModelsSpecification.TaskSpecification;
using TaskManagementSystem.DAL.Models;
using TaskManagementSystem.PL.Helpers;
using TaskManagementSystem.PL.ViewModels;
using TaskModel = TaskManagementSystem.DAL.Models.Task;
using TaskModelStatus = TaskManagementSystem.DAL.Models.TaskStatus;
namespace TaskManagementSystem.PL.Controllers
{
    [Authorize]
    public class TaskController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper mapper;
        private readonly FileManager fileManager;

        public TaskController(IUnitOfWork unitOfWork, IMapper mapper, FileManager fileManager)
        {
            this.unitOfWork = unitOfWork;
            this.mapper = mapper;
            this.fileManager = fileManager;
        }
        [HttpGet]
        public async Task<IActionResult> Index(string SearchValue)
        {
            var taskSpecification = new TaskSpecification(SearchValue);
            var tasks = string.IsNullOrEmpty(SearchValue) ?
                await unitOfWork.Repository<TaskModel>().GetAllAsync() :
                await unitOfWork.Repository<TaskModel>().GetAllWithSpecificationAsync(taskSpecification);
            var tasksViewModel = mapper.Map<IEnumerable<TaskViewModel>>(tasks);
            return View(tasksViewModel);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(TaskViewModel taskVM)
        {
            if (!ModelState.IsValid)
                return View(taskVM);
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var coverUrl = await fileManager.UploadFile(taskVM.Cover);
            var task = mapper.Map<TaskModel>(taskVM);
            task.CoverUrl = coverUrl;
            task.UserId = userId;
            await unitOfWork.Repository<TaskModel>().AddAsync(task);
            var result = await unitOfWork.CompleteAsync();
            if (result > 0)
                return RedirectToAction(nameof(Index));
            else
            {
                ModelState.AddModelError("", "Something went wrong while saving the task.");
                return View(taskVM);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int?id)
        {
            if (id == null)
                return BadRequest();
            var task = await unitOfWork.Repository<TaskModel>().GetByIdAsync(id.Value);
            if (task == null)
                return NotFound();
            var taskVM = mapper.Map<TaskViewModel>(task);
            var taskStatus = Enum.GetNames(typeof(TaskModelStatus));
            ViewBag.Status = taskStatus;
            return View(taskVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit([FromRoute] int id , TaskViewModel taskVM)
        {
            var coverUrl = string.Empty;
            if (id != taskVM.Id)
                return BadRequest();
            if (ModelState.IsValid)
            {
                var task = await unitOfWork.Repository<TaskModel>().GetByIdAsync(id);
                var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (task == null)
                    return NotFound();
                if (taskVM.Cover != null)
                {
                    fileManager.DeleteFile(task.CoverUrl);
                    coverUrl = await fileManager.UploadFile(taskVM.Cover);
                }
                task.Title = taskVM.Title;
                task.Description = taskVM.Description;
                task.CreatedDate = taskVM.CreatedDate;
                task.Deadline = taskVM.Deadline;
                task.Status = (TaskModelStatus) Enum.Parse(typeof(TaskModelStatus), taskVM.Status);
                task.UserId = userId;
                task.CoverUrl = coverUrl;
                unitOfWork.Repository<TaskModel>().UpdateAsync(task);
                var result = await unitOfWork.CompleteAsync();
                if (result > 0)
                    return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError(string.Empty, "Some thing worng occured");
            return View(taskVM);
        }

        [HttpGet]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Show(int? id)
        {
            if (id == null)
                return BadRequest();
            var task = await unitOfWork.Repository<TaskModel>().GetByIdAsync(id.Value);
            if (task == null)
                return NotFound();
            var taskVM = mapper.Map<TaskViewModel>(task);
            return View(taskVM);
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return BadRequest();
            var task = await unitOfWork.Repository<TaskModel>().GetByIdAsync(id.Value);
            if (task == null)
                return NotFound();
            var taskVM = mapper.Map<TaskViewModel>(task);
            return View(taskVM);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int? id,TaskViewModel taskVM)
        {
            if (id != taskVM.Id)
                return BadRequest();
            var task = await unitOfWork.Repository<TaskModel>().GetByIdAsync(taskVM.Id);
            if (task == null)
                return NotFound();
            unitOfWork.Repository<TaskModel>().DeleteAsync(task);
            var result = await unitOfWork.CompleteAsync();
            if (result > 0)
                return RedirectToAction(nameof(Index));
            ModelState.AddModelError(string.Empty, "Some Wrong occured");
            return View(taskVM);
        }
    }
}
