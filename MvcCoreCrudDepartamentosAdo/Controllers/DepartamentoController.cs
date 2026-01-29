using Microsoft.AspNetCore.Mvc;
using MvcCoreCrudDepartamentosAdo.Models;
using MvcCoreCrudDepartamentosAdo.Repositories;

namespace MvcCoreCrudDepartamentosAdo.Controllers
{
    public class DepartamentosController : Controller
    {
        private RepositoryDepartamentos repo;

        public DepartamentosController(RepositoryDepartamentos repo)
        {
            this.repo = repo;
        }

        // GET
        public IActionResult Index()
        {
            return View(this.repo.GetDepartamentos());
        }

        // DETAILS
        public IActionResult Details(int id)
        {
            return View(this.repo.FindDepartamento(id));
        }

        // CREATE
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Departamento dept)
        {
            this.repo.InsertDepartamento(dept);
            return RedirectToAction("Index");
        }

        // EDIT
        public IActionResult Edit(int id)
        {
            return View(this.repo.FindDepartamento(id));
        }

        [HttpPost]
        public IActionResult Edit(Departamento dept)
        {
            this.repo.UpdateDepartamento(dept);
            return RedirectToAction("Index");
        }

        // DELETE
        public IActionResult Delete(int id)
        {
            return View(this.repo.FindDepartamento(id));
        }

        [HttpPost]
        public IActionResult Delete(Departamento dept)
        {
            this.repo.DeleteDepartamento(dept.IdDepartamento);
            return RedirectToAction("Index");
        }
    }
}
