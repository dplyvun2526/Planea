using System;

namespace ProyectoDeskstop.API
{
    public class ApiTarea
    {
        public int IdTask { get; set; }
        public string Title { get; set; }
        public string DescriptionTask { get; set; }
        public int Priority { get; set; }
        public DateTime StateDate { get; set; }
        public DateTime DueDate { get; set; }
        public int IdProject { get; set; }
        public int IdState { get; set; }
        public decimal? EstimatedHours { get; set; }
    }
}
