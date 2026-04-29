using ApiExamenAzureFinalDPG.Data;
using ApiExamenAzureFinalDPG.Models;
using ApiExamenAzureFinalDPG.Services;
using Microsoft.EntityFrameworkCore;

namespace ApiExamenAzureFinalDPG.Repositories
{
    public class RepositoryCubos
    {
        private CubosContext context;
        private ServiceStorageBlobs service;
        public RepositoryCubos(CubosContext context, ServiceStorageBlobs service)
        {
            this.context = context;
            this.service = service;
        }
        public async Task<List<Cubo>> GetCubosAsync()
        {
            return await this.context.Cubos.ToListAsync();
        }
        public async Task<Cubo> FindCubosAsync(int idCubo)
        {
            return await this.context.Cubos.Where(z => z.IdCubo == idCubo).FirstOrDefaultAsync();
        }
        public async Task<List<Cubo>> FindCubosMarcaAsync(string marca)
        {
            return await this.context.Cubos.Where(z => z.Marca == marca).ToListAsync();
        }
        public async Task<int> GetMaxIdUsuarioAsync()
        {
            if (this.context.Usuarios.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuarios.MaxAsync(z => z.IdUsuario) + 1;
            }
        }
        public async Task CreateUsuarioAsync(string nombre, string email, string password, string imagenNombre, Stream imagenStream)
        {
            // Subir imagen al blob container en carpeta USUARIOS/
            string blobName = $"USUARIOS/{imagenNombre}";
            await this.service.UploadBlobAsync("usuarios", blobName, imagenStream);

            Usuario user = new Usuario
            {
                IdUsuario = await this.GetMaxIdUsuarioAsync(),
                Nombre = nombre,
                Email = email,
                Password = password,
                Imagen = imagenNombre  // Solo el nombre, sin ruta
            };
            await this.context.Usuarios.AddAsync(user);
            await this.context.SaveChangesAsync();
        }
        public async Task<Usuario> LoginUsuario(string email, string pass)
        {
            return await this.context.Usuarios.Where(z => z.Email == email && z.Password == pass).FirstOrDefaultAsync();
        }
        public async Task<UsuarioModel> GetPerfilAsync(int idUsuario)
        {
            Usuario user = await this.context.Usuarios.Where(z => z.IdUsuario == idUsuario).FirstOrDefaultAsync();
            UsuarioModel model = new UsuarioModel
            {
                IdUsuario = user.IdUsuario,
                Nombre = user.Nombre,
                Email = user.Email,
                Imagen = user.Imagen
            };
            return model;
        }
        public async Task<List<CompraCubos>> GetPedidosAsync(int idUsuario)
        {
            return await this.context.CompraCubos.Where(z => z.IdUsuario == idUsuario).ToListAsync();
        }
        public async Task<int> GetMaxIdPedidoAsync()
        {
            if (this.context.CompraCubos.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.CompraCubos.MaxAsync(z => z.IdPedido) + 1;
            }

        }
        public async Task CreatePedidoAsync(int idUsuario, int idCubo)
        {
            Cubo cubo = await this.context.Cubos.Where(z => z.IdCubo == idCubo).FirstOrDefaultAsync();
            DateTime fechaActual = DateTime.Now;
            CompraCubos compra = new CompraCubos();
            compra.IdPedido = await this.GetMaxIdPedidoAsync();
            compra.IdCubo = idCubo;
            compra.IdUsuario = idUsuario;
            compra.FechaPedido = fechaActual;
            this.context.CompraCubos.Add(compra);
            await this.context.SaveChangesAsync();
        }
        public async Task<UsuarioModel> PerfilUsuarioBlobAsync(int id)
        {
            Usuario usuario = await this.context.Usuarios.Where(x => x.IdUsuario == id).FirstOrDefaultAsync();

            UsuarioModel model = new UsuarioModel
            {
                IdUsuario = usuario.IdUsuario,
                Nombre = usuario.Nombre,
                Email = usuario.Email,
                Imagen = usuario.Imagen,

            };

            if (!string.IsNullOrEmpty(usuario.Imagen))
            {
                if (!usuario.Imagen.StartsWith("http"))
                {
                    string imagePath = usuario.Imagen;
                    if (!imagePath.StartsWith("USUARIOS/"))
                    {
                        imagePath = $"USUARIOS/{imagePath}";
                    }

                    model.Imagen = this.service.GetBlobUrl("usuarios", imagePath);
                }
                else
                {
                    model.Imagen = usuario.Imagen;
                }
            }

            return model;
        }
        public async Task<List<Cubo>> GetCubosBlobAsyncSinSeguridad()
        {
            List<Cubo> cubos = await this.context.Cubos.ToListAsync();
            string containerUrl = this.service.GetContainerUrl("cubos");
            foreach (Cubo cubo in cubos)
            {
                if (!string.IsNullOrWhiteSpace(cubo.Imagen) && !cubo.Imagen.StartsWith("http"))
                {
                    string imagePath = cubo.Imagen;
                    if (!imagePath.StartsWith("CUBOS/"))
                    {
                        imagePath = $"CUBOS/{imagePath}";
                    }

                    cubo.Imagen = containerUrl + "/" + imagePath;
                }
            }

            return cubos;
        }

    }
}
