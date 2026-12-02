using BtkAkademiAIBlog.WebUI.Dtos.ArticleDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace BtkAkademiAIBlog.WebUI.ViewComponents.DefaultComponents
{
    public class _DefaultLatestPostsComponentPartial:ViewComponent
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public _DefaultLatestPostsComponentPartial(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var _client = _httpClientFactory.CreateClient();
            var responseMessage = await _client.GetAsync("https://localhost:7213/api/Articles/GetLastArticle");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<ResultLastArticleDto>(jsonData);
                ViewBag.Title = values.Title;
                ViewBag.LastArticleImageUrl = values.LastArticleImageUrl;
                ViewBag.NameSurname = values.Name + " "+ values.Surname;
                ViewBag.FormationDate = values.FormationDate;
                ViewBag.CategoryName = values.CategoryName;

                return View(values);
            }
            return View();
        }
    }
}
