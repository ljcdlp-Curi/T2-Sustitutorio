using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POOII_ES_CURIDELAPEÑA.Data;
using POOII_ES_CURIDELAPEÑA.Models;
using POOII_ES_CURIDELAPEÑA.Repository;

namespace POOII_ES_CURIDELAPEÑA.Controllers
{
    public class ProductoController : Controller
    {
        private readonly AppDbContext _context;
        private readonly string _connectionString;

        public ProductoController(AppDbContext context)
        {
            _context = context;
            _connectionString = _context.Database.GetDbConnection().ConnectionString;
        }

        [HttpGet]
        public async Task<IActionResult> Index(int page = 1, int pageSize = 6)
        {
            var repo = new ProductoRepository(_connectionString);

            var (items, total) = await repo.ListarProductosPaginadosAsync(page, pageSize);

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalRegistros = total;
            ViewBag.TotalPaginas = (int)Math.Ceiling(((double)total / pageSize));

            return View(items);
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            var repo = new ProductoRepository(_connectionString);
            var categorias = await repo.ListarCategoriasAsync();

            ViewBag.Categorias = categorias;
            return View(new Producto());
        }

        [HttpPost]
        //[ValidateAntiForgeryToken]  
        public async Task<IActionResult> Create(Producto producto)
        {
            var repo = new ProductoRepository(_connectionString);
            var categorias = await repo.ListarCategoriasAsync();

            ViewBag.Categorias = categorias;
            if (ModelState.IsValid)
            {
                var (resultado, mensaje) = await repo.AgregarProductoAsync(producto);

                if (resultado == "OK")
                {
                    ViewBag.Mensaje = mensaje;
                    ViewBag.TipoMensaje = "success";
                    ModelState.Clear();
                    return View(new Producto());
                }
                else
                {
                    ViewBag.Mensaje = mensaje;
                    ViewBag.TipoMensaje = "danger";
                }
            }
            return View(producto);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var repo = new ProductoRepository(_connectionString);
            var producto = await repo.ObtenerProductoPorIdAsync(id.Value);

            if (producto == null) return NotFound();

            var categorias = await repo.ListarCategoriasAsync();
            ViewBag.Categorias = categorias;

            return View(producto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Producto producto)
        {
            if (id != producto.IdProducto) return NotFound();

            var repo = new ProductoRepository(_connectionString);
            var categorias = await repo.ListarCategoriasAsync();
            ViewBag.Categorias = categorias;

            if (ModelState.IsValid)
            {
                var (resultado, mensaje) = await repo.ActualizarProductoAsync(producto);

                ViewBag.Mensaje = mensaje;
                ViewBag.TipoMensaje = resultado == "OK" ? "success" : "danger";

                if (resultado == "OK")
                {
                    //Recargar producto actualizado
                    producto = await repo.ObtenerProductoPorIdAsync(id);
                }
            }
            return View(producto);
        }


        [HttpPost]
        //[ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var repo = new ProductoRepository(_connectionString);

            var (resultado, mensaje) = await repo.EliminarProductoAsync(id);

            TempData["Mensaje"] = mensaje;
            TempData["TipoMensaje"] = resultado == "OK" ? "success" : "danger";

            return RedirectToAction(nameof(Index));
        }


    }
}
