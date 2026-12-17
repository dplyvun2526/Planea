using ProyectoDeskstop.API;

namespace ProyectoDeskstop.Modelos
{
    public class Tarea
    {
        public int Id;
        public int IdProyecto;
        public ApiTarea Original; // datos tal cual vienen de la API (para poder actualizarla)
        public string Titulo;
        public string Proyecto;
        public string Responsable;
        public string Estado;
        public string Prioridad;
        public string Fecha;
    }
}
