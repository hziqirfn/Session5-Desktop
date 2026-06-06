using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Session5_Desktop
{
    public class helper
    {
        public static HttpClient client = new HttpClient()
        { 
            BaseAddress = new Uri("https://localhost:7199/api/")
        };

        public static async Task<T> get<T> (string url)
        {
            try
            {
                var req = await client.GetAsync(url);
                return JsonSerializer.Deserialize<T>(await req.Content.ReadAsStringAsync(), 
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        public static async Task<T> post<T>(string url, object data)
        {
            try
            {
                var req = await client.PostAsJsonAsync(url, data);
                var content = await req.Content.ReadAsStringAsync();
                //MessageBox.Show(content, req.StatusCode.ToString());
                if (!req.IsSuccessStatusCode)
                {
                    throw new Exception();
                }
                return JsonSerializer.Deserialize<T>(content);
            }
            catch (Exception ex)
            {
                return default;
            }
        }

        public static async Task<T> put<T>(string url, object data)
        {
            try
            {
                var req = await client.PutAsJsonAsync(url, data);
                var content = await req.Content.ReadAsStringAsync();
                //MessageBox.Show(content, req.StatusCode.ToString());
                if (!req.IsSuccessStatusCode)
                {
                    throw new Exception();
                }
                return JsonSerializer.Deserialize<T>(content);
            }
            catch (Exception ex)
            {
                return default;
            }
        }
    }
}
