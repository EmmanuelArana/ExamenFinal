using System;
using System.Collections.Generic;
using System.Text;
using AppCore.Proyectos;

namespace AppCore.Services
{
    public class ProyectosService
    {
        private List<Proyecto> lista;

        public ProyectosService()
        {
            lista = new List<Proyecto>();
            lista.Add(new Proyecto
            {
                Id = 1,
                Nombre = "Rediseño Web Corporativo"
            });
            lista.Add(new Proyecto
            {
                Id = 2,
                Nombre = "Migracion a la Nube"
            });
            lista.Add(new Proyecto
            {
                Id = 3,
                Nombre = "App Móvil de ventas"
            });
        }

        public async Task<List<Proyecto>> ObtenerTodos()
        {
            return lista;
        }

        public void AgregarProyecto(Proyecto proyecto)
        {
            lista.Add(proyecto);
        }

        public async Task ActualizarProyecto(Proyecto proyecto)
        {
            var proyectoExistente = lista.FirstOrDefault(p => p.Id == proyecto.Id);
            if (proyectoExistente != null)
            {
                proyectoExistente.Nombre = proyecto.Nombre;
            }
        }

        public async Task EliminarProyecto(int id)
        {
            var proyecto = lista.FirstOrDefault(p => p.Id == id);
            if (proyecto != null)
            {
                lista.Remove(proyecto);
            }
        }
    }
}