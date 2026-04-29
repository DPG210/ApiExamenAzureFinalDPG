using ApiExamenAzureFinalDPG.Helpers;
using ApiExamenAzureFinalDPG.Models;
using ApiExamenAzureFinalDPG.Repositories;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;
using Newtonsoft.Json;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace ApiExamenAzureFinalDPG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private RepositoryCubos repo;
        private HelperActionOAuthService helper;
        public AuthController(RepositoryCubos repo
            , HelperActionOAuthService helper)
        {
            this.repo = repo;
            this.helper = helper;
        }

        [HttpPost]
        [Route("[action]")]
        public async Task<ActionResult>
            Login(LoginModel model)
        {
            Usuario user = await
               this.repo.LoginUsuario
               (model.Email, model.Password);
            if (user == null)
            {
                return Unauthorized();
            }
            else
            {
                //DEBEMOS CREAR UNAS CREDENCIALES CON NUESTRO 
                //TOKEN
                SigningCredentials credentials =
                    new SigningCredentials
                    (this.helper.GetKeyToken(),
                    SecurityAlgorithms.HmacSha256);

                //CREAMOS NUESTRO MODELO PARA ALMACENARLO EN 
                //EL TOKEN

                UsuarioModel modelUsuario = new UsuarioModel
                {
                    IdUsuario = user.IdUsuario,
                    Nombre = user.Nombre,
                    Email = user.Email,
                    Imagen = user.Imagen
                };


                string jsonUsuario =
                    JsonConvert.SerializeObject(modelUsuario);
                string jsonCypher =
                    HelperCryptography.CifrarString(jsonUsuario);

                //CREAMOS UN ARRAY DE CLAIMS PARA EL TOKEN
                //AQUI ALMACENAMOS EL ROLE DEL USUARIO
                Claim[] informacion = new[]
                {
                    new Claim("UserData", jsonCypher),

                };

                //EL TOKEN SE GENERA CON UNA CLASE Y DEBEMOS 
                //ALMACENAR LOS DATOS DE ISSUER, CREDENTIALS...
                JwtSecurityToken token =
                    new JwtSecurityToken(
                        claims: informacion,
                        issuer: this.helper.Issuer,
                        audience: this.helper.Audience,
                        signingCredentials: credentials,
                        expires: DateTime.UtcNow.AddMinutes(20),
                        notBefore: DateTime.UtcNow
                        );
                //POR ULTIMO, DEVOLVEMOS LA RESPUESTA AFIRMATIVA 
                //CON EL TOKEN
                return Ok(new
                {
                    response =
                    new JwtSecurityTokenHandler()
                    .WriteToken(token)
                });
            }
        }
    }
}
