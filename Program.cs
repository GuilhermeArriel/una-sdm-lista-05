using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

class Program
{
    static async Task Main()
    {
        string url = "https://api.github.com/user/1";

        using HttpClient client = new HttpClient();

        // GitHub exige User-Agent
        client.DefaultRequestHeaders.Add("User-Agent", "ConsumerGitHubUser");

        HttpResponseMessage response = await client.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            string json = await response.Content.ReadAsStringAsync();

            GitHubUser user = JsonSerializer.Deserialize<GitHubUser>(json);

            Console.WriteLine("=== Dados do Usuário GitHub ===\n");

            Console.WriteLine($"Nome: {user.Name}");
            Console.WriteLine($"Empresa: {user.Company}");
            Console.WriteLine($"Localização: {user.Location}");
            Console.WriteLine($"Login: {user.Login}");
        }
        else
        {
            Console.WriteLine("Erro ao consultar API.");
        }
    }
}