namespace packrat.Models;

using System.Net;
using System.Net.Http;
using System;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using System.IO;
public class ProgressStreamContent : HttpContent
{
    private readonly Stream _source;
    private readonly IProgress<double> _progress;
    private readonly int _bufferSize;

    public ProgressStreamContent(Stream source, IProgress<double> progress, int bufferSize = 81920)
    {
        _source = source;
        _progress = progress;
        _bufferSize = bufferSize;
    }

    protected override async Task SerializeToStreamAsync(Stream stream, TransportContext? context)
    {
        var buffer = new byte[_bufferSize];
        long total = _source.Length;
        long sent = 0;
        int read;

        while ((read = await _source.ReadAsync(buffer)) > 0)
        {
            await stream.WriteAsync(buffer.AsMemory(0, read));
            sent += read;
            _progress.Report(total == 0 ? 100 : sent * 100.0 / total);
        }
    }

    protected override bool TryComputeLength(out long length)
    {
        length = _source.Length;
        return true;
    }
}