namespace DocFlow.Gateway.Api.Features.Documents
{
    public static class FileSignatures
    {
        private static readonly (string ContentType, string Extension, byte[] Magic)[] Known =
    [
        ("application/pdf", ".pdf", "%PDF-"u8.ToArray()),
        ("image/png", ".png", [0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A]),
        ("image/jpeg", ".jpg", [0xFF, 0xD8, 0xFF])
    ];

        public static (string ContentType, string Extension)? Detect(Stream stream)
        {
            Span<byte> header = stackalloc byte[8];
            var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
            stream.Position = 0;

            foreach (var (contentType, extension, magic) in Known)
            {
                if (read >= magic.Length && header[..magic.Length].SequenceEqual(magic))
                    return (contentType, extension);
            }

            return null;
        }
    }
}
