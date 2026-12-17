using ProyectoDeskstop.Modelos;
using System;
using System.Collections.Generic;

namespace ProyectoDeskstop
{
    // Datos compartidos por todas las páginas (en memoria).
    public static class Datos
    {
        public static string Nombre = "";
        public static string Email = "";
        public static string Rol = "Usuario";
        // El idioma elegido se recuerda entre ejecuciones (así el inicio de sesión ya sale en tu idioma).
        private static readonly string ArchivoIdioma = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Planea", "idioma.txt");

        public static string Idioma = LeerIdioma();

        private static string LeerIdioma()
        {
            try
            {
                string guardado = System.IO.File.Exists(ArchivoIdioma) ? System.IO.File.ReadAllText(ArchivoIdioma).Trim() : "";
                if (guardado == "Català" || guardado == "English") return guardado;
            }
            catch (Exception) { }
            return "Castellano";
        }

        // Se avisa a la ventana principal para volver a traducir toda la aplicación.
        public static event Action IdiomaCambiado;

        public static void CambiarIdioma(string idioma)
        {
            Idioma = idioma;
            try
            {
                System.IO.Directory.CreateDirectory(System.IO.Path.GetDirectoryName(ArchivoIdioma));
                System.IO.File.WriteAllText(ArchivoIdioma, idioma);
            }
            catch (Exception) { }
            if (IdiomaCambiado != null)
            {
                IdiomaCambiado();
            }
        }

        public static List<Proyecto> Proyectos = new List<Proyecto>();

        public static List<Tarea> Tareas = new List<Tarea>();
    }
}
