using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;

class PentaFarm
{
    // CONFIGURACIÓN - PEGA AQUÍ TU TOKEN
    static string token = "TU_TOKEN_AQUI";
    static string[] IDS = { "2101824398221446", "1586941791936738", "1695601504780521", "1400478655193310", "1699752981225643" };

    static async Task Main()
    {
        Console.Title = "PentaFarm XP v2 - Desktop Edition";
        Console.WriteLine("🔑 Iniciando sistema con Token...");
        Console.WriteLine("🚀 PENTAFARM ACTIVO EN 5 MAPAS\n");

        List<Task> tareas = new List<Task>();

        for (int i = 0; i < IDS.Length; i++)
        {
            int index = i + 1;
            string id = IDS[i];
            tareas.Add(Task.Run(() => IniciarBot(id, index)));
        }

        await Task.WhenAll(tareas);
    }

    static async Task IniciarBot(string id, int botNum)
    {
        using HttpClient client = new HttpClient();
        client.DefaultRequestHeaders.Add("authorization", $"Bearer {token}");

        int tiempoAcumulado = 30000;

        // 1. MATCHMAKE (IGUAL QUE TU GQL)
        var gqlBody = "{\"operationName\":\"Matchmake\",\"variables\":{\"request\":{\"projectId\":\"" + id + "\",\"type\":\"PLAY\",\"channel\":\"stable\"}},\"query\":\"query Matchmake($request: MatchmakeRequest!) { matchMake(request: $request) { id } }\"}";
        await client.PostAsync("https://api.hiberworld.com/gql", new StringContent(gqlBody, Encoding.UTF8, "application/json"));

        // 2. BUCLE INFINITO DE XP
        while (true)
        {
            try 
            {
                var statusBody = $"{{\"mode\":0,\"id\":\"{id}\",\"message\":\"Farming_Multi_XP\",\"isNewRound\":false,\"isFirst\":{(tiempoAcumulado == 30000 ? "true" : "false")},\"time\":{tiempoAcumulado}}}";
                
                var response = await client.PostAsync($"https://go.hiberworld.com/api/project/{id}/status", 
                    new StringContent(statusBody, Encoding.UTF8, "application/json"));

                if (response.IsSuccessStatusCode)
                {
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine($"[BOT {botNum}] ID: {id} | XP OK ({tiempoAcumulado / 1000}s)");
                    Console.ResetColor();
                    tiempoAcumulado += 30000;
                }
            }
            catch { Console.WriteLine($"[!] Error en Bot {botNum}"); }

            await Task.Delay(30500); // Espera de 30.5 segundos
        }
    }
}
