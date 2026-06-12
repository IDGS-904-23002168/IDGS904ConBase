
using IDGS904ConBase.Models;
using System.Linq;
using System.Web.Mvc;

namespace IDGS904ConBase.Controllers
{
    public class MaestrosController : Controller
    {
        // GET: Maestros
        public ActionResult Index()
        {
            using (var dbMaestro = new AlumnoContext())
            {
                return View(dbMaestro.Maestros.ToList());
            }
        }

        // GET: Maestros/Details/5
        public ActionResult Details(int id)
        {
            using (var dbMaestro = new AlumnoContext())
            {
                return View(
                    dbMaestro.Maestros
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // GET: Maestros/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Maestros/Create
        [HttpPost]
        public ActionResult Create(Maestro Maestro)
        {
            try
            {
                using (var dbMaestro = new AlumnoContext())
                {
                    dbMaestro.Maestros.Add(Maestro);
                    dbMaestro.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(Maestro);
            }
        }

        // GET: Maestros/Edit/5
        public ActionResult Edit(int id)
        {
            using (var dbMaestro = new AlumnoContext())
            {
                return View(
                    dbMaestro.Maestros
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // POST: Maestros/Edit/5
        [HttpPost]
        public ActionResult Edit(Maestro Maestro)
        {
            try
            {
                using (var dbMaestro = new AlumnoContext())
                {
                    var MaestroEditar = dbMaestro.Maestros
                        .Where(x => x.Id == Maestro.Id)
                        .FirstOrDefault();

                    MaestroEditar.Nombre = Maestro.Nombre;
                    MaestroEditar.Apaterno = Maestro.Apaterno;
                    MaestroEditar.Amaterno = Maestro.Amaterno;
                    MaestroEditar.Edad = Maestro.Edad;

                    dbMaestro.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(Maestro);
            }
        }

        // GET: Maestros/Delete/5
        public ActionResult Delete(int id)
        {
            using (var dbMaestro = new AlumnoContext())
            {
                return View(
                    dbMaestro.Maestros
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // POST: Maestros/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, Maestro Maestro)
        {
            try
            {
                using (var dbMaestro = new AlumnoContext())
                {
                    var MaestroEliminar = dbMaestro.Maestros
                        .Where(x => x.Id == id)
                        .FirstOrDefault();

                    dbMaestro.Maestros.Remove(MaestroEliminar);
                    dbMaestro.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}