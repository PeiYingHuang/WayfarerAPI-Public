using WayfarerAPI.Application.DTOs;

namespace WayfarerAPI.Application.Interfaces.Service;

public interface IOcrService
{
    Task<OcrReceiptDto> ParseReceiptAsync(IReadOnlyList<(byte[] Bytes, string MimeType)> images, string? contentType, string? currency = null);
}
