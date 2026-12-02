namespace BtkAkademiAIBlog.WebApi.Dtos.ArticleDtos
{
    public class GetArticleByIdDto
    {
        public int ArticleId { get; set; }
        public string Title { get; set; }
        public string CoverImageURL { get; set; }
        public string MainImageURL { get; set; }
        public string Content { get; set; }
        public DateTime FormationDate { get; set; }

        public int CategoryId { get; set; }
    }
}
