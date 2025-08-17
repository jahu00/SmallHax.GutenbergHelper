using HtmlAgilityPack;
using SmallHax.GutenbergHelper.Data;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Web;
using System.Xml.Linq;

namespace SmallHax.GutenbergHelper.Logic
{
    public class Parser
    {
        private Regex authorNameRegex = new Regex("^Books by (?<author>.*) \\(sorted by.*$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private Regex statusLineRegex = new Regex("^Displaying results\\s+(?<start>\\d+)–(?<end>\\d+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private Regex authorIdRegex = new Regex("^https?:\\/\\/www\\.gutenberg\\.org\\/ebooks\\/author\\/(?<authorId>\\d+)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        private Regex bookIdRegex = new Regex("^https?:\\/\\/www\\.gutenberg\\.org\\/ebooks\\/(?<bookId>\\d+)$", RegexOptions.Compiled | RegexOptions.IgnoreCase);
        public AuthorPage ParseAuthorPage(Stream stream)
        {
            var result = new AuthorPage();
            var document = new HtmlDocument();
            document.Load(stream);
            var headerNode = document.DocumentNode.SelectSingleNode(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" header \")]");
            var authorMatch = authorNameRegex.Match(headerNode.InnerText.Trim());
            if (!authorMatch.Success)
            {
                throw new Exception("Author not found");
            }
            result.Name = HttpUtility.HtmlDecode(authorMatch.Groups["author"].Value);

            var statusLineNode = document.DocumentNode.SelectSingleNode(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" statusline \")]");
            var statusLineMatch = statusLineRegex.Match(statusLineNode.InnerText.Trim());
            if (!authorMatch.Success)
            {
                throw new Exception("Status line not found");
            }
            result.StartIndex = int.Parse(statusLineMatch.Groups["start"].Value);
            result.EndIndex = int.Parse(statusLineMatch.Groups["end"].Value);
            var nextNode = statusLineNode.SelectSingleNode(".//a[text()='Next']");
            if (nextNode != null)
            {
                result.NextUrl = nextNode.Attributes["href"].Value;
            }
            var bookLinkNodes = document.DocumentNode.SelectNodes(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" booklink \")]");
            foreach(var bookLinkNode in bookLinkNodes)
            {
                var anchorNode = bookLinkNode.SelectSingleNode(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" link \")]");
                var titleNode = bookLinkNode.SelectSingleNode(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" title \")]");
                var subtitleNode = bookLinkNode.SelectSingleNode(".//*[contains(concat(\" \",normalize-space(@class),\" \"),\" subtitle \")]");
                var bookUrl = new BookUrl
                {
                    Url = anchorNode.Attributes["href"].Value,
                    Name = HttpUtility.HtmlDecode(titleNode.InnerText.Trim()),
                };
                if (subtitleNode != null)
                {
                    bookUrl.Author = HttpUtility.HtmlDecode(subtitleNode.InnerText.Trim());
                }
                result.BookUrls.Add(bookUrl);
            }

            return result;
        }

        public BookPage ParseBookPage(Stream stream)
        {
            var result = new BookPage();
            var document = new HtmlDocument();
            document.Load(stream);
            var canonicalNode = document.DocumentNode.SelectSingleNode(".//link[@rel='canonical']");
            var url = canonicalNode.Attributes["href"].Value;
            result.Id = GetBookId(url);
            var headlineNode = document.DocumentNode.SelectSingleNode(".//*[@itemprop='headline']");
            result.Name = HttpUtility.HtmlDecode(headlineNode.InnerText.Trim());
            var nameNode = document.DocumentNode.SelectSingleNode(".//h1[@itemprop='name']");
            result.FullName = HttpUtility.HtmlDecode(nameNode.InnerText.Trim());
            var languageNode = document.DocumentNode.SelectSingleNode(".//*[@property='dcterms:language']");
            result.Language = languageNode.Attributes["content"].Value;
            var downloadNodes = document.DocumentNode.SelectNodes(".//*[@property='dcterms:format']");
            foreach (var downloadNode in downloadNodes)
            {
                var anchorNode = downloadNode.SelectSingleNode(".//a");
                var downloadUrl = new DownloadUrl
                {
                    Url = anchorNode.Attributes["href"].Value,
                    Format = anchorNode.InnerText.Trim()
                };
                result.Urls.Add(downloadUrl);
            }

            return result;
        }

        public string GetBookId(string url)
        {
            var bookIdMatch = bookIdRegex.Match(url);

            if (!bookIdMatch.Success)
            {
                throw new Exception("Can't find book id in url");
            }

            var bookId = bookIdMatch.Groups["bookId"].Value;
            return bookId;
        }

        public string GetAuthorId(string url)
        {
            var authorIdMatch = authorIdRegex.Match(url);

            if (!authorIdMatch.Success)
            {
                throw new Exception("Can't find author id in url");
            }

            var authorId = authorIdMatch.Groups["authorId"].Value;
            return authorId;
        }
    }
}
