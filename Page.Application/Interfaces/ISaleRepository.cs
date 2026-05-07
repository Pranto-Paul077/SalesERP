using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Page.Application.DTOs;
using Page.Core.Entities;

namespace Page.Application.Interfaces
{
    public interface ISaleRepository
    {
        void AddSale(Sale sale);
        void Save();
        List<SaleSummaryDto> GetSalesSummary();
        List<SaleDetailsDto> GetSaleDetails(int id);

        Sale GetById(int id);
        List<Sale> GetAll();
        void Delete(int id);

        System.Data.Entity.DbContextTransaction BeginTransaction();
       
    }
}
