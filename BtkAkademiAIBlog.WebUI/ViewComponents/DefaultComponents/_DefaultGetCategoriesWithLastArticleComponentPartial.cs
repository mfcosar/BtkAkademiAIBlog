using BtkAkademiAIBlog.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultGetCategoriesWithLastArticleComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultGetCategoriesWithLastArticleComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var client = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage = await client.GetAsync("https://localhost:7213/api/Articles/GetLastArticlesByDifferentCategories");
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<List<LastArticlesByCategoryDto>>(jsonData);
                return View(values);
            }
            return View();
        }

    }
}
