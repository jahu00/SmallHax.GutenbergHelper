using System;
using System.Collections.Generic;
using System.Text;

namespace SmallHax.GutenbergHelper.Data
{
    public class Author
    {
        public string Name { get; set; }
        public List<AuthorPage> Pages { get; set; } = new List<AuthorPage>();
        public List<BookPage> Books { get; set; } = new List<BookPage>();
    }
}
