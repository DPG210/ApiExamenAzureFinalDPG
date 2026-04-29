using ApiExamenAzureFinalDPG.Helpers;
using ApiExamenAzureFinalDPG.Models;
using ApiExamenAzureFinalDPG.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiExamenAzureFinalDPG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CubosController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperEmpleadoToken helper;
        public CubosController(RepositoryCubos repo, HelperEmpleadoToken helper)
        {
            this.repo = repo;
            this.helper = helper;
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> Cubos()
        {
            List<Cubo> cubos = await this.repo.GetCubosAsync();
            return Ok(cubos);
        }
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult> CubosBlob()
        {
            List<Cubo> cubos = await this.repo.GetCubosBlobAsyncSinSeguridad();
            return Ok(cubos);
        }
        [HttpGet]
        [Route("[action]/{id}")]
        public async Task<ActionResult> FindCubo(int idcubo)
        {
            Cubo cubo = await this.repo.FindCubosAsync(idcubo);
            return Ok(cubo);
        }
        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult> CreateUsuario(
            [FromForm] string nombre,
            [FromForm] string email,
            [FromForm] string password,
            IFormFile imagen)
        {
            if (imagen == null || imagen.Length == 0)
                return BadRequest("La imagen es obligatoria.");

            using Stream stream = imagen.OpenReadStream();
            string nombreImagen = imagen.FileName;

            await this.repo.CreateUsuarioAsync(nombre, email, password, nombreImagen, stream);
            return Ok();
        }
        [HttpGet]
        [Route("[action]/{marca}")]
        public async Task<ActionResult> FindCubosPorMarca(string marca)
        {
            List<Cubo> cubos = await this.repo.FindCubosMarcaAsync(marca);
            return Ok(cubos);
        }
        [Authorize]
        [HttpGet]
        [Route("[action]")]

        public ActionResult<UsuarioModel> PerfilUsuario()
        {
            UsuarioModel model = this.helper.GetUsuario();
            return model;
        }
        [Authorize]
        [HttpGet]
        [Route("[action]")]
        public async Task<ActionResult<UsuarioModel>> PerfilUsuarioBlob()
        {

            UsuarioModel model = this.helper.GetUsuario();
            var userblob = await this.repo.PerfilUsuarioBlobAsync(model.IdUsuario);
            return userblob;
        }
        [HttpPost]
        [Route("[action]")]
        [Authorize]
        public async Task<ActionResult> CreatePedido(int idcubo)
        {
            UsuarioModel model = this.helper.GetUsuario();
            await this.repo.CreatePedidoAsync(model.IdUsuario, idcubo);
            return Ok();
        }
        [HttpGet]
        [Route("[action]")]
        [Authorize]
        public async Task<ActionResult> GetPedidos()
        {
            UsuarioModel model = this.helper.GetUsuario();
            List<CompraCubos> compras = await this.repo.GetPedidosAsync(model.IdUsuario);
            return Ok(compras);
        }
    }
}
