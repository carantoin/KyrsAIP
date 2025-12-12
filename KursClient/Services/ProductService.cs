using KursClient.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;

namespace KursClient.Services
{
    public class ProductService : BaseService<Product>
    {
        private HttpClient httpClient;
        public ProductService()
        {
            httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.Add("Authorization",
               "Bearer " + RegisterUser.access_token);
        }
        public override async Task Add(Product obj)
        {
            try
            {
                JsonContent content = JsonContent.Create(obj);
                using var response = await httpClient.PostAsync("https://localhost:7229/api/Chitateli", content);
                string responseText = await response.Content.ReadAsStringAsync();
                if (responseText != null)
                {
                    Product resp = JsonSerializer.Deserialize<Product>(responseText!)!;
                    if (resp == null) MessageBox.Show(responseText);
                }
            }
            catch { }
        }

        public override async Task Delete(Product obj)
        {
            using var response = await httpClient.DeleteAsync($"https://localhost:7229/api/Chitateli/{obj.Id}");

        }

        public override async Task<List<Product>> GetAll()
        {
            return (await httpClient.GetFromJsonAsync<List<Product>>("https://localhost:7229/api/Chitateli"))!;
        }


        public override Task<List<Product>> Search(string str)
        {
            throw new NotImplementedException();
        }

        public override async Task Update(Product obj)
        {
            try
            {
                JsonContent content = JsonContent.Create(obj);
                using var response = await httpClient.PutAsync($"https://localhost:7229/api/Chitateli/{obj.Id}", content);
                string responseText = await response.Content.ReadAsStringAsync();
                if (responseText != null)
                {
                    Product resp = JsonSerializer.Deserialize<Product>(responseText!)!;
                    if (resp == null) MessageBox.Show(responseText);
                }

            }
            catch { }
        }
    }
}