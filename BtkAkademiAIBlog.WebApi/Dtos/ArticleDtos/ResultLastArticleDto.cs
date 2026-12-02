namespace BtkAkademiAIBlog.WebApi.Dtos.ArticleDtos
{
    public class ResultLastArticleDto
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string CoverImageURL { get; set; }
        public string MainImageURL { get; set; }
        public string Content { get; set; }
        public DateTime FormationDate { get; set; }
        public bool IsFeatureSlider { get; set; }
        public string FeatureSliderImageUrl { get; set; }
        public string FeatureImageUrl { get; set; }
        public string SliderCategoryImageUrl { get; set; }
        public bool IsTrendingStories { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public int? CategoryId { get; set; }
        public string CategoryName { get; set; }
        public bool IsLastArticle { get; set; }
        public string? LastArticleImageUrl { get; set; }
    }
}
