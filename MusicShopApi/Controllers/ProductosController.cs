using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicShopApi.Models;

namespace MusicShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly DbmusicShopContext _baseDatos;

        public ProductosController(DbmusicShopContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        [HttpGet]
        [Route("ListaProducto")]
        public async Task<IActionResult> Lista()
        {
            var productos = await _baseDatos.Productos
                .Include(p => p.IdCategoriaNavigation)
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet]
        [Route("BuscarProducto/{nombre}")]
        public async Task<IActionResult> Buscar(string nombre)
        {
            var productos = await _baseDatos.Productos
                .Include(p => p.IdCategoriaNavigation)
                .Where(p => p.Nombre.Contains(nombre))
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet]
        [Route("ProductoPorCategoria/{idCategoria:int}")]
        public async Task<IActionResult> ProductoPorCategoria(int idCategoria)
        {
            var productos = await _baseDatos.Productos
                .Include(p => p.IdCategoriaNavigation)
                .Where(p => p.IdCategoria == idCategoria)
                .ToListAsync();

            return Ok(productos);
        }

        [HttpPost]
        [Route("AgregarProducto")]
        public async Task<IActionResult> Agregar([FromBody] Producto request)
        {
            await _baseDatos.Productos.AddAsync(request);
            await _baseDatos.SaveChangesAsync();
            return Ok(request);
        }

        [HttpPut]
        [Route("ModificarProducto")]
        public async Task<IActionResult> Modificar([FromBody] Producto request)
        {
            var producto = await _baseDatos.Productos.FindAsync(request.IdProducto);

            if (producto == null)
            {
                return BadRequest("No existe el producto con id " + request.IdProducto);
            }

            producto.Nombre = request.Nombre;
            producto.Descripcion = request.Descripcion;
            producto.Precio = request.Precio;
            producto.Imagen = request.Imagen;
            producto.IdCategoria = request.IdCategoria;

            await _baseDatos.SaveChangesAsync();

            return Ok();
        }

        [HttpDelete]
        [Route("EliminarProducto/{id:int}")]
        public async Task<IActionResult> Eliminar(int id)
        {
            var producto = await _baseDatos.Productos.FindAsync(id);

            if (producto == null)
            {
                return BadRequest("No existe el producto con id " + id);
            }

            _baseDatos.Productos.Remove(producto);
            await _baseDatos.SaveChangesAsync();

            return Ok();
        }
    }
}