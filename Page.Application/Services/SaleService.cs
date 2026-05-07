using System;
using System.Collections.Generic;
using Page.Application.DTOs;
using Page.Core.Entities;
using Page.Core.Enums;

namespace Page.Application.Services
{
    public class SaleService
    {
        public Sale CreateSale(SaleDto dto)
        {
            var sale = new Sale
            {
                CustomerId = dto.CustomerId,
                PaymentMethod = (PaymentMethod)dto.PaymentMethod,
                Status = (OrderStatus)dto.Status,
                Date = DateTime.Now,
                Remark = dto.Remark,
                Items = new List<SaleItem>()
            };

            foreach (var item in dto.Items)
            {
                sale.Items.Add(new SaleItem
                {
                    PackSizeId = item.PackSizeId,
                    Quantity = item.Quantity,
                    UnitPrice = item.UnitPrice,
                    Total = item.Total,
                    Discount = item.Discount,
                    FinalTotal = item.FinalTotal
                });
            }

            return sale;
        }
    }
}