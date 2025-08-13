using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JuguetesApp.Models;

namespace JuguetesApp.Services
{
    public class UsuarioService
    {
        private List<Usuario> usuarios = new()
        {
            new Usuario { Id = 1, Nombre = "Ana", Email = "ana@email.com", Clave = "1234", Imagen = "images/usuarios/ana.png" },
            new Usuario { Id = 2, Nombre = "Luis", Email = "luis@email.com", Clave = "abcd", Imagen = "images/usuarios/luis.png" },
            new Usuario { Id = 3, Nombre = "Carlos", Email = "carlos@email.com", Clave = "pass", Imagen = "images/usuarios/carlos.png" }
        };

        public List<Usuario> GetAll()
        {
            return usuarios;
        }

        public Usuario? GetByEmail(string email)
        {
            return usuarios.FirstOrDefault(u => u.Email == email);
        }

        public bool ValidarLogin(string email, string clave)
        {
            return usuarios.Any(u => u.Email == email && u.Clave == clave);
        }

        public void Add(Usuario usuario)
        {
            usuario.Id = usuarios.Max(u => u.Id) + 1;
            usuarios.Add(usuario);
        }

        public void Update(Usuario usuario)
        {
            var existente = usuarios.FirstOrDefault(u => u.Id == usuario.Id);
            if (existente != null)
            {
                existente.Nombre = usuario.Nombre;
                existente.Email = usuario.Email;
                existente.Clave = usuario.Clave;
                existente.Imagen = usuario.Imagen;
            }
        }

        public void Delete(int id)
        {
            var usuario = usuarios.FirstOrDefault(u => u.Id == id);
            if (usuario != null)
                usuarios.Remove(usuario);
        }
    }
}
