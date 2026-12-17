using ProyectoDeskstop.API;
using ProyectoDeskstop.Modelos;
using System;
using System.Collections.Generic;
using System.Linq;

namespace ProyectoDeskstop.Servicios
{
    // Carga los datos de la API y los convierte a los modelos que usa la interfaz (Datos.Proyectos / Datos.Tareas).
    public static class Servicio
    {
        // Ids de estado de la BD por nombre de estado de la interfaz.
        public static Dictionary<string, int> IdEstado = new Dictionary<string, int>();
        public static int IdUsuario;
        public static List<ApiUsuario> Usuarios = new List<ApiUsuario>();

        // ASUNCIÓN: 1 = Baja, 2 = Media, 3 = Alta. Confirmar con el equipo de la API.
        public static string PrioridadTexto(int p) { return p >= 3 ? "Alta" : (p == 2 ? "Media" : "Baja"); }
        public static int PrioridadNumero(string t) { return t == "Alta" ? 3 : (t == "Media" ? 2 : 1); }

        private static string NormalizarEstado(string nombre)
        {
            string n = (nombre ?? "").ToLowerInvariant();
            if (n.Contains("pend") || n.Contains("todo") || n.Contains("por hacer")) return "Pendiente";
            if (n.Contains("prog") || n.Contains("curso")) return "En progreso";
            if (n.Contains("bloq") || n.Contains("block")) return "Bloqueada";
            if (n.Contains("fin") || n.Contains("compl") || n.Contains("hecha") || n.Contains("done") || n.Contains("cerr")) return "Finalizada";
            return nombre;
        }

        private static string Fecha(DateTime f)
        {
            if (f.Date == DateTime.Today) return "Hoy";
            return f.ToString("d MMM", Idiomas.Cultura());
        }

        public static void Cargar()
        {
            List<ApiProyecto> proyectos = Api.Lista<ApiProyecto>("api/Projects");
            List<ApiTarea> tareas = Api.Lista<ApiTarea>("api/Tasks");
            List<ApiEstado> estados = Api.Lista<ApiEstado>("api/StateTasks");
            List<ApiUsuario> usuarios = Api.Lista<ApiUsuario>("api/Users");
            List<ApiAsignacion> asignaciones = Api.Lista<ApiAsignacion>("api/TaskAssignments");

            // El administrador ve todos los proyectos. Un usuario ve los proyectos de los que es miembro
            // y aquellos en los que tiene alguna tarea asignada, siempre con todas sus tareas.
            HashSet<int> misProyectos = new HashSet<int>(Api.Lista<ApiProyecto>("api/Projects/user/" + IdUsuario).Select(p => p.IdProject));
            HashSet<int> misTareas = new HashSet<int>(asignaciones.Where(a => a.IdUser == IdUsuario).Select(a => a.IdTask));
            misProyectos.UnionWith(tareas.Where(t => misTareas.Contains(t.IdTask)).Select(t => t.IdProject));
            proyectos = proyectos.Where(p => misProyectos.Contains(p.IdProject)).ToList();
            tareas = tareas.Where(t => misProyectos.Contains(t.IdProject)).ToList();

            Usuarios = usuarios;
            IdEstado = new Dictionary<string, int>();
            Dictionary<int, string> nombreEstado = new Dictionary<int, string>();
            foreach (ApiEstado e in estados)
            {
                string n = NormalizarEstado(e.NameState);
                nombreEstado[e.IdState] = n;
                if (!IdEstado.ContainsKey(n)) IdEstado[n] = e.IdState;
            }

            Dictionary<int, string> nombreUsuario = usuarios.ToDictionary(u => u.IdUser, u => (u.NameUser + " " + u.LastnameUser).Trim());
            Func<int, string> usuario = id => nombreUsuario.ContainsKey(id) ? nombreUsuario[id] : "—";

            List<Tarea> listaTareas = new List<Tarea>();
            foreach (ApiTarea t in tareas.OrderBy(x => x.DueDate))
            {
                ApiProyecto p = proyectos.FirstOrDefault(x => x.IdProject == t.IdProject);
                ApiAsignacion a = asignaciones.FirstOrDefault(x => x.IdTask == t.IdTask);
                listaTareas.Add(new Tarea
                {
                    Id = t.IdTask,
                    IdProyecto = t.IdProject,
                    Original = t,
                    Titulo = t.Title,
                    Proyecto = p != null ? p.NameProject : "—",
                    Responsable = a != null ? usuario(a.IdUser) : "—",
                    Estado = nombreEstado.ContainsKey(t.IdState) ? nombreEstado[t.IdState] : "Pendiente",
                    Prioridad = PrioridadTexto(t.Priority),
                    Fecha = Fecha(t.DueDate)
                });
            }

            List<Proyecto> listaProyectos = new List<Proyecto>();
            foreach (ApiProyecto p in proyectos)
            {
                List<Tarea> deP = listaTareas.Where(t => t.IdProyecto == p.IdProject).ToList();
                int total = deP.Count;
                int fin = deP.Count(t => t.Estado == "Finalizada");
                int enProg = deP.Count(t => t.Estado == "En progreso");

                // Responsable: el primer usuario con una tarea asignada en el proyecto.
                string responsable = deP.Select(t => t.Responsable).FirstOrDefault(r => r != "—") ?? "—";

                // La API no guarda un estado de proyecto: se deduce del avance de sus tareas.
                string estado = total > 0 && fin == total ? "En revisión" : (fin > 0 || enProg > 0 ? "En progreso" : "Planificado");

                listaProyectos.Add(new Proyecto
                {
                    Id = p.IdProject,
                    Nombre = p.NameProject,
                    Descripcion = p.DescriptionProject,
                    Responsable = responsable,
                    Inicial = string.IsNullOrEmpty(p.NameProject) ? "?" : p.NameProject.Substring(0, 1).ToUpper(),
                    Estado = estado,
                    Entrega = Fecha(p.DateSubmit),
                    Completadas = fin,
                    Total = total
                });
            }

            Datos.Proyectos = listaProyectos;
            Datos.Tareas = listaTareas;
        }

        // Login: la API (POST api/Users/login) comprueba el correo y la contraseña y devuelve el usuario con su rol.
        // Lanza ApiException con "Correo o contraseña incorrectos." si no coinciden.
        public static bool IniciarSesion(string email, string contrasena)
        {
            ApiUsuario u = Api.Enviar<ApiUsuario>("api/Users/login", new { MailUser = email.Trim(), PasswordUser = contrasena });
            if (u == null) return false;
            IdUsuario = u.IdUser;
            Datos.Nombre = (u.NameUser + " " + u.LastnameUser).Trim();
            Datos.Email = u.MailUser;
            Datos.Rol = u.NameRoles == "Administrador" ? "Administrador" : "Usuario";
            return true;
        }

        public static void Registrar(string nombre, string apellidos, string email, string contrasena)
        {
            if (Api.Lista<ApiUsuario>("api/Users").Any(u => string.Equals(u.MailUser, email, StringComparison.OrdinalIgnoreCase)))
            {
                throw new ApiException("Ya existe un usuario con ese correo.");
            }
            // La API guarda solo el hash de la contraseña.
            Api.Crear("api/Users", new { NameUser = nombre, LastnameUser = apellidos, MailUser = email, PasswordUser = contrasena });
        }

        public static void CrearProyecto(string nombre, string descripcion, DateTime inicio, DateTime entrega)
        {
            if (Datos.Rol != "Administrador")
            {
                throw new ApiException("Solo los administradores pueden crear proyectos.");
            }
            Api.Crear("api/Projects", new ApiProyecto { NameProject = nombre, DescriptionProject = descripcion, DateStartProject = inicio, DateSubmit = entrega });
        }

        public static void CambiarEstado(Tarea t, string estado)
        {
            int idEstado;
            if (!IdEstado.TryGetValue(estado, out idEstado))
            {
                throw new ApiException(Idiomas.T("No existe el estado '{0}' en la base de datos.", estado));
            }
            ApiTarea o = t.Original;
            o.IdState = idEstado;
            o.StateDate = DateTime.Today;
            Api.Actualizar("api/Tasks/" + t.Id, o);
        }

        public static void CrearTarea(string titulo, int idProyecto, string prioridad, DateTime limite, int idResponsable)
        {
            int idEstado;
            if (!IdEstado.TryGetValue("Pendiente", out idEstado))
            {
                throw new ApiException("No existe un estado 'Pendiente' en la base de datos.");
            }
            int id = Api.Crear("api/Tasks", new ApiTarea
            {
                Title = titulo,
                DescriptionTask = "",
                Priority = PrioridadNumero(prioridad),
                StateDate = DateTime.Today,
                DueDate = limite,
                IdProject = idProyecto,
                IdState = idEstado
            });
            if (id > 0 && idResponsable > 0)
            {
                Api.Crear("api/TaskAssignments", new ApiAsignacion { IdUser = idResponsable, IdTask = id });
            }
        }

        public static void EliminarTarea(Tarea t)
        {
            // Primero se quitan las asignaciones; si tiene horas registradas la API responde con un conflicto.
            foreach (ApiAsignacion a in Api.Lista<ApiAsignacion>("api/TaskAssignments").Where(x => x.IdTask == t.Id))
            {
                Api.Borrar("api/TaskAssignments/" + a.IdUser + "/" + a.IdTask);
            }
            Api.Borrar("api/Tasks/" + t.Id);
        }
    }
}
