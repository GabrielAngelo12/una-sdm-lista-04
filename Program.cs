using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace ConsumerAdviceApi
{
    class Program
    {
        static async Task Main(string[] args)
        {
            using HttpClient client = new HttpClient();

            try
            {
                string url = "https://api.adviceslip.com/advice";
                string jsonResponse = await client.GetStringAsync(url);

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                
                var adviceData = JsonSerializer.Deserialize<AdviceResponse>(jsonResponse, options);

                Console.WriteLine("Conselho de Hoje:");
                if (adviceData?.Slip != null)
                {
                    Console.WriteLine(adviceData.Slip.Advice);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ocorreu um erro ao acessar a API: {ex.Message}");
            }
        }
    }

    public class AdviceResponse
    {
        public SlipData Slip { get; set; }
    }

    public class SlipData
    {
        public int Id { get; set; }
        public string Advice { get; set; }
    }
}