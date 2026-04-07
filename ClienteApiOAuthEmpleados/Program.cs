using ClienteApiOAuthEmpleados;
using Newtonsoft.Json.Linq;
using System.Net.Http.Headers;
using System.Text;

Console.WriteLine("Cliente Api OAuth");
Console.WriteLine("Introduzca Apellido");
string apellido = Console.ReadLine();
Console.WriteLine("id del empleado (password)");
string password = Console.ReadLine();
string respuesta = await GetTokenAsync(apellido, password);

Console.WriteLine(respuesta);
Console.WriteLine("-----------------------------");
Console.WriteLine("Introduzca ID de empleado a buscar");

string idEmpleado = Console.ReadLine();

string datos = await FindEmpleadoAsync(int.Parse(idEmpleado), respuesta);

Console.WriteLine(datos);

static async Task<string> GetTokenAsync(string user, string password)
{
    string urlApi = "https://apioauthempleadosrgar.azurewebsites.net/";

    LoginModel model = new LoginModel
    {
        UserName = user,
        Password = password
    };

    using (HttpClient client = new HttpClient())
    {
        string request = "api/auth/login";

        client.BaseAddress = new Uri(urlApi);
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        string json = System.Text.Json.JsonSerializer.Serialize(model);

        StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

        HttpResponseMessage response = await client.PostAsync(request, content);

        if (response.IsSuccessStatusCode)
        {
            string data = await response.Content.ReadAsStringAsync();

            JObject objeto = JObject.Parse(data);

            string token = objeto.GetValue("response").ToString();

            return token;
        }
        else
        {
            return "Petición incorrecta: " + response.StatusCode;
        }
    }
}

static async Task<string> FindEmpleadoAsync(int idEmpleado, string token)
{
    string urlApi = "https://apioauthempleadosrgar.azurewebsites.net/";

    using (HttpClient client = new HttpClient())
    {
        string request = "api/empleados/" + idEmpleado;
        client.BaseAddress = new Uri(urlApi);
        client.DefaultRequestHeaders.Accept.Clear();
        client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        client.DefaultRequestHeaders.Add("Authorization", "bearer " + token);

        HttpResponseMessage response = await client.GetAsync(request);

        if (response.IsSuccessStatusCode)
        {
            string data = await response.Content.ReadAsStringAsync();
            return data;
        }
        else
        {
            return "Petición incorrecta: " + response.StatusCode;
        }
    }
}