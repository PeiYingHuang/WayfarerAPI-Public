using WayfarerAPI.Application.DTOs;
using WayfarerAPI.Application.Extensions;
using WayfarerAPI.Application.Models;

namespace WayfarerAPI.Application.Mappings
{
    public static class ReceiptMappings
    {
        public static OcrReceiptDto ToDto(ReceiptModel receipt)
        {
            var receiptDto = new OcrReceiptDto() 
            {
                MerchantName = receipt.MerchantName,
                ExpenseTime = receipt.ConsumedAt.ToApiDateTime(),
                TotalAmount = receipt.TotalAmount
            };
            foreach(var i in receipt.Items)
            {
                receiptDto.Items.Add(new OcrReceiptItemDto()
                {
                    Name = i.Name,
                    Quantity = i.Quantity,
                    Amount = i.Amount,
                    Discount = i.Discount,
                    Description = i.Description ?? ""
                });
            }
            return receiptDto;
        }
    }
}
