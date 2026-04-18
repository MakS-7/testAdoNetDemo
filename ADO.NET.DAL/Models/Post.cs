using System;
using System.Collections.Generic;
using System.Text;

namespace ADO.NET.DAL.Models
{
    internal class Post
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public int AuthorId { get; set; }
        public Author Author { get; set; }
    }
}
