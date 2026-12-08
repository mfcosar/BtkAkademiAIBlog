using BtkAkademiAIBlog.WebUI.Dtos.TradingVideoDtos;
using BtkAkademiAIBlog.WebUI.Dtos.UserDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.Controllers
{
    public class TradingVideoController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        public TradingVideoController(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> TradingVideoList()
        {
            var _client = _httpClientFactory.CreateClient();
            var responseMessage = await _client.GetAsync("https://localhost:7213/api/TradingVideos/");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultTradingVideoDto>>(jsonData);
                return View(values);
            }
            return View();
        }
    }
}
