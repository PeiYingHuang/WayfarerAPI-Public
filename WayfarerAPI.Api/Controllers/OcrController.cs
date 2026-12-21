using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WayfarerAPI.Application.Interfaces.Service;

namespace WayfarerAPI.Api.Controllers;

[Route("api/ocr")]
[Authorize]
public class OcrController : ApiControllerBase
{
    private readonly IOcrService _ocrService;
    private readonly ILogger<OcrController> _logger;

    public OcrController(IOcrService ocrService, ILogger<OcrController> logger)
    {
        _ocrService = ocrService;
        _logger = logger;
    }

    [HttpPost("receipt")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> ParseReceipt([FromForm] string? currency = null)
    {
        var files = Request.Form.Files;
        if (files == null || files.Count == 0)
            return ApiResult(false, "請上傳圖片");

        var images = new List<(byte[] Bytes, string MimeType)>();
        foreach (var file in files)
        {
            if (file == null || file.Length == 0)
                continue;

            using var ms = new MemoryStream();
            await file.CopyToAsync(ms);
            images.Add((ms.ToArray(), file.ContentType));
        }
        var result = await _ocrService.ParseReceiptAsync(images, currency);

        if (result.TotalAmount == 0m && result.Items.Count == 0)
            return ApiResult(false, "無法辨識收據內容");

    //    var result = new OcrReceiptDto
    //    {
    //        MerchantName = "樂天超市",
    //        ExpenseTime = "2026-08-23T20:52:00",
    //        TotalAmount = 158350.0m,
    //        Items = new List<OcrReceiptItemDto>
    //{
    //    new OcrReceiptItemDto
    //    {
    //        Name = "팔도 아리 모던누들",
    //        Quantity = 2.0m,
    //        Amount = 11960.0m,
    //        Discount = 2392.0m,
    //        Description = "八道 現代風味麵"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "오늘좋은 김자반",
    //        Quantity = 3.0m,
    //        Amount = 11970.0m,
    //        Discount = null, // 或省略不寫
    //        Description = "海苔酥"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "크라운 쮸니슨",
    //        Quantity = 1.0m,
    //        Amount = 1980.0m,
    //        Discount = null,
    //        Description = "Crown 零食"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "롯데 제로 크런치",
    //        Quantity = 2.0m,
    //        Amount = 11380.0m,
    //        Discount = null,
    //        Description = "樂天 零糖脆餅"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "HBAF 허니버터 아몬드",
    //        Quantity = 3.0m,
    //        Amount = 16470.0m,
    //        Discount = 4941.0m,
    //        Description = "HBAF 蜂蜜奶油杏仁"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "매일유업 너츠구미클",
    //        Quantity = 3.0m,
    //        Amount = 7200.0m,
    //        Discount = null,
    //        Description = "每日乳業 堅果軟糖"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "오뚜기 참기름",
    //        Quantity = 2.0m,
    //        Amount = 13760.0m,
    //        Discount = null,
    //        Description = "不倒翁 芝麻油"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "맥심 모카믹스",
    //        Quantity = 1.0m,
    //        Amount = 4780.0m,
    //        Discount = null,
    //        Description = "Maxim 摩卡咖啡隨身包"
    //    },
    //    new OcrReceiptItemDto
    //    {
    //        Name = "退稅",
    //        Quantity = 1.0m,
    //        Amount = -9000.0m,
    //        Discount = null,
    //        Description = "退稅"
    //    }
    //}
    //    };

        return ApiResult(result);
    }
}
