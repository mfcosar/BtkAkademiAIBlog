using BtkAkademiAIBlog.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultFeatureComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultFeatureComponentPartial(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            #region Last_Technology_Article
            var client = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage = await client.GetAsync("https://localhost:7213/api/Articles/GetLastTechnologyArticle");
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<ResultArticleDto>(jsonData);
                ViewBag.LastTechnologyArticleTitle = values.Title;
                ViewBag.LastTechnologyArticleFeatureImageUrl = values.FeatureImageUrl;
                ViewBag.LastTechnologyArticleFormationDate = values.FormationDate;
                ViewBag.LastTechnologyArticleAuthor = values.Name +" " + values.Surname;
                ViewBag.LastTechnologyArticleAuthorImageUrl = values.ImageUrl;
            }
            #endregion

            #region Last_Travel_Article
            var client2 = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage2 = await client2.GetAsync("https://localhost:7213/api/Articles/GetLastTravelArticle");
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage2.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage2.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<ResultArticleDto>(jsonData);
                ViewBag.LastTravelArticleTitle = values.Title;
                ViewBag.LastTravelArticleFeatureImageUrl = values.FeatureImageUrl;
                ViewBag.LastTravelArticleAuthor = values.Name + " " + values.Surname;
                ViewBag.LastTravelArticleAuthorImageUrl = values.ImageUrl;
            }

            #endregion
            #region Last_Sports_Article
            var client3 = _httpClientFactory.CreateClient(); // istek oluşturulur
            var responseMessage3 = await client3.GetAsync("https://localhost:7213/api/Articles/GetLastSportsArticle");
            // API bu portta çalıştığı için client tanımlayıp isteği oraya gönderdik. Web.UI, Web.API'ye istek atıyor--
            // Gelen jsonData'yı string'e döüştürüp View'e gönderiyor.
            if (responseMessage3.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage3.Content.ReadAsStringAsync();
                // Serialize - Deserialize
                //Metin -> JSON /// JSON -> Metin
                var values = JsonConvert.DeserializeObject<ResultArticleDto>(jsonData);
                ViewBag.LastSportsArticleTitle = values.Title;
                ViewBag.LastSportsArticleFeatureImageUrl = values.FeatureImageUrl;
                ViewBag.LastSportsArticleAuthor = values.Name + " " + values.Surname;
                ViewBag.LastSportsArticleAuthorSurname = values.Surname;
                ViewBag.LastSportsArticleAuthorImageUrl = values.ImageUrl;
            }

            #endregion
            return View();
        }
    }
}

