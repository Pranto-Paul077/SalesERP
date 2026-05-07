using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using Page.Application.DTOs;
using Page.Application.Interfaces;
using Page.Core.Entities;
using Page.Infrastructure.Data;

namespace Page.Infrastructure.Repositories
{
    public class SaleRepository : ISaleRepository
    {
        private readonly AppDbContext _context;

        public SaleRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddSale(Sale sale)
        {
            _context.Sales.Add(sale);
        }

        public void Save()
        {
            _context.SaveChanges();
        }

        public Sale GetById(int id)
        {
            return _context.Sales
                .Include("Items")
                .FirstOrDefault(x => x.Id == id);
        }


        public List<SaleSummaryDto> GetSalesSummary()
        {
            return _context.Database
                .SqlQuery<SaleSummaryDto>("SELECT * FROM vw_SalesSummary ORDER BY Id DESC")
                .ToList();
        }

       
        public List<SaleDetailsDto> GetSaleDetails(int id)
        {
            return _context.Database
                .SqlQuery<SaleDetailsDto>(
                    "EXEC sp_GetSaleDetails @SaleId",
                    new SqlParameter("@SaleId", id)
                )
                .ToList();
        } 

        public List<Sale> GetAllSales()
        {
            return _context.Sales
               .Include("Customer")
               .Include("Items.PackSize.Product")
               .OrderByDescending(x => x.Id)
               .ToList();
        }

        public void Delete(int id)
        {
            var sale = _context.Sales.Find(id);

            if (sale != null)
            {
                _context.Sales.Remove(sale);
            }
        }

        public List<Sale> GetAll()
        {
            return _context.Sales
                .Include("Customer")
                .Include("Items.PackSize.Product")
                .ToList();
        }

        public System.Data.Entity.DbContextTransaction BeginTransaction()
        {
            return _context.Database.BeginTransaction();
        }
    }
}