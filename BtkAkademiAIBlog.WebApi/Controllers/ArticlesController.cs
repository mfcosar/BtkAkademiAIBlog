using AutoMapper;
using BtkAkademiAIBlog.WebApi.Context;
using BtkAkademiAIBlog.WebApi.Dtos.ArticleDtos;
using BtkAkademiAIBlog.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BtkAkademiAIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticlesController : ControllerBase
    {
        private readonly BlogAIContext _context;
        private readonly IMapper _mapper;

        public ArticlesController(BlogAIContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult ArticleList()
        {
            var values = _context.Articles.Include(x => x.Category).Include(y => y.AppUser).ToList();
            var dto = _mapper.Map<List<ResultArticleWithCategoryDto>>(values);
            return Ok(dto);
        }

        [HttpPost]
        public IActionResult FormArticle(FormArticleDto formArticleDto)
        {
            formArticleDto.FormationDate = DateTime.Now;
            var value = _mapper.Map<Article>(formArticleDto);
            _context.Articles.Add(value);
            _context.SaveChanges();
            return Ok("Makale Ekleme İşlemi Başarılı");
        }

        [HttpDelete]
        public IActionResult DeleteArticle(int id)
        {
            var value = _context.Articles.Find(id);
            _context.Articles.Remove(value);
            _context.SaveChanges();
            return Ok("Silme İşlemi Başarılı");
        }

        [HttpGet("GetArticle")]
        public IActionResult GetArticle(int id) 
        {
            var value = _context.Articles.Find(id);
            var mapped = _mapper.Map<GetArticleByIdDto>(value);
            return Ok(mapped);
        }

        [HttpPut]
        public IActionResult UpdateArticle(UpdateArticleDto updateArticleDto)
        {
            var value = _mapper.Map<Article>(updateArticleDto);
            _context.Articles.Update(value);
            _context.SaveChanges();
            return Ok("Güncelleme İşlemi Başarılı");
        }

        [HttpGet("GetArticlesFeatureSliderByTrue")]
        public IActionResult GetArticlesFeatureSliderByTrue()
        {
            // yazarı da getir
            var values = _context.Articles.Where(y => y.IsFeatureSlider == true).Include(x => x.Category)
                .Include(y => y.AppUser)
                .ToList();
            var mappedList = _mapper.Map<List<ResultArticleWithCategoryDto>>(values);
            return Ok(mappedList);
        }

        [HttpGet("GetLastTechnologyArticle")]
        public IActionResult GetLastTechnologyArticle()
        {
            var categoryId = _context.Categories.Where(x => x.CategoryName == "Teknoloji")
                .Select(y => y.CategoryId).FirstOrDefault();

            var values = _context.Articles.Where(x => x.CategoryId == categoryId)
                .Include(x => x.AppUser)
                .OrderByDescending(y => y.ArticleId).FirstOrDefault();
            var mapped_dto = _mapper.Map<ResultLastTechnologyArticleDto>(values);
            mapped_dto.CategoryName = "Teknoloji";
            return Ok(mapped_dto);
        }

        [HttpGet("GetLastSportsArticle")]
        public IActionResult GetLastSportsArticle()
        {
            var categoryId = _context.Categories.Where(x => x.CategoryName == "Spor")
                .Select(y => y.CategoryId).FirstOrDefault();
            var values = _context.Articles.Where(x => x.CategoryId == categoryId)
                .Include(x => x.AppUser)
                .OrderByDescending(y => y.ArticleId).FirstOrDefault();
            var mapped_dto = _mapper.Map<ResultLastTechnologyArticleDto>(values);
            mapped_dto.CategoryName = "Spor";
            return Ok(mapped_dto);
        }

        [HttpGet("GetLastTravelArticle")]
        public IActionResult GetLastTravelArticle()
        {
            var categoryId = _context.Categories.Where(x => x.CategoryName == "Seyahat")
                .Select(y => y.CategoryId).FirstOrDefault();
            var values = _context.Articles.Where(x => x.CategoryId == categoryId)
                .Include(x => x.AppUser)
                .OrderByDescending(y => y.ArticleId).FirstOrDefault();
            var mapped_dto = _mapper.Map<ResultLastTechnologyArticleDto>(values);
            mapped_dto.CategoryName = "Seyahat";
            return Ok(mapped_dto);
        }

        [HttpGet("GetLastArticlesByDifferentCategories")]

        public IActionResult GetLastArticlesByDifferentCategories()
        {
            var list = _context.Articles.Include(x => x.Category).OrderByDescending(y => y.FormationDate)
                    .Select(z => new LastArticlesByCategoryDto
                    {
                        ArticleId = z.ArticleId,
                        CategoryName = z.Category.CategoryName,
                        Title = z.Title,
                        FormationDate = z.FormationDate,
                        SliderCategoryImageUrl = z.SliderCategoryImageUrl,
                    }).ToList();
            var result = list.GroupBy(x => x.CategoryName)
                .Select(g => g.First())
                .OrderByDescending(y => y.FormationDate)
                .Take(5)
                .ToList();
            return Ok(result);
        }

        [HttpGet("GetTrendingStoriesArticles")]
        public IActionResult GetTrendingStoriesArticles()
        {
            var values = _context.Articles.Where(x => x.IsTrendingStories == true)
                .Include(y => y.Category).Include(z => z.AppUser)     //ToList();
                .Select( w => new ResultArticleTrendingStoriesDto
                {
                    ArticleId = w.ArticleId,
                    CategoryId = w.CategoryId,
                    Title = w.Title,
                    FormationDate = w.FormationDate,
                    CategoryName = w.Category.CategoryName,
                    Content = w.Content,
                    CoverImageURL = w.CoverImageURL,
                    FeatureImageUrl = w.FeatureImageUrl,
                    IsFeatureSlider = w.IsFeatureSlider,
                    IsTrendingStories = w.IsTrendingStories,
                    MainImageURL = w.MainImageURL,
                    Name = w.AppUser.Name,
                    Surname = w.AppUser.Surname,
                    SliderCategoryImageUrl = w.SliderCategoryImageUrl
                }).ToList();
            return Ok(values);
        }

        [HttpGet("GetLastArticle")]
        public IActionResult GetLastArticle()
        {
            var values = _context.Articles.Where(x => x.IsLastArticle == true)
                .Include(y => y.Category).Include(z => z.AppUser)     //ToList();
                .Select(w => new ResultLastArticleDto
                {
                    ArticleId = w.ArticleId,
                    CategoryId = w.CategoryId,
                    Title = w.Title,
                    FormationDate = w.FormationDate,
                    CategoryName = w.Category.CategoryName,
                    Content = w.Content,
                    CoverImageURL = w.CoverImageURL,
                    FeatureImageUrl = w.FeatureImageUrl,
                    IsFeatureSlider = w.IsFeatureSlider,
                    IsTrendingStories = w.IsTrendingStories,
                    MainImageURL = w.MainImageURL,
                    Name = w.AppUser.Name,
                    Surname = w.AppUser.Surname,
                    SliderCategoryImageUrl = w.SliderCategoryImageUrl,
                    IsLastArticle = w.IsLastArticle,
                    LastArticleImageUrl = w.LastArticleImageUrl
                }).FirstOrDefault();
            return Ok(values);
        }

        [HttpGet("GetLast4ArticlesWithCategoryDto")]
        public IActionResult GetLast4ArticlesWithCategoryDto()
        {
            var values = _context.Articles.Include(y => y.Category).OrderByDescending(x => x.ArticleId).Take(4)
                .Select(w => new ResultLast4ArticlesWithCategoryDto
                {
                    ArticleId = w.ArticleId,
                    Title = w.Title,
                    CategoryName = w.Category.CategoryName,
                    Image300x300Url = w.Image300x300Url
                }).ToList();

            return Ok(values);
        }

    }
}
