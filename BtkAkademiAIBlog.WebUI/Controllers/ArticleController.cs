using BtkAkademiAIBlog.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.Controllers
{
    public class ArticleController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public ArticleController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public IActionResult ArticleDetail()
        {
            return View();
        }

        public async Task<IActionResult> ArticleList()
        {
            var client = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage = await client.GetAsync("https://localhost:7213/api/Articles");  
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<List<ResultArticleDto>>(jsonData);
                return View(values);
            }

            return View();
        }

        public IActionResult ArticleListByCategory()
        {
            return View();
        }
    }
}
