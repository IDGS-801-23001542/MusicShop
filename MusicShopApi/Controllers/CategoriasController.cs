using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MusicShopApi.Models;

namespace MusicShopApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriasController : ControllerBase
    {
        private readonly DbmusicShopContext _baseDatos;

        public CategoriasController(DbmusicShopContext baseDatos)
        {
            _baseDatos = baseDatos;
        }

        [HttpGet]
        [Route("ListaCategoria")]
        public async Task<IActionResult> Lista()
        {
            var categorias = await _baseDatos.Categoria.ToListAsync();
            return Ok(categorias);
        }
    }
}