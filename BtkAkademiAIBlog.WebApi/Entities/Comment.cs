namespace BtkAkademiAIBlog.WebApi.Entities
{
    public class Comment
    {
        public int CommentId { get; set; }
        public string AppUserId { get; set; }
        public AppUser AppUser { get; set; }
        public DateTime CommentDate { get; set; }
        public string CommentDetail { get; set; }
        public bool IsConfirmed { get; set; }
        public string CommentStatus{ get; set; } // toksik, kaldırıldı vs
        public int ArticleId { get; set; }
        public Article Article { get; set; }


    }
}
