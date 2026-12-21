using BtkAkademiAIBlog.WebApi.Entities;

namespace BtkAkademiAIBlog.WebApi.Dtos.CommentDtos
{
    public class FormCommentDto
    {
        public string AppUserId { get; set; }
        public DateTime CommentDate { get; set; }
        public string CommentDetail { get; set; }
        public bool IsConfirmed { get; set; }
        public string CommentStatus { get; set; }
        public int ArticleId { get; set; }
    }
}
