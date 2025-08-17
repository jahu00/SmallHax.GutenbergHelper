using Microsoft.Extensions.Configuration;
using SmallHax.GutenbergHelper.Data;
using SmallHax.GutenbergHelper.Logic;
using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;

IConfiguration configuration = new ConfigurationBuilder()
    //.AddJsonFile("appsettings.json", optional: true)
    .AddCommandLine(args)
    .Build();

if (args.Count() == 0)
{
    Console.WriteLine("Project Gutenberg download helper");
    Console.WriteLine("");
    Console.WriteLine("SmallHax.GutenberHelper --url [authorUrl] --language [languageCode] --format [desiredFormat] --extension [fileExtension] --min-delay 0 --max-delay 30");
    return;
}

var authorUrl = configuration["url"]; //args[0];
var language = configuration["language"]; // args[1];
var format = configuration["format"]; //args[2];
var extension = configuration["extension"]; //args[3];

var minDelay = configuration["min-delay"];
var maxDelay = configuration["max-delay"];

var minDelayInt = 0;
var maxDelayInt = 0;

if (minDelay != null)
{
    minDelayInt = int.Parse(minDelay);
}

if (maxDelay != null)
{
    maxDelayInt = int.Parse(maxDelay);
}

var downloader = new Downloader(minDelayInt * 1000, maxDelayInt * 1000, "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:132.0) Gecko/20100101 Firefox/132.0");
var parser = new Parser();
var fileUtils = new FileUtils();
var domain = "https://www.gutenberg.org";

var authorId = parser.GetAuthorId(authorUrl);// authorIdMatch.Groups["authorId"].Value;
var pageIndex = 0;
Author author = null;
var authorPath = $"author/{authorId}";
if (!Path.Exists(authorPath))
{
    Directory.CreateDirectory(authorPath);
}
var authorFileName = $"{authorPath}/data.json";
if (File.Exists(authorFileName))
{
    Console.WriteLine($"[LOADING] Data for author {authorId}");
    var json = File.ReadAllText(authorFileName);
    author = JsonSerializer.Deserialize<Author>(json);
}
if (author == null)
{
    Console.WriteLine($"Crawling catalog for author {authorId}");
    while (true)
    {
        pageIndex++;
        var authorPageFileName = $"{authorPath}/{pageIndex}.html";
        if (!File.Exists(authorPageFileName))
        {
            Console.WriteLine($"[DOWNLOADING] Catalog page {pageIndex}");
            await downloader.Download(authorUrl, authorPageFileName);
        }
        Console.WriteLine($"[PARSING] Catalog page {pageIndex}");
        using var authorPageStream = File.OpenRead(authorPageFileName);
        var authorPage = parser.ParseAuthorPage(authorPageStream);
        if (author == null)
        {
            author = new Author
            {
                Name = authorPage.Name
            };
            Console.WriteLine($"Author {authorId} identified as {author.Name}");
        }
        author.Pages.Add(authorPage);
        if (authorPage.NextUrl == null)
        {
            break;
        }
        authorUrl = domain + authorPage.NextUrl;
    }

    Console.WriteLine($"Crawling books");
    var bookCount = author.Pages.Sum(x => x.BookUrls.Count);
    var bookIndex = 0;
    var bookPath = $"{authorPath}/books";
    if (!Path.Exists(bookPath))
    {
        Directory.CreateDirectory(bookPath);
    }
    foreach (var authorPage in author.Pages)
    {
        foreach (var book in authorPage.BookUrls)
        {
            bookIndex++;
            var bookUrl = domain + book.Url;
            var bookId = parser.GetBookId(bookUrl);
            var bookPageFileNamePath = $"{bookPath}/{bookId}.html";
            if (!File.Exists(bookPageFileNamePath))
            {
                Console.WriteLine($"[DOWNLOADING] Book page {bookIndex}/{bookCount}");
                //Console.WriteLine($"[DOWNLOADING] Book page {bookId}");
                await downloader.Download(bookUrl, bookPageFileNamePath);
            }

            Console.WriteLine($"[PARSING] Book page {bookIndex}/{bookCount}");
            //Console.WriteLine($"[PARSING] Book page {bookId}");
            using var bookPageStream = File.OpenRead(bookPageFileNamePath);
            var bookPage = parser.ParseBookPage(bookPageStream);
            author.Books.Add(bookPage);
        }
    }

    Console.WriteLine($"[SAVING] Data for author {authorId}");
    var json = JsonSerializer.Serialize(author);
    File.WriteAllText(authorFileName, json);
}

var ebookPath = $"{authorPath}/ebooks";
if (!Path.Exists(ebookPath))
{
    Directory.CreateDirectory(ebookPath);
}

Console.WriteLine($"Found {author.Books.Count} books for author {author.Name}");
var filteredBooks = author.Books.Where(x => x.Language == language).ToList();
Console.WriteLine($"Found {filteredBooks.Count} books in language {language}");
filteredBooks = filteredBooks.Where(x => x.Urls.Any(link => link.Format.StartsWith(format, StringComparison.CurrentCultureIgnoreCase))).ToList();
Console.WriteLine($"Found {filteredBooks.Count} books in format {format}");

var filteredBookCount = filteredBooks.Count();
var filteredBookIndex = 0;

foreach (var book in filteredBooks)
{
    filteredBookIndex++;
    var link = book.Urls.First(x => x.Format.StartsWith(format, StringComparison.CurrentCultureIgnoreCase));
    var sanitizedName = fileUtils.SanitizeFileName(book.FullName);
    var ebookFileName = Path.Combine(ebookPath, sanitizedName + $" [{book.Id}]." + extension);
    if (File.Exists(ebookFileName))
    {
        Console.WriteLine($"[SKIPPING] {filteredBookIndex}/{filteredBookCount} - {book.Name}");
        continue;
    }
    var ebookUrl = domain + link.Url;
    Console.WriteLine($"[DOWNLOADING] {filteredBookIndex}/{filteredBookCount} - {book.Name}");
    await downloader.Download(ebookUrl, ebookFileName);
}

Console.WriteLine("Done");