using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using JuguetesApp.Models;

namespace JuguetesApp.Services
{
    public class JugueteService
    {
        private List<Juguete> juguetes = new()
        {
            new Juguete { Id = 1, Nombre = "Auto de Carrera", Descripcion = "Auto rojo a fricción", Precio = 1499.99M, Imagen = "images/juguetes/auto1.png" },
            new Juguete { Id = 2, Nombre = "Muñeca", Descripcion = "Muñeca de trapo suave", Precio = 2199.50M, Imagen = "images/juguetes/muneca.png" },
            new Juguete { Id = 3, Nombre = "Bloques de Construcción", Descripcion = "Set de 100 piezas coloridas", Precio = 3199.00M, Imagen = "images/juguetes/bloques.png" },
            new Juguete { Id = 4, Nombre = "Pelota", Descripcion = "Pelota de goma para niños", Precio = 999.90M, Imagen = "images/juguetes/pelota.png" },
            new Juguete { Id = 5, Nombre = "Puzzle Animales", Descripcion = "Rompecabezas de animales", Precio = 1799.00M, Imagen = "images/juguetes/puzzle.png" },
            new Juguete { Id = 6, Nombre = "Tren Eléctrico", Descripcion = "Tren con luces y sonido", Precio = 4599.99M, Imagen = "images/juguetes/tren.png" },
            new Juguete { Id = 7, Nombre = "Camión Volcador", Descripcion = "Camión plástico resistente", Precio = 1999.99M, Imagen = "images/juguetes/camion.png" },
            new Juguete { Id = 8, Nombre = "Robot Articulado", Descripcion = "Robot con brazos móviles", Precio = 3899.90M, Imagen = "images/juguetes/robot.png" },
            new Juguete { Id = 9, Nombre = "Kit de Cocina", Descripcion = "Mini cocina con accesorios", Precio = 2799.00M, Imagen = "images/juguetes/cocina.png" },
            new Juguete { Id = 10, Nombre = "Caballito Mecedor", Descripcion = "Caballito de madera pintado", Precio = 5999.00M, Imagen = "images/juguetes/caballito.png" }
        };

        public List<Juguete> GetAll()
        {
            return juguetes;
        }

        public Juguete? GetById(int id)
        {
            return juguetes.FirstOrDefault(j => j.Id == id);
        }

        public void Add(Juguete juguete)
        {
            juguete.Id = juguetes.Max(j => j.Id) + 1;
            juguetes.Add(juguete);
        }

        public void Update(Juguete juguete)
        {
            var existente = juguetes.FirstOrDefault(j => j.Id == juguete.Id);
            if (existente != null)
            {
                existente.Nombre = juguete.Nombre;
                existente.Descripcion = juguete.Descripcion;
                existente.Precio = juguete.Precio;
                existente.Imagen = juguete.Imagen;
            }
        }

        public void Delete(int id)
        {
            var juguete = juguetes.FirstOrDefault(j => j.Id == id);
            if (juguete != null)
                juguetes.Remove(juguete);
        }
    }
}
