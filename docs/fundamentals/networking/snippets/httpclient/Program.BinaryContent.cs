using System.Net.Http.Headers;

static partial class Program
{
    // <binarycontent>
    static ByteArrayContent CreateBinaryContent(byte[] serialized)
    {
        var content = new ByteArrayContent(serialized);
        content.Headers.ContentType = new MediaTypeHeaderValue("application/octet-stream");
        return content;
    }
    // </binarycontent>
}
