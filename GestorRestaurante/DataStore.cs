using System.Collections.Generic;
using System.Linq;
using GestorRestaurante.Models;

namespace GestorRestaurante.Data
{
    public static class DataStore
    {
        private static int _catId = 1;
        private static int _platId = 1;

        public static List<Categoria> Categorias { get; } = new List<Categoria>();
        public static List<Platillo> Platillos { get; } = new List<Platillo>();

        static DataStore()
        {
            // Categorías iniciales
            AddCategoria(new Categoria { Nombre = "Entradas" });
            AddCategoria(new Categoria { Nombre = "Principales" });
            AddCategoria(new Categoria { Nombre = "Postres" });
            AddCategoria(new Categoria { Nombre = "Bebidas" });
        }

        public static Categoria AddCategoria(Categoria c)
        {
            c.Id = _catId++;
            Categorias.Add(c);
            return c;
        }

        public static void UpdateCategoria(Categoria c)
        {
            var ex = Categorias.FirstOrDefault(x => x.Id == c.Id);
            if (ex != null) ex.Nombre = c.Nombre;
        }

        public static void DeleteCategoria(int id)
        {
            var cat = Categorias.FirstOrDefault(c => c.Id == id);
            if (cat != null)
            {
                Platillos.RemoveAll(p => p.Categoria != null && p.Categoria.Id == id);
                Categorias.Remove(cat);
            }
        }

        public static Platillo AddPlatillo(Platillo p)
        {
            p.Id = _platId++;
            Platillos.Add(p);
            return p;
        }

        public static void UpdatePlatillo(Platillo p)
        {
            var ex = Platillos.FirstOrDefault(x => x.Id == p.Id);
            if (ex != null)
            {
                ex.Nombre = p.Nombre;
                ex.Categoria = p.Categoria;
                ex.Precio = p.Precio;
            }
        }

        public static void DeletePlatillo(int id)
        {
            Platillos.RemoveAll(p => p.Id == id);
        }

        public static List<Platillo> GetPlatillosByCategoria(int categoriaId)
        {
            return Platillos.Where(p => p.Categoria != null && p.Categoria.Id == categoriaId).ToList();
        }
    }
}
