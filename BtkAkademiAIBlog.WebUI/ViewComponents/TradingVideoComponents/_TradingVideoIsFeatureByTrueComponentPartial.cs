using BtkAkademiAIBlog.WebUI.Dtos.TradingVideoDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.ViewComponents.TradingVideoComponents
{
    public class _TradingVideoIsFeatureByTrueComponentPartial : ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _TradingVideoIsFeatureByTrueComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            
            var client = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage = await client.GetAsync("https://localhost:7213/api/TradingVideos/GetFeatureTradingVideo");
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<GetTradingFeatureVideo>(jsonData);
                ViewBag.Title = values.Title;
                ViewBag.FeatureImageUrl = values.FeatureImageUrl;
                ViewBag.EmbedVideoUrl = values.EmbedVideoUrl;
                ViewBag.FormationDate = values.FormationDate;
                ViewBag.UserNameSurname = values.UserNameSurname; //appuser name
                ViewBag.UserImageUrl = values.UserImageUrl; //appuser ImageUrl
            }
            return View();
        }
    }
}
