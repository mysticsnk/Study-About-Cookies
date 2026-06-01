using System.Net.Http;

class CachingExample
{
    static async Task Main()
    {
        using var client = new HttpClient();

        // 1. Перший запит
        var url = "https://httpbin.org/cache/3600";
        var response1 = await client.GetAsync(url);

        // 2. Отримайте заголовки
        var etag = response1.Headers.ETag?.Tag ?? "не знайдено";
        var lastModified = response1.Content.Headers.LastModified;
        var contentLength = response1.Content.Headers.ContentLength ?? 0;

        Console.WriteLine($"Перший запит:");
        Console.WriteLine($"  Status: {response1.StatusCode}");
        Console.WriteLine($"  Content-Length: {contentLength}");
        Console.WriteLine($"  ETag: {etag}");
        Console.WriteLine($"  Last-Modified: {lastModified}");

        // 3. Другий запит з Conditional Headers
        var request2 = new HttpRequestMessage(HttpMethod.Get, url);
        if (!etag.Equals("не знайдено"))
        {
            request2.Headers.IfNoneMatch.ParseAdd(etag);
        }
        if (lastModified.HasValue)
        {
            request2.Headers.IfModifiedSince = lastModified;
        }

        var response2 = await client.SendAsync(request2);

        Console.WriteLine($"\nДругий запит (з Conditional Headers):");
        Console.WriteLine($"  Status: {response2.StatusCode}");
        Console.WriteLine($"  Content-Length: {response2.Content.Headers.ContentLength ?? 0}");

        if (response2.StatusCode == System.Net.HttpStatusCode.NotModified)
        {
            Console.WriteLine("  ✓ Кешування працює! (304 Not Modified)");
        }
        else
        {
            Console.WriteLine("  ✗ Сервер повернув новий контент");
        }
    }
}