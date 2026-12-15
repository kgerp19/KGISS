using KGERP.Data.CustomModel;
using KGERP.Data.Models;
using KGERP.Service.Configuration;
using KGERP.Service.Interface;
using KGERP.Service.ServiceModel;
using KGERP.Services.Procurement;
using KGERP.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;

namespace KGERP.Service.Implementation
{
    public class ConvertedProductService : IConvertedProductService
    {
        private readonly ERPEntities context;
        private readonly AccountingService _accountingService;

        public ConvertedProductService(ERPEntities context, AccountingService accountingService)
        {
            this.context = context;
            _accountingService = accountingService;
        }

        public async Task<ConvertedProductModel> GetConvertedProducts(int companyId, DateTime? fromDate, DateTime? toDate)
        {
            ConvertedProductModel convertedProductModel = new ConvertedProductModel();
            convertedProductModel.CompanyId = companyId;
            convertedProductModel.DataList = await Task.Run(() => (from t1 in context.ConvertedProducts
                                                                   join t2 in context.Products on t1.ConvertFrom equals t2.ProductId
                                                                   join t3 in context.Products on t1.ConvertTo equals t3.ProductId
                                                                   where t1.CompanyId == companyId
                                                                   && t1.ConvertedDate >= fromDate
                                                                   && t1.ConvertedDate <= toDate
                                                                   select new ConvertedProductModel
                                                                   {
                                                                       InvoiceNo = t1.InvoiceNo,
                                                                       ConvertedDate = t1.ConvertedDate.Value,
                                                                       ConvertStatus = t1.ConvertStatus,
                                                                       ConvertedQty = t1.ConvertedQty,
                                                                       ToItem = t3.ProductName,
                                                                       FromItem = t2.ProductName,
                                                                       ConvertedProductId = t1.ConvertedProductId,
                                                                       CompanyId = t1.CompanyId,
                                                                       ConvertedUnitPrice = t1.ConvertedUnitPrice,
                                                                       ConvertFromUnitPrice = t1.ConvertFromUnitPrice,
                                                                       CreatedBy = t1.CreatedBy,
                                                                       IntegratedFrom = "ConvertedProducts"

                                                                   }).OrderByDescending(o => o.ConvertedDate).AsEnumerable());

            return convertedProductModel;

        }

        public List<ConvertedProductModel> GetConvertedProducts(DateTime? searchDate, string searchText, int companyId)
        {
            return context.Database.SqlQuery<ConvertedProductModel>("exec spGetConvertedProducts {0},{1},{2}", companyId, searchText, searchDate).OrderByDescending(x => x.ConvertedDate).ToList();
        }
        public async Task<ConvertedProductModel> GetConvertedProductById(int companyId, int convertedProductId)
        {
            ConvertedProductModel convertedProductModel = new ConvertedProductModel();
            if (convertedProductId > 0)
            {
                convertedProductModel = (from t1 in context.ConvertedProducts
                                         join t2 in context.Products on t1.ConvertFrom equals t2.ProductId
                                         join t3 in context.ProductSubCategories on t2.ProductSubCategoryId equals t3.ProductSubCategoryId
                                         join t4 in context.ProductCategories on t3.ProductCategoryId equals t4.ProductCategoryId

                                         join t5 in context.Products on t1.ConvertTo equals t5.ProductId
                                         join t6 in context.ProductSubCategories on t5.ProductSubCategoryId equals t6.ProductSubCategoryId
                                         join t7 in context.ProductCategories on t6.ProductCategoryId equals t7.ProductCategoryId
                                         where t1.CompanyId == companyId && t1.ConvertedProductId == convertedProductId

                                         select new ConvertedProductModel
                                         {
                                             IntegratedFrom = "ConvertedProduct",
                                             ConvertedDate = t1.ConvertedDate.Value,
                                             ConvertFrom = t1.ConvertFrom,
                                             ConvertTo = t1.ConvertTo,
                                             CompanyId = t1.CompanyId,
                                             ProductFromName = t4.Name + " " + t3.Name + " " + t2.ProductName,
                                             ProductToName = t7.Name + " " + t6.Name + " " + t5.ProductName,
                                             ConvertFromUnitPrice = t1.ConvertFromUnitPrice,
                                             ConvertedUnitPrice = t1.ConvertedUnitPrice,
                                             ConvertedQty = t1.ConvertedQty,
                                             ConvertFromAccountHeadId = t2.AccountingHeadId,
                                             ConvertToAccountHeadId = t5.AccountingHeadId,
                                             InvoiceNo = t1.InvoiceNo
                                         }).FirstOrDefault();
            }
            return convertedProductModel;
        }
        public async Task<ConvertedProductModel> GetConvertedProduct(int companyId, int convertedId)
        {
            string invoiceNo = string.Empty;
            if (convertedId <= 0)
            {
                IQueryable<ConvertedProduct> convertedProducts = context.ConvertedProducts
                    .Where(x => x.CompanyId == companyId);
                int count = convertedProducts.Count();
                if (count == 0)
                {
                    return new ConvertedProductModel()
                    {
                        InvoiceNo = GenerateSequenceNumber(0),
                        CompanyId = companyId,
                        ConvertedDate = DateTime.Now
                    };
                }

                convertedProducts = convertedProducts.Where(x => x.CompanyId == companyId)
                    .OrderByDescending(x => x.ConvertedProductId).Take(1);
                invoiceNo = convertedProducts.ToList().FirstOrDefault().InvoiceNo;
                string numberPart = invoiceNo.Substring(2, 6);
                int lastNumberPart = Convert.ToInt32(numberPart);
                invoiceNo = GenerateSequenceNumber(lastNumberPart);
                return new ConvertedProductModel()
                {
                    InvoiceNo = invoiceNo,
                    CompanyId = companyId,
                    ConvertedDate = DateTime.Now
                };

            }
            ConvertedProductModel model = new ConvertedProductModel();

            model = await Task.Run(() => (from t1 in context.ConvertedProducts
                                          join t2 in context.Products on t1.ConvertFrom equals t2.ProductId
                                          join t3 in context.ProductSubCategories on t2.ProductSubCategoryId equals t3.ProductSubCategoryId
                                          join t4 in context.ProductCategories on t3.ProductCategoryId equals t4.ProductCategoryId
                                          join t5 in context.Products on t1.ConvertTo equals t5.ProductId
                                          join t6 in context.ProductSubCategories on t5.ProductSubCategoryId equals t6.ProductSubCategoryId
                                          join t7 in context.ProductCategories on t6.ProductCategoryId equals t7.ProductCategoryId

                                          where t1.ConvertedProductId == convertedId
                                          && t1.CompanyId == companyId
                                          select new ConvertedProductModel
                                          {
                                              ProductFromName = t4.Name + " " + t3.Name + " " + t2.ProductName,
                                              ProductToName = t7.Name + " " + t6.Name + " " + t5.ProductName,
                                              CompanyId = t1.CompanyId,
                                              InvoiceNo = t1.InvoiceNo,
                                              ConvertedDate = t1.ConvertedDate.Value,
                                              ConvertedProductId = t1.ConvertedProductId,
                                              ConvertedQty = t1.ConvertedQty,
                                              ConvertFrom = t1.ConvertFrom,
                                              ConvertTo = t1.ConvertTo,
                                              ConvertStatus = t1.ConvertStatus,
                                              ConvertedUnitPrice = t1.ConvertedUnitPrice
                                          }

                ).FirstOrDefaultAsync());

            return model;
        }

        private string GenerateSequenceNumber(int lastReceivedNo)
        {
            int num = ++lastReceivedNo;
            return "CV" + num.ToString().PadLeft(6, '0');
        }

        public async Task<int> SaveConvertedProduct(ConvertedProductModel model)
        {
            ConvertedProduct objectToSave = await context.ConvertedProducts
                .SingleOrDefaultAsync(s => s.ConvertedProductId == model.ConvertedProductId);

            if (objectToSave == null)
            {
                objectToSave = new ConvertedProduct()
                {
                    CompanyId = model.CompanyId,
                    ConvertedDate = model.ConvertedDate,
                    ConvertFrom = model.ConvertFrom,
                    ConvertTo = model.ConvertTo,
                    InvoiceNo = model.InvoiceNo,
                    ConvertedQty = model.ConvertedQty,
                    ConvertedUnitPrice = model.ConvertedUnitPrice,
                    ConvertFromUnitPrice = model.ConvertFromUnitPrice,
                    CreatedBy = System.Web.HttpContext.Current.User.Identity.Name,
                    CreatedDate = DateTime.Now,
                    ConvertStatus = "P"
                };

                context.ConvertedProducts.Add(objectToSave);
                await context.SaveChangesAsync();
            }

            return objectToSave.ConvertedProductId;

        }
        public decimal GetStockckAvailableQuantity(int companyId, int productId, int stockFrom, string selectedDate)
        {
            //var sql = $"exec sp_FinishGoodStockByProductDepoWise '{selectedDate}',{companyId},{stockFrom},{productId}";
            //ProductCurrentStockModel data = context.Database.SqlQuery<ProductCurrentStockModel>(sql).FirstOrDefault();
            DateTime date = Convert.ToDateTime(selectedDate);
            var result = context.Database.SqlQuery<FeedFinishedProductStock>("Finished_Product_Wise_StockReport {0}, {1}, {2}", date, companyId, productId).FirstOrDefault();     
            return result.ClosingQty;
        }

        public async Task<bool> ChangeConvertStatus(int convertedProductId, int companyId, string convertStatus)

        {


            ConvertedProduct convertedProduct = context.ConvertedProducts.Where(x => x.ConvertedProductId == convertedProductId).FirstOrDefault();
            if (convertedProduct == null)
            {
                throw new Exception("Data not found!");
            }
            //var productPriceConvertFrom = context.ProductPrices
            //    .Where(q => q.PriceType == "TP"
            //    && q.ProductId == convertedProduct.ConvertFrom
            //    && q.CompanyId == companyId
            //    && q.PriceUpdatedDate <= convertedProduct.ConvertedDate)
            //    .OrderByDescending(o => o.PriceUpdatedDate)
            //    .FirstOrDefault();

            //decimal? ConvertFromPrice = productPriceConvertFrom.UnitPrice;

            //var productPriceConvertTo = context.ProductPrices
            //   .Where(q => q.PriceType == "TP"
            //   && q.ProductId == convertedProduct.ConvertTo
            //   && q.CompanyId == companyId
            //   && q.PriceUpdatedDate <= convertedProduct.ConvertedDate)
            //   .OrderByDescending(o => o.PriceUpdatedDate)
            //   .FirstOrDefault();
            //decimal? ConvertToPrice = productPriceConvertTo.UnitPrice;

            // decimal? convertedUnitPrice = context.Database.SqlQuery<decimal?>("exec spGetConvertedUnitPrice {0}", convertedProduct.ConvertFrom).FirstOrDefault();

            convertedProduct.ConvertStatus = convertStatus;
            //convertedProduct.ConvertFromUnitPrice = ConvertFromPrice ?? 0;
            //convertedProduct.ConvertedUnitPrice = ConvertToPrice ?? 0;
            convertedProduct.ApprovalDate = DateTime.Now;

            if (context.SaveChanges() > 0)
            {
                if (convertStatus.Equals("A"))
                {
                    //int noOfRowsAfftected = context.Database.ExecuteSqlCommand("exec spConvertProduct {0}", convertedProduct.ConvertedProductId);

                    var AccData = await GetConvertedProductById(companyId, convertedProduct.ConvertedProductId);
                    //ChangeFinishedItemCostingPrice(convertedProduct.ConvertedProductId, companyId, AccData.ConvertedDate);
                   await _accountingService.AccountingProductConvertPushFeed(companyId, AccData, (int)FeedJournalEnum.ProductConvertVoucher);
                    return true;
                }
            }
            return false;
        }

        private void ChangeFinishedItemCostingPrice(int convertedProductId, int companyId, DateTime date)
        {
            var convertedProducts = context.ConvertedProducts.Where(x => x.ConvertedProductId == convertedProductId).ToList();
            foreach (var item in convertedProducts)
            {
                var result = context.Database.SqlQuery<FeedFinishedProductStock>("Finished_Product_Wise_StockReport {0}, {1}, {2}", item.ConvertedDate, companyId, item.ConvertTo).FirstOrDefault();
                var product = context.Products.Find(result.ProductId);
                product.CostingPrice = result.ClosingRate;
                context.SaveChanges();
            }
        }


        public VmInventoryDetails GetLedgerInfoByFinishProduct2(VmInventoryDetails vmInventoryDetails)
        {
            List<VmInventoryDetails> tempList = new List<VmInventoryDetails>();
            VmInventoryDetails inventoryDetailsModel = new VmInventoryDetails();


            var DataList1 = (from t1 in context.MaterialReceiveDetails
                             join t3 in context.MaterialReceives on t1.MaterialReceiveId equals t3.MaterialReceiveId
                             join t2 in context.Products on t1.ProductId equals t2.ProductId
                             join t4 in context.ProductSubCategories on t2.ProductSubCategoryId equals t4.ProductSubCategoryId
                             join t5 in context.ProductCategories on t4.ProductCategoryId equals t5.ProductCategoryId
                             join t8 in context.PurchaseOrders  on t3.PurchaseOrderId equals t8.PurchaseOrderId
                             join t6 in context.Vendors on t8.SupplierId equals t6.VendorId 
                             join t7 in context.Employees on t3.ReceivedBy equals t7.Id into lEmp
                             from t7 in lEmp.DefaultIfEmpty()
                             where t1.ProductId == vmInventoryDetails.ProductFK && t1.IsActive == true && t3.IsActive && t3.IsSubmitted
                             select new VmInventoryDetails
                             {
                                 ProductFK = t2.ProductId,

                                 Date = t3.ReceivedDate.Value,
                                 Description = "Challan No: " + t3.ChallanNo + " - Receive No: " + t3.ReceiveNo + " - Supplier Name: " + t6.Name + " - Receive By: " + t7.Name,
                                 Debit = (double)(t1.StockInQty.Value * t1.StockInRate.Value),
                                 Credit = 0,
                                
                                 Balance = 0
                             }).Distinct().ToList();



            var DataList2 = (from t1 in context.IssueDetailInfoes
                             join t2 in context.Products on t1.RProductId equals t2.ProductId
                             join t4 in context.ProductSubCategories on t2.ProductSubCategoryId equals t4.ProductSubCategoryId
                             join t5 in context.ProductCategories on t4.ProductCategoryId equals t5.ProductCategoryId
                             join t3 in context.IssueMasterInfoes on t1.IssueMasterId equals t3.IssueMasterId
                             join t7 in context.Employees on t3.IssuedBy equals t7.Id into lEmp
                             from t7 in lEmp.DefaultIfEmpty()

                             where t1.RProductId == vmInventoryDetails.ProductFK && t1.IsActive==true && t3.IsActive && t3.IsSubmit
                             select new VmInventoryDetails
                             {
                                 ProductFK = t2.ProductId,

                                 Date = t3.IssueDate,


                                 Description = "Issue No : " + t3.IssueNo + " - Issued By: " + t7.Name,
                                 Debit = 0,
                                 Credit = t1.RMQ.Value * t1.CostingPrice,
                                 
                                 Balance = 0
                             }).Distinct().ToList();

           
            var DataList3 = (from t1 in context.PurchaseReturnDetails
                             join t2 in context.Products on t1.ProductId equals t2.ProductId
                             join t4 in context.ProductSubCategories on t2.ProductSubCategoryId equals t4.ProductSubCategoryId
                             join t5 in context.ProductCategories on t4.ProductCategoryId equals t5.ProductCategoryId
                             join t3 in context.PurchaseReturns on t1.PurchaseReturnId equals t3.PurchaseReturnId
                             join t6 in context.Vendors on t3.SupplierId equals t6.VendorId into lVen
                             from t6 in lVen.DefaultIfEmpty()
                             join t7 in context.Employees on t3.MaterialReceiveId equals t7.Id into lEmp
                             from t7 in lEmp.DefaultIfEmpty()
                             where t1.ProductId == vmInventoryDetails.ProductFK && t1.IsActive == true && t3.IsSubmited && t3.Active
                             select new VmInventoryDetails
                             {
                                 ProductFK = t2.ProductId,

                                 Date = t3.ReturnDate,
                                 Description = "Sale Return No : " + t3.ReturnNo + " - Supplier Name: " + t6.Name + " - Receive By: " + t7.Name,
                                 Debit = 0,
                                 Credit = (decimal)(t1.Qty.Value * t1.COGS),
                                 
                                 Balance = 0
                             }).Distinct().ToList();

            var DataList = DataList1.Union(DataList2).Union(DataList3).OrderBy(x => x.Date).ToList();


            var previuosBalanceTable = (from t in DataList
                                        where t.Date < vmInventoryDetails.FromDate
                                        select Convert.ToDecimal(t.Debit) - t.Credit ).ToList();

            var countForId = previuosBalanceTable.Count();
            var previuosBalance = (previuosBalanceTable).DefaultIfEmpty(0).Sum();

            var previuosBalanceTableCredit = (from t in DataList
                                              where t.Date < vmInventoryDetails.FromDate
                                              select t.Credit).DefaultIfEmpty(0).Sum();

            var previuosBalanceTableDebit = (from t in DataList
                                             where t.Date < vmInventoryDetails.FromDate
                                             select t.Debit).DefaultIfEmpty(0).Sum();

            var sortedV = (from t in DataList
                           where t.Date >= vmInventoryDetails.FromDate && t.Date <= vmInventoryDetails.ToDate
                           select new VmInventoryDetails
                           {
                               ProductFK = t.ProductFK,
                               ID = ++countForId,
                               Date = t.Date,
                               Description = t.Description,
                               Credit = t.Credit,
                               Debit = t.Debit,
                               Balance = 0
                           }).Distinct().ToList();

            var product = context.Products.Find(vmInventoryDetails.ProductFK);
            var productSubCategory = context.ProductSubCategories.Find(product.ProductSubCategoryId);
            var productCategories = context.ProductCategories.Find(productSubCategory.ProductCategoryId);

            var companies = context.Companies.Find(vmInventoryDetails.CompanyFK);


            vmInventoryDetails.Date = vmInventoryDetails.FromDate;
            vmInventoryDetails.Name = productCategories.Name + " " + productSubCategory.Name + " " + product.ProductName;
            vmInventoryDetails.Description = "Opening Balance";
            vmInventoryDetails.Debit = previuosBalanceTableDebit;
            vmInventoryDetails.Credit = previuosBalanceTableCredit;
            vmInventoryDetails.Balance = previuosBalance;
            vmInventoryDetails.CompanyAddress = companies.Address;
            vmInventoryDetails.CompanyName = companies.Name;
            vmInventoryDetails.CompanyPhone = companies.Phone;
            vmInventoryDetails.CompanyEmail = companies.Email;
            vmInventoryDetails.FromDate = vmInventoryDetails.FromDate;
            vmInventoryDetails.ToDate = vmInventoryDetails.ToDate;



            tempList.Add(vmInventoryDetails);

            foreach (var x in sortedV)
            {
                x.Balance = previuosBalance += Convert.ToDecimal(x.Debit) - x.Credit ;// x.Debit - x.Credit;
                x.Name = productCategories.Name + " " + productSubCategory.Name + " " + product.ProductName;
                tempList.Add(x);
            }


            vmInventoryDetails.DataList = tempList;

            return vmInventoryDetails;
        }

       


        public async Task<object> GetPromotionalProductById(string prefix, int CompanyId)
        {
            var ProductsQ = (from t1 in context.Products
                                     join t2 in context.ProductSubCategories on t1.ProductSubCategoryId equals t2.ProductSubCategoryId
                                     join t3 in context.ProductCategories on t2.ProductCategoryId equals t3.ProductCategoryId
                                     where t1.ProductType == "P" && t1.ProductName.Contains(prefix)
                                     select new
                                     {
                                         ProductId=t1.ProductId,
                                         ProductCategory=t3.Name, 
                                         ProductSubCategory=t2.Name,
                                         ProductName=t1.ProductName,
                                         CompanyId=CompanyId
                                     });

            if (CompanyId > 0)
            {
                ProductsQ = ProductsQ.Where(x => x.CompanyId == CompanyId);
            }

            var result = await ProductsQ
                .Select(x => new
                {
                    val = x.ProductId.ToString(),
                    label = x.ProductCategory + " " + x.ProductSubCategory + " " + x.ProductName
                })
                .OrderBy(x => x.label)
                .Take(50)
                .ToListAsync();

            return result;
        }
    }
}
