using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;

namespace SmallHax.GutenbergHelper.Logic
{
    public class Downloader
    {
        private readonly int _minDelay;
        private readonly int _maxDelay;
        private Random _random = new Random();
        private HttpClient _httpClient = new HttpClient();

        public Downloader(int minDelay = 0, int maxDelay = 0, string userAgent = null)
        {
            _minDelay = minDelay;
            _maxDelay = maxDelay;
            if (userAgent != null)
            {
                _httpClient.DefaultRequestHeaders.Add("User-Agent", userAgent);
            }
        }

        public async Task<Stream> Download(string url)
        {
            if (_maxDelay > 0)
            {
                var delay = _random.Next(_minDelay, _maxDelay);
                await Task.Delay(delay);
            }
            return await _httpClient.GetStreamAsync(url);
        }

        public async Task Download(string url, string fileName)
        {
            var stream = await Download(url);
            var destinationPath = Path.GetDirectoryName(fileName);
            if (!Directory.Exists(destinationPath))
            {
                Directory.CreateDirectory(destinationPath);
            }
            using (Stream file = File.Create(fileName))
            {
                stream.CopyTo(file);
            }
        }
    }
}
