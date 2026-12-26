using System.Net;
using System.Text;
using System.Text.Json;
using AwesomeAssertions;

namespace AssemblyAI.IntegrationTests;

[TestClass]
public sealed class BorrowedInputTests
{

    private static HttpResponseMessage UploadResponse() => new(HttpStatusCode.OK)
    {
        Content = new StringContent(
            """{"upload_url":"https://example.com/uploaded"}""",
            Encoding.UTF8,
            "application/json"),
    };

    [TestMethod]
    public async Task Upload_BorrowedAudio_SendsExactRawBody()
    {
        var backing = new byte[200_011];
        for (var i = 0; i < backing.Length; i++)
        {
            backing[i] = (byte)(i * 17 % 241);
        }

        ReadOnlyMemory<byte> audio = backing.AsMemory(7, 150_001);
        byte[]? body = null;
        string? contentType = null;
        long? contentLength = null;
        Uri? requestUri = null;
        var handler = new StubHandler(async request =>
        {
            requestUri = request.RequestUri;
            contentType = request.Content!.Headers.ContentType?.MediaType;
            contentLength = request.Content.Headers.ContentLength;
            body = await request.Content.ReadAsByteArrayAsync();
            return UploadResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new AssemblyAIClient("test-key", httpClient);

        var response = await client.Files.UploadAsync(audio);

        response.UploadUrl.Should().Be("https://example.com/uploaded");
        requestUri!.AbsolutePath.Should().Be("/v2/upload");
        contentType.Should().Be("application/octet-stream");
        contentLength.Should().Be(audio.Length);
        body.Should().Equal(audio.ToArray());
    }

    [TestMethod]
    public async Task Upload_BorrowedAudio_ErrorResponse_ThrowsApiException()
    {
        var handler = new StubHandler(async request =>
        {
            _ = await request.Content!.ReadAsByteArrayAsync();
            return new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("""{"error":"bad audio"}"""),
            };
        });
        using var httpClient = new HttpClient(handler);
        using var client = new AssemblyAIClient("test-key", httpClient);

        Func<Task> act = async () =>
            await client.Files.UploadAsync(new byte[] { 9, 9, 9 }.AsMemory());

        var exception = await act.Should().ThrowAsync<ApiException>();
        exception.Which.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [TestMethod]
    public async Task Upload_BorrowedAudio_AllocationGuard_OneMiB()
    {
        var audio = new byte[1024 * 1024];
        for (var i = 0; i < audio.Length; i++)
        {
            audio[i] = (byte)(i % 251);
        }

        long receivedBytes = 0;
        var handler = new StubHandler(async request =>
        {
            await request.Content!.CopyToAsync(new CountingStream(
                count => receivedBytes += count));
            return UploadResponse();
        });
        using var httpClient = new HttpClient(handler);
        using var client = new AssemblyAIClient("test-key", httpClient);

        for (var i = 0; i < 3; i++)
        {
            await client.Files.UploadAsync(audio.AsMemory());
        }

        const int iterations = 10;
        var before = GC.GetTotalAllocatedBytes(precise: true);
        for (var i = 0; i < iterations; i++)
        {
            await client.Files.UploadAsync(audio.AsMemory());
        }

        var allocatedPerOp = (GC.GetTotalAllocatedBytes(precise: true) - before) / iterations;
        Console.WriteLine(
            $"Upload borrowed 1 MiB audio: {allocatedPerOp} B/op, " +
            $"body bytes per op: {receivedBytes / (iterations + 3)}");
        allocatedPerOp.Should().BeLessThan(64 * 1024);
    }


    private sealed class StubHandler(
        Func<HttpRequestMessage, Task<HttpResponseMessage>> respond) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
            => respond(request);
    }

    private sealed class CountingStream(Action<long> onWrite) : Stream
    {
        public override bool CanRead => false;
        public override bool CanSeek => false;
        public override bool CanWrite => true;
        public override long Length => throw new NotSupportedException();
        public override long Position
        {
            get => throw new NotSupportedException();
            set => throw new NotSupportedException();
        }

        public override void Flush()
        {
        }

        public override int Read(byte[] buffer, int offset, int count)
            => throw new NotSupportedException();

        public override long Seek(long offset, SeekOrigin origin)
            => throw new NotSupportedException();

        public override void SetLength(long value)
            => throw new NotSupportedException();

        public override void Write(byte[] buffer, int offset, int count)
            => onWrite(count);

        public override void Write(ReadOnlySpan<byte> buffer)
            => onWrite(buffer.Length);

        public override ValueTask WriteAsync(
            ReadOnlyMemory<byte> buffer,
            CancellationToken cancellationToken = default)
        {
            onWrite(buffer.Length);
            return ValueTask.CompletedTask;
        }
    }
}
