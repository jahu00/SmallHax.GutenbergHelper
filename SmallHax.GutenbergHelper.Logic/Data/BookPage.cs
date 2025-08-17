using System;
using System.Collections.Generic;
using System.Text;

namespace SmallHax.GutenbergHelper.Data
{
    public class BookPage
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string FullName { get; set; }
        public string Language { get; set; }
        public List<DownloadUrl> Urls { get; set; } = new List<DownloadUrl>();
    }
}
