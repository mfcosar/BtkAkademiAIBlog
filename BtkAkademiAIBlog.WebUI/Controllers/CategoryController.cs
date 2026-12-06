using AspNetCoreGeneratedDocument;
using BtkAkademiAIBlog.WebUI.Dtos.CategoryDtos;
using BtkAkademiAIBlog.WebUI.Dtos.TradingVideoDtos;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Text;
using System.Threading.Tasks;

namespace BtkAkademiAIBlog.WebUI.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public CategoryController(IHttpClientFactory httpClientFactory)
        {
            this._httpClientFactory = httpClientFactory;
        }
        public async Task<IActionResult> CategoryList()
        {
            var _client = _httpClientFactory.CreateClient();
            var responseMessage = await _client.GetAsync("https://localhost:7213/api/Categories");

            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<List<ResultCategoryDto>>(jsonData);
                return View(values);
            }
            return View();
        }

        [HttpGet]
        public IActionResult FormCategory()
        {

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> FormCategory(FormCategoryDto formCategoryDto)
        {
            var _client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(formCategoryDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await _client.PostAsync("https://localhost:7213/api/Categories", stringContent);
            return RedirectToAction("CategoryList");
        }

        public async Task<IActionResult> DeleteCategory(int id)
        {
            var client = _httpClientFactory.CreateClient();
            await client.DeleteAsync("https://localhost:7213/api/Categories?id="+ id);

            return RedirectToAction("CategoryList");
        }

        [HttpGet()]
        public async Task<IActionResult> UpdateCategory(int id)
        { // burda update olmuyor ??
            var client = _httpClientFactory.CreateClient();
            var responseMessage = await client.GetAsync("https://localhost:7213/api/Categories/GetCategory?id=" + id);
            if (responseMessage.IsSuccessStatusCode)
            {
                var jsonData = await responseMessage.Content.ReadAsStringAsync();
                var values = JsonConvert.DeserializeObject<GetCategoryByIdDto>(jsonData);
                return View(values);
            }

            return View();
        }
        [HttpPost()]
        public async Task<IActionResult> UpdateCategory(UpdateCategoryDto updateCategoryDto)
        {
            var client = _httpClientFactory.CreateClient();
            var jsonData = JsonConvert.SerializeObject(updateCategoryDto);
            StringContent stringContent = new StringContent(jsonData, Encoding.UTF8, "application/json");
            await client.PutAsync("https://localhost:7213/api/Categories/", stringContent);
            return RedirectToAction("CategoryList");
        }
        [HttpGet("GetCategoryById")]
        public IActionResult GetCategoryById()
        {
            return View();
        }
    }
}
