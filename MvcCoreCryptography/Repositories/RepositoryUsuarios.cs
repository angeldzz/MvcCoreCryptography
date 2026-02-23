using Microsoft.EntityFrameworkCore;
using MvcCoreCryptography.Data;
using MvcCoreCryptography.Helpers;
using MvcCoreCryptography.Models;

namespace MvcCoreCryptography.Repositories
{
    public class RepositoryUsuarios
    {
        private UsuariosContext context;
        public RepositoryUsuarios(UsuariosContext context)
        {
            this.context = context;
        }
        public async Task<int> GetMaxIdUsuarioAsync() 
        {
            if (this.context.Usuario.Count() == 0)
            {
                return 1;
            }
            else
            {
                return await this.context.Usuario.MaxAsync(z => z.IdUsuario) + 1;
            }
        }
        public async Task RegisterUserAsync(string nombre, string email, string imagen, string password )
        {
            Usuario user = new Usuario();
            user.IdUsuario = await this.GetMaxIdUsuarioAsync();
            user.Nombre = nombre;
            user.Email = email;
            user.Imagen = imagen;
            //Cada usuario tendra un salt diferente
            user.Salt = HelperTools.GenerateSalt();
            user.Password = HelperCryptography.EncryptPassword(password, user.Salt);
            await this.context.Usuario.AddAsync(user);
            await this.context.SaveChangesAsync();
        }
        //NECESITAMOS UN METODO PARA VALIDAR AL USUARIO
        //MEDIANTE SU LOGIN Y USUARIO
        //PARA LA VALIDACION DE USUARIOS SIEMPRE DEBEMOS HACERLO
        //MEDIANTE CAMPOS UNIQUE: (email, username, nif...)
        public async Task<Usuario> LogInUserAsync(string email, string password)
        {
            //BUSCAMOS SI EXISTE EL REGISTRO POR SU CAMPO UNICO
            var consulta = from datos in this.context.Usuario
                           where datos.Email == email
                           select datos;
            Usuario user = await consulta.FirstOrDefaultAsync();
            if (user == null)
            {
                return null;
            }
            else
            {
                //Necesitamos el SALT DEL USUARIO
                string salt = user.Salt;
                //Ciframos el password con su SALT a nivel de byte[]
                byte[] temp = HelperCryptography.EncryptPassword(password, salt);
                //RECUPERAMOS LOS BYTES DEL PASSWORD DE LA BBDD
                byte[] passBytes = user.Password;
                bool response = HelperTools.CompareArrays(temp, passBytes);
                if (response == true)
                {
                    return user;
                }
                else
                {
                    return null;
                }
            }
        }
    }

}
