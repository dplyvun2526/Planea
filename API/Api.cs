using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ProyectoDeskstop.API
{
    // Cliente HTTP de Planea_Api. La URL base se puede cambiar con la variable de entorno PLANEA_API_URL.
    public static class Api
    {
        private static readonly HttpClient http = new HttpClient
        {
            BaseAddress = new Uri(Environment.GetEnvironmentVariable("PLANEA_API_URL") ?? "http://localhost:5097/"),
            Timeout = TimeSpan.FromSeconds(10)
        };

        private static readonly JsonSerializerOptions json = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        private static string Enviar(HttpMethod metodo, string ruta, object cuerpo = null)
        {
            try
            {
                using (HttpRequestMessage req = new HttpRequestMessage(metodo, ruta))
                {
                    if (cuerpo != null)
                    {
                        req.Content = new StringContent(JsonSerializer.Serialize(cuerpo, json), Encoding.UTF8, "application/json");
                    }
                    using (HttpResponseMessage resp = http.SendAsync(req).GetAwaiter().GetResult())
                    {
                        string texto = resp.Content.ReadAsStringAsync().GetAwaiter().GetResult();
                        if (!resp.IsSuccessStatusCode)
                        {
                            throw new ApiException(string.IsNullOrWhiteSpace(texto) ? "Error " + (int)resp.StatusCode : texto.Trim('"'));
                        }
                        return texto;
                    }
                }
            }
            catch (HttpRequestException)
            {
                throw new ApiException(Idiomas.T("No se puede conectar con la API ({0}). ¿Está arrancada?", http.BaseAddress));
            }
            catch (TaskCanceledException)
            {
                throw new ApiException("La API no responde (tiempo de espera agotado).");
            }
        }

        public static List<T> Lista<T>(string ruta)
        {
            return JsonSerializer.Deserialize<List<T>>(Enviar(HttpMethod.Get, ruta), json) ?? new List<T>();
        }

        // POST que devuelve un objeto (p. ej. el usuario del login).
        public static T Enviar<T>(string ruta, object cuerpo)
        {
            return JsonSerializer.Deserialize<T>(Enviar(HttpMethod.Post, ruta, cuerpo), json);
        }

        public static int Crear(string ruta, object cuerpo)
        {
            // Al crear, la API devuelve { id_xxx, mensaje }: se lee el primer entero.
            // En las tablas de relación (asignaciones) devuelve solo un texto: se devuelve 0.
            string respuesta = Enviar(HttpMethod.Post, ruta, cuerpo);
            try
            {
                using (JsonDocument doc = JsonDocument.Parse(respuesta))
                {
                    if (doc.RootElement.ValueKind == JsonValueKind.Object)
                    {
                        foreach (JsonProperty p in doc.RootElement.EnumerateObject())
                        {
                            if (p.Value.ValueKind == JsonValueKind.Number) return p.Value.GetInt32();
                        }
                    }
                }
            }
            catch (JsonException) { }
            return 0;
        }

        public static void Borrar(string ruta)
        {
            Enviar(HttpMethod.Delete, ruta);
        }

        public static void Actualizar(string ruta, object cuerpo)
        {
            Enviar(HttpMethod.Put, ruta, cuerpo);
        }
    }
}
