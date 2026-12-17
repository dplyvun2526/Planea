using System;

namespace ProyectoDeskstop.API
{
    public class ApiException : Exception
    {
        public ApiException(string mensaje) : base(Idiomas.T(mensaje)) { }
    }
}
