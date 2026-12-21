namespace BtkAkademiAIBlog.WebApi.Entities
{
    public class Article
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string CoverImageURL { get; set; }
        public string MainImageURL { get; set; }
        public string Content { get; set; }
        public DateTime FormationDate { get; set; }

        public int? CategoryId { get; set; }
        public Category Category { get; set; }
        public bool IsFeatureSlider { get; set; }
        public string? FeatureSliderImageUrl { get; set; }
        public string? FeatureImageUrl { get; set; }
        public string? AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public string? SliderCategoryImageUrl { get; set; }
        public bool IsTrendingStories { get; set; }
        public bool IsLastArticle { get; set; }
        public string? LastArticleImageUrl { get; set; }
        public string? Image300x300Url { get; set; }
        public List<Comment> Comments { get; set; }

    }
}
