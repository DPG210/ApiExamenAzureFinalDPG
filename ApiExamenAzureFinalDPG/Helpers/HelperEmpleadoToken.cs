using ApiExamenAzureFinalDPG.Models;
using Newtonsoft.Json;
using System.Security.Claims;

namespace ApiExamenAzureFinalDPG.Helpers
{
    public class HelperEmpleadoToken
    {
        private IHttpContextAccessor contextAccessor;

        public HelperEmpleadoToken(IHttpContextAccessor contextAccessor)
        {
            this.contextAccessor = contextAccessor;
        }

        public UsuarioModel GetUsuario()
        {
            Claim claim =
                this.contextAccessor.HttpContext.User
                .FindFirst(z => z.Type == "UserData");
            string json = claim.Value;
            string jsonUsuario =
                HelperCryptography.DescifrarString(json);
            UsuarioModel model = JsonConvert
                .DeserializeObject<UsuarioModel>(jsonUsuario);
            return model;
        }
    }
}
