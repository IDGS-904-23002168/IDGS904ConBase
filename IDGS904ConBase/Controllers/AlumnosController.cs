

using IDGS904ConBase.Models;
using System.Linq;
using System.Web.Mvc;

namespace IDGS904ConBase.Controllers
{
    public class AlumnosController : Controller
    {
        // GET: Alumnos
        public ActionResult Index()
        {
            using (var dbAlumno = new AlumnoContext())
            {
                return View(dbAlumno.Alumnos.ToList());
            }
        }

        // GET: Alumnos/Details/5
        public ActionResult Details(int id)
        {
            using (var dbAlumno = new AlumnoContext())
            {
                return View(
                    dbAlumno.Alumnos
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // GET: Alumnos/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Alumnos/Create
        [HttpPost]
        public ActionResult Create(Alumno alumno)
        {
            try
            {
                using (var dbAlumno = new AlumnoContext())
                {
                    dbAlumno.Alumnos.Add(alumno);
                    dbAlumno.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(alumno);
            }
        }

        // GET: Alumnos/Edit/5
        public ActionResult Edit(int id)
        {
            using (var dbAlumno = new AlumnoContext())
            {
                return View(
                    dbAlumno.Alumnos
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // POST: Alumnos/Edit/5
        [HttpPost]
        public ActionResult Edit(Alumno alumno)
        {
            try
            {
                using (var dbAlumno = new AlumnoContext())
                {
                    var alumnoEditar = dbAlumno.Alumnos
                        .Where(x => x.Id == alumno.Id)
                        .FirstOrDefault();

                    alumnoEditar.Nombre = alumno.Nombre;
                    alumnoEditar.Apaterno = alumno.Apaterno;
                    alumnoEditar.Amaterno = alumno.Amaterno;
                    alumnoEditar.Edad = alumno.Edad;

                    dbAlumno.SaveChanges();
                }

                return RedirectToAction("Index");
            }
            catch
            {
                return View(alumno);
            }
        }

        // GET: Alumnos/Delete/5
        public ActionResult Delete(int id)
        {
            using (var dbAlumno = new AlumnoContext())
            {
                return View(
                    dbAlumno.Alumnos
                    .Where(x => x.Id == id)
                    .FirstOrDefault()
                );
            }
        }

        // POST: Alumnos/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, Alumno alumno)
        {
            try
            {
                using (var dbAlumno = new AlumnoContext())
                {
                    var alumnoEliminar = dbAlumno.Alumnos
                        .Where(x => x.Id == id)
                        .FirstOrDefault();

                    dbAlumno.Alumnos.Remove(alumnoEliminar);
                    dbAlumno.SaveChanges();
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