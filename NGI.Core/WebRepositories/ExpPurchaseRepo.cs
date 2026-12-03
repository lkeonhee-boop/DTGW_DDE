using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ExpPurchaseRepo : IExpPurchase
    {
        protected GroupwareEntities _db;
        public ExpPurchaseRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public List<ExpPurchaseRequestTemp> GetExpPurchaseRequestTemps(int accountID, int tempType) {
            var eprts = _db.ExpPurchaseRequestTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == tempType).OrderBy(m => m.ID).ToList();
            return eprts;
        }

        public void CustomAddExpPurchaseRequestTemp(int accountID) {
            var eta = _db.ExpTempAccount.Where(m => m.AccountID == accountID && m.TempType == 2).FirstOrDefault();
            var unitID = _db.ExpComCode.Where(m => m.ComGroup == "Unit" && m.ComName == "EA").Select(m => m.ID).FirstOrDefault();
            ExpPurchaseRequestTemp eprt = new ExpPurchaseRequestTemp { 
                TempAccountID = eta.ID,
                Name = "",
                Quantity = 0,
                UnitID = unitID,
                UnitAmo = 0,
                TotalAmo = 0
            };
            _db.ExpPurchaseRequestTemp.Add(eprt);
            _db.SaveChanges();
        }

        public void Custom3ChangeUnitAmoTemp(long eprtID, decimal unitAmo) {
            var eprt = _db.ExpPurchaseRequestTemp.Find(eprtID);
            if (eprt != null) {
                eprt.UnitAmo = unitAmo;
                var amo = eprt.Quantity * eprt.UnitAmo;
                eprt.TotalAmo = Math.Truncate(amo * 100) / 100;
                _db.Entry(eprt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void CustomDeleteExpPurchaseRequestTemp(long eprtID) {
            var eprt = _db.ExpPurchaseRequestTemp.Find(eprtID);
            if (eprt != null)
            {
                _db.ExpPurchaseRequestTemp.Remove(eprt);
                _db.SaveChanges();
            }
        }

        public void Custom3ChangeQuantity(long eprtID, decimal quantity) {
            var eprt = _db.ExpPurchaseRequestTemp.Find(eprtID);
            if (eprt != null)
            {
                eprt.Quantity = quantity;
                var amo = eprt.Quantity * eprt.UnitAmo;
                eprt.TotalAmo = Math.Truncate(amo * 100) / 100;
                _db.Entry(eprt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom3ChangeUnit(long eprtID, int unitID) {
            var eprt = _db.ExpPurchaseRequestTemp.Find(eprtID);
            if (eprt != null)
            {
                eprt.UnitID = unitID;
                _db.Entry(eprt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void Custom3ChangeName(long eprtID, string name) {
            var eprt = _db.ExpPurchaseRequestTemp.Find(eprtID);
            if (eprt != null)
            {
                eprt.Name = name;
                _db.Entry(eprt).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public List<ExpComCode> GetExpUnits() {
            var units = _db.ExpComCode.Where(m => m.ComGroup == "Unit").OrderBy(m => m.ComSortSeq).ToList();
            return units;
        }

        public int CheckValidationPurchaseRequest(int accountID) {
            int result = 0;
            //2 : 구매신청 기안서
            var eprts = _db.ExpPurchaseRequestTemp.Where(m => m.ExpTempAccount.AccountID == accountID && m.ExpTempAccount.TempType == 2).OrderBy(m => m.ID).ToList();
            //품명이 없는 경우 1, 수량이 없는 경우 2, 단가가 없는 경우 3 , 항목이 없는 경우 작성 가능함

            foreach (var item in eprts) {
                if (result == 0) {
                    if (string.IsNullOrEmpty(item.Name)) {
                        result = 1;
                        return result;
                    }

                    if (item.Quantity == 0)
                    {
                        result = 2;
                        return result;
                    }
                }
            }

            return result;
        }

        public List<ExpPurchaseRequest> GetExpPurchaseRequestsByDocCode(long docID) {
            var eprs = _db.ExpPurchaseRequest.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID).ToList();
            return eprs;
        }

        public ExpPurchaseRequestCondition GetExpPurchaseRequestConditionByDocCode(long docID) {
            var eprc = _db.ExpPurchaseRequestCondition.Where(m => m.ApprovalDocumentID == docID).FirstOrDefault();
            return eprc;
        }

        public ExpComCode GetExpComCodeByCode(int comCodeID) {
            var ecc = _db.ExpComCode.Find(comCodeID);
            return ecc;
        }

        public ExpCurrency GetExpCurrencyByCode(int expCurrencyID) {
            var ec = _db.ExpCurrency.Find(expCurrencyID);
            return ec;
        }

        public List<ExpComCode> GetExpComCodesByCodes(List<int> ids) {
            var eccs = _db.ExpComCode.Where(m => ids.Contains(m.ID)).ToList();
            return eccs;
        }


        

    }
}
