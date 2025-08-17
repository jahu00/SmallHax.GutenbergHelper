using System.Collections.Generic;

namespace SmallHax.GutenbergHelper.Data
{
    public class AuthorPage
    {
        public string Name { get; set; }
        public int StartIndex { get; set; }
        public int EndIndex { get; set; }
        public string NextUrl { get; set; }
        public List<BookUrl> BookUrls { get; set; } = new List<BookUrl>();
    }
}
