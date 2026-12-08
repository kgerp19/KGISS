using KGERP.Data.Models;
using KGERP.Service.Interface;
using KGERP.Service.ServiceModel;
using KGERP.Utility;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;

namespace KGERP.Service.Implementation
{
    public class CompanyUserMenuService : ICompanyUserMenuService
    {
        private readonly ERPEntities context;
        public CompanyUserMenuService(ERPEntities context)
        {
            this.context = context;
        }

        public List<CompanyUserMenuModel> GetCompanyUserMenus(string searchText)
        {
            if (string.IsNullOrEmpty(searchText))
            {
                return new List<CompanyUserMenuModel>();
            }

            else
            {
                // Query returns all columns needed for the Index list, including action flags
                IQueryable<CompanyUserMenuModel> queryable = context.Database.SqlQuery<CompanyUserMenuModel>(@"
                                                             select 
                                                             CompanyUserMenuId,
                                                             (select Name from Company where CompanyId=CompanyUserMenu.CompanyId) as CompanyName,
                                                             (select Name from CompanyMenu where CompanyMenuId=CompanyUserMenu.CompanyMenuId) as CompanyMenuName,
                                                             (select Name from CompanySubMenu where CompanySubMenuId=CompanyUserMenu.CompanySubMenuId) as CompanySubMenuName,
                                                             UserId, IsView, IsAdd, IsUpdate, IsDelete, IsActive
                                                              from CompanyUserMenu where UserId={0}", searchText.ToUpper()).AsQueryable();
                return queryable.Where(x => x.UserId.ToLower().Contains(searchText.ToLower())).ToList();
            }

        }

        // Filtered search: supports userId, companyId, menuId, subMenuId filters
        public List<CompanyUserMenuModel> GetCompanyUserMenus(string userId, int? companyId, int? menuId, int? subMenuId)
        {

            //var query = from um in context.CompanyUserMenus
            //            //join e in context.Employees on um.UserId.ToLower().Trim() equals e.EmployeeId.ToLower().Trim()
            //            join c in context.Companies on um.CompanyId equals c.CompanyId into cJoin
            //            from c in cJoin.DefaultIfEmpty()
            //            join m in context.CompanyMenus on um.CompanyMenuId equals m.CompanyMenuId into mJoin
            //            from m in mJoin.DefaultIfEmpty()
            //            join sm in context.CompanySubMenus on um.CompanySubMenuId equals sm.CompanySubMenuId into smJoin
            //            from sm in smJoin.DefaultIfEmpty()
            //            where m.IsWeb && sm.IsWeb && um.IsActive && c.IsActive && m.IsActive && sm.IsActive //&& e.Active
            //            select new CompanyUserMenuModel
            //            {
            //                CompanyUserMenuId = um.CompanyUserMenuId,
            //                CompanyId = um.CompanyId ?? 0,
            //                CompanyMenuId = um.CompanyMenuId,
            //                CompanySubMenuId = um.CompanySubMenuId,
            //                UserId = um.UserId,
            //                CompanyName = c != null ? c.Name : "",
            //                CompanyMenuName = m != null ? m.Name : "",
            //                CompanySubMenuName = sm != null ? sm.Name : "",
            //                IsView = um.IsView,
            //                IsAdd = um.IsAdd,
            //                IsUpdate = um.IsUpdate,
            //                IsDelete = um.IsDelete,
            //                IsActive = um.IsActive
            //            };


            var query = from um in context.CompanyUserMenus.AsNoTracking()
                        join e in context.Employees.AsNoTracking()
                            on um.UserId equals e.EmployeeId
                        join c in context.Companies.AsNoTracking()
                            on um.CompanyId equals c.CompanyId
                        join m in context.CompanyMenus.AsNoTracking()
                            on um.CompanyMenuId equals m.CompanyMenuId
                        join sm in context.CompanySubMenus.AsNoTracking()
                            on um.CompanySubMenuId equals sm.CompanySubMenuId
                        where um.IsActive
                              && e.Active
                              && c.IsActive
                              && m.IsActive && m.IsWeb
                              && sm.IsActive && sm.IsWeb
                        select new CompanyUserMenuModel
                        {
                            CompanyUserMenuId = um.CompanyUserMenuId,
                            CompanyId = um.CompanyId ?? 0,
                            CompanyMenuId = um.CompanyMenuId,
                            CompanySubMenuId = um.CompanySubMenuId,
                            UserId = um.UserId,
                            CompanyName = c.Name,
                            CompanyMenuName = m.Name,
                            CompanySubMenuName = sm.Name,
                            IsView = um.IsView,
                            IsAdd = um.IsAdd,
                            IsUpdate = um.IsUpdate,
                            IsDelete = um.IsDelete,
                            IsActive = um.IsActive
                        };

            // Apply filters only if provided
            if (!string.IsNullOrEmpty(userId))
                query = query.Where(x => x.UserId.Contains(userId));
            if (companyId.HasValue && companyId > 0)
                query = query.Where(x => x.CompanyId == companyId.Value);
            if (menuId.HasValue && menuId > 0)
                query = query.Where(x => x.CompanyMenuId == menuId.Value);
            if (subMenuId.HasValue && subMenuId > 0)
                query = query.Where(x => x.CompanySubMenuId == subMenuId.Value);

            return query.OrderBy(x => x.UserId).ThenBy(x => x.CompanyName).ToList();
        }

        public CompanyUserMenuModel GetCompanyUserMenu(int id=0)
        {
            if (id <= 0)
            {
                return new CompanyUserMenuModel() { IsActive = true };
            }
            CompanyUserMenu companyUserMenu = context.CompanyUserMenus.FirstOrDefault(x => x.CompanyUserMenuId == id);
            return ObjectConverter<CompanyUserMenu, CompanyUserMenuModel>.Convert(companyUserMenu);
        }



        public bool SaveCompanyUserMenu(long id, CompanyUserMenuModel model, out string message)
        {
            message = string.Empty;
            if (model == null)
            {
                throw new Exception("User Menu data missing!");
            }
            bool isMenuAlreadyAssign = context.CompanyUserMenus.Any(x => x.CompanyId == model.CompanyId && x.CompanyMenuId == model.CompanyMenuId && x.CompanySubMenuId == model.CompanySubMenuId && x.UserId.Equals(model.UserId) && x.CompanyUserMenuId != model.CompanyUserMenuId);

            if (isMenuAlreadyAssign)
            {
                message = "This menu has already assigned to user";
                return false;
            }
            CompanyUserMenu companyUserMenu = ObjectConverter<CompanyUserMenuModel, CompanyUserMenu>.Convert(model);
            if (id > 0)
            {
                companyUserMenu = context.CompanyUserMenus.FirstOrDefault(x => x.CompanyUserMenuId == id);
                if (companyUserMenu == null)
                {
                    throw new Exception("User Menu not found!");
                }
                companyUserMenu.ModifiedDate = DateTime.Now;
                companyUserMenu.ModifiedBy = System.Web.HttpContext.Current.User.Identity.Name;
            }

            else
            {

                companyUserMenu.CreatedBy = System.Web.HttpContext.Current.User.Identity.Name;
                companyUserMenu.CreatedDate = DateTime.Now;
            }

            companyUserMenu.CompanyId = model.CompanyId;
            companyUserMenu.CompanyMenuId = model.CompanyMenuId;
            companyUserMenu.CompanySubMenuId = model.CompanySubMenuId;
            companyUserMenu.UserId = model.UserId;

            // Business rule: if View is not allowed, Add/Update/Delete make no sense
            if (!model.IsView)
            {
                model.IsAdd = false;
                model.IsUpdate = false;
                model.IsDelete = false;
            }

            companyUserMenu.IsView = model.IsView;
            companyUserMenu.IsAdd = model.IsAdd;
            companyUserMenu.IsUpdate = model.IsUpdate;
            companyUserMenu.IsDelete = model.IsDelete;
            companyUserMenu.IsActive = model.IsActive;

            context.CompanyUserMenus.Add(companyUserMenu);
            context.Entry(companyUserMenu).State = companyUserMenu.CompanyUserMenuId == 0 ? EntityState.Added : EntityState.Modified;
            return context.SaveChanges() > 0;
        }

        public bool DeleteCompanyUserMenu(int? id)
        {
            CompanyUserMenu companyUserMenu = context.CompanyUserMenus.Find(id);
            if (companyUserMenu == null)
            {
                return false;
            }
            context.CompanyUserMenus.Remove(companyUserMenu);
            return context.SaveChanges() > 0;
        }


    }
}
