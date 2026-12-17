using System;

namespace ProyectoDeskstop.Modelos
{
    public class Proyecto
    {
        public int Id;
        public string Nombre;
        public string Descripcion;
        public string Responsable;
        public string Inicial;
        public string Estado;
        public string Entrega;
        public int Completadas;
        public int Total;

        public int Progreso
        {
            get { return Total == 0 ? 0 : (int)Math.Round(100.0 * Completadas / Total); }
        }
    }
}
