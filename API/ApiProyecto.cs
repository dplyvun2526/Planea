using System;

namespace ProyectoDeskstop.API
{
    public class ApiProyecto
    {
        public int IdProject { get; set; }
        public string NameProject { get; set; }
        public string DescriptionProject { get; set; }
        public DateTime DateStartProject { get; set; }
        public DateTime DateSubmit { get; set; }
    }
}
