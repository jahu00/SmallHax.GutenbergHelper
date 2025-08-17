using FluentAssertions;

namespace SmallHax.GutenbergHelper.Logic
{
    public class Tests
    {
        [Test]
        public async Task ParseAuthorPage()
        {
            var parser = new Parser();
            var stream = File.OpenRead("Content/author.html");
            var result = parser.ParseAuthorPage(stream);
            result.Name.Should().Be("Haggard, H. Rider (Henry Rider)");
            result.StartIndex.Should().Be(1);
            result.EndIndex.Should().Be(25);
            result.BookUrls.Should().HaveCount(25);
            var firstUrl = result.BookUrls.First();
            firstUrl.Name.Should().Be("She");
            firstUrl.Author.Should().Be("H. Rider Haggard");
            result.NextUrl.Should().Be("/ebooks/author/365?start_index=26");
        }

        [Test]
        public async Task ParseBookPage()
        {
            var parser = new Parser();
            var stream = File.OpenRead("Content/book.html");
            var result = parser.ParseBookPage(stream);
            result.Id.Should().Be("2166");
            result.Name.Should().Be("King Solomon's Mines");
            result.FullName.Should().Be("King Solomon's Mines by H. Rider Haggard");
            result.Language.Should().Be("en");
            result.Urls.Should().HaveCount(8);
            result.Urls[1].Format.Should().Be("EPUB3 (E-readers incl. Send-to-Kindle)");
            result.Urls[1].Url.Should().Be("/ebooks/2166.epub3.images");
        }
    }
}