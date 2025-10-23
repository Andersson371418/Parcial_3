using System.Linq;
using System.Net;
using System.Web.Mvc;
using ControlEventosMVC_2948012023.Data;
using ControlEventosMVC_2948012023.Models;

namespace ControlEventosMVC_2948012023.Controllers
{
    public class EventosController : Controller
    {
        private readonly ApplicationDbContext db = new ApplicationDbContext();

        public ActionResult Index(string buscaNombre)
        {
            var eventos = db.Eventos.AsQueryable();
            if (!string.IsNullOrWhiteSpace(buscaNombre))
            {
                eventos = eventos.Where(e => e.Nombre.Contains(buscaNombre));
                ViewBag.Filtro = buscaNombre;
            }
            var lista = eventos.OrderBy(e => e.Fecha).ToList();
            return View(lista);
        }

        public ActionResult Details(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var evento = db.Eventos.Find(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Evento evento)
        {
            if (ModelState.IsValid)
            {
                var existente = db.Eventos.Find(evento.Carne);
                if (existente != null)
                {
                    ModelState.AddModelError("Carne", "Ya existe un registro con ese carné.");
                    return View(evento);
                }
                db.Eventos.Add(evento);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(evento);
        }

        public ActionResult Edit(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var evento = db.Eventos.Find(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Evento evento)
        {
            if (ModelState.IsValid)
            {
                var original = db.Eventos.Find(evento.Carne);
                if (original == null) return HttpNotFound();
                original.Nombre = evento.Nombre;
                original.Fecha = evento.Fecha;
                original.Lugar = evento.Lugar;
                original.Email = evento.Email;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(evento);
        }

        public ActionResult Delete(string id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            var evento = db.Eventos.Find(id);
            if (evento == null) return HttpNotFound();
            return View(evento);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(string id)
        {
            var evento = db.Eventos.Find(id);
            if (evento == null) return HttpNotFound();
            db.Eventos.Remove(evento);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}
