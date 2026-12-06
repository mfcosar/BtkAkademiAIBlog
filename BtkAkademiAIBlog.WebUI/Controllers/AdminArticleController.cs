using BtkAkademiAIBlog.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;

namespace BtkAkademiAIBlog.WebUI.Controllers
{
    public class AdminArticleController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AdminArticleController(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> ArticleList()
        {
            var _client = _httpClientFactory.CreateClient();
            var responseMessage = await _client.GetAsync("https://localhost:7213/api/Articles");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultArticleDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult FormArticle()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FormArticle(FormArticleDto formArticleDto)
        {
            var _client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(formArticleDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await _client.PostAsync("https://localhost:7213/api/Articles", stringContent);
            return RedirectToAction("ArticleList");
        }

        public async Task<IActionResult> DeleteArticle(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7213/api/Articles?id=" + id);

            return RedirectToAction("ArticleList");
        }

        [HttpGet()]
        public async Task<IActionResult> UpdateArticle(int id)
        { // burda update olmuyor ??
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7213/api/Articles/GetArticle?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<GetArticleByIdDto>(jsonData);
                return View(values);
            }

            return View();
        }
        [HttpPost()]
        public async Task<IActionResult> UpdateArticle(UpdateArticleDto updateArticleDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateArticleDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7213/api/Articles/", stringContent);
            return RedirectToAction("ArticleList");
        }
        [HttpGet("GetArticleById")]
        public IActionResult GetArticleById()
        {
            return View();
        }
    }
}
