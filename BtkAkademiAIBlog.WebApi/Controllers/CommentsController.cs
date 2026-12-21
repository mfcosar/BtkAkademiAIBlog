using AutoMapper;
using BtkAkademiAIBlog.WebApi.Context;
using BtkAkademiAIBlog.WebApi.Dtos.CommentDtos;
using BtkAkademiAIBlog.WebApi.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BtkAkademiAIBlog.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CommentsController : ControllerBase
    {
        private readonly BlogAIContext _context;
        private readonly IMapper _mapper;

        public CommentsController(BlogAIContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        [HttpGet]
        public IActionResult CommentList()
        {
            var values = _context.Comments.ToList();
            return Ok(values);  // API old. içn windows yok

        }

        [HttpPost]
        public IActionResult FormComment(FormCommentDto formCommentDto)
        {
            var Comment = _mapper.Map<Comment>(formCommentDto);
            _context.Comments.Add(Comment);
            _context.SaveChanges();
            return Ok("Comment eklendi inşallah");
        }
        [HttpDelete]
        public IActionResult DeleteComment(int id)
        {
            var value = _context.Comments.Find(id);
            _context.Remove(value);
            _context.SaveChanges();
            return Ok("Comment silindi");
        }

        [HttpGet("GetComment")]
        public IActionResult GetComment(int id)
        {
            var value = _context.Comments.Find(id);
            return Ok(value);
        }

        [HttpPut]
        public IActionResult UpdateComment(UpdateCommentDto updateCommentDto)
        {
            var Comment = _mapper.Map<Comment>(updateCommentDto);
            _context.Comments.Update(Comment);
            _context.SaveChanges();
            return Ok("Comment güncellendi");
        }
    }
}
