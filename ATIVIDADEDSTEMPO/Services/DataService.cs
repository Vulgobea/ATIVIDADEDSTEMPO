using ATIVIDADEDSTEMPO.Models;
using Newtonsoft.Json.Linq;
using System.Net;


namespace ATIVIDADEDSTEMPO.Services
{
    public class DataService
    {
        public static async Task<Tempo?> GetPrevisao(string cidade)
        {
            Tempo? t = null;

            string chave = "0fa3bd1c267fc48e52db7136d4c48ae1";

            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();

                    var rascunho = JObject.Parse(json);

                    DateTime time = new();
                    DateTime sunrise = time.AddSeconds((double)rascunho["sys"]["sunrise"]).ToLocalTime();
                    DateTime sunset = time.AddSeconds((double)rascunho["sys"]["sunset"]).ToLocalTime();

                    t = new()
                    {
                        lat = (double)rascunho["coord"]["lat"],
                        lon = (double)rascunho["coord"]["lon"],
                        description = (string)rascunho["weather"][0]["description"],
                        main = (string)rascunho["weather"][0]["main"],
                        temp_min = (double)rascunho["main"]["temp_min"],
                        temp_max = (double)rascunho["main"]["temp_max"],
                        speed = (double)rascunho["wind"]["speed"],
                        visibility = (int)rascunho["visibility"],
                        sunrise = sunrise.ToString(),
                        sunset = sunset.ToString(),


                    };// fecha obj de Tempo.
                }// fecha if se o status do servidor foi de sucesso

                else
                {
                    // Lançando uma exceção com uma mensagem personalizada para cada tipo de erro.
                    throw GerarExcecaoParaStatusCode(resp.StatusCode);
                }

            }// fecha laço using


            return t;
        }
        // Método auxiliar para criar as mensagens de erro personalizadas
        private static Exception GerarExcecaoParaStatusCode(HttpStatusCode statusCode)
        {
            switch (statusCode)
            {
                case HttpStatusCode.NotFound: // Erro 404
                    return new Exception("Cidade não encontrada. Verifique o nome e tente novamente.");

                case HttpStatusCode.Unauthorized: // Erro 401
                    return new Exception("Acesso negado. A chave da API pode ser inválida.");

                case HttpStatusCode.TooManyRequests: // Erro 429
                    return new Exception("Você excedeu o limite de requisições à API. Tente novamente mais tarde.");

                default:
                    return new Exception($"Ocorreu um erro inesperado. Código: {(int)statusCode}");
            }
        }
    }
}
