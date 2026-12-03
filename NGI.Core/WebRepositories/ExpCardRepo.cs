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
    public class ExpCardRepo : IExpCard
    {
        protected GroupwareEntities _db;
        public ExpCardRepo(GroupwareEntities db)
        {
            _db = db;
        }
       
        public IQueryable<ExpCard> GetExpCardsAll() {
            var cards = _db.ExpCard.OrderBy(m => m.CardNo).AsQueryable();
            return cards;
        }

        public int GetFirstExpCardID(string useType) {
            int firstID = 0;
            if (useType == "all")
            {
                firstID = _db.ExpCard.OrderBy(m => m.CardNo).Select(m => m.ID).FirstOrDefault();
            }
            else {
                var chk = false;
                if (useType == "yes") {
                    chk = true;
                }
                firstID = _db.ExpCard.Where(m => m.UseYn == chk).OrderBy(m => m.CardNo).Select(m => m.ID).FirstOrDefault();
            }
            return firstID;
        }

        public ExpCard GetExpCardByCode(int cardID) {
            var card = _db.ExpCard.Find(cardID);
            return card;
        }

        public IQueryable<ExpCardUser> GetExpCardUsersByCardID(int cardID) {
            var cardUsers = _db.ExpCardUser.Where(m => m.ExpCardID == cardID && m.UserType != 0).OrderByDescending(m => m.ID).AsQueryable();
            return cardUsers;
        }

        public List<ExpCustomer> GetExpCustomersByCodes(List<string> custCodes) {
            List<ExpCustomer> custs = new List<ExpCustomer>();
            foreach (var item in custCodes) {
                if (!string.IsNullOrEmpty(item)) { 
                    var cust = _db.ExpCustomer.Where(m => m.AccountNum == item).FirstOrDefault();
                    if (cust != null) {
                        custs.Add(cust);
                    }
                }
            }
            return custs;
        }

        public IQueryable<ExpCustomer> GetCustomerAll() {
            var custs = _db.ExpCustomer.OrderBy(m => m.AccountNum).AsQueryable();//2020-08-25 전자결재 지급 거래처 선택시 이름순 정렬 => VenderCode 순으로 변경
            return custs;
        }

        public List<ExpBankGroup> ExpBankGroupsByCodes(List<int?> bankCodes) {
            List<ExpBankGroup> banks = new List<ExpBankGroup>();
            foreach (var item in bankCodes)
            {
                if (item != null)
                {
                    var cust = _db.ExpBankGroup.Where(m => m.ID == (int)item).FirstOrDefault();
                    if (cust != null)
                    {
                        banks.Add(cust);
                    }
                }
            }
            return banks;
        }

        public void EditExpCard(ExpCard ec)
        {
            var chk = _db.ExpCard.Where(m => m.ID == ec.ID).FirstOrDefault();
            chk.UseYn = ec.UseYn;
            _db.Entry(chk).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void EditExpCardUser(ExpCardUser ecu) {
            var chk = _db.ExpCardUser.Where(m => m.ExpCardID == ecu.ExpCardID && m.UserType == 0).FirstOrDefault();
            if (chk != null)
            {
                chk.AccountID = ecu.AccountID;
                _db.Entry(chk).State = EntityState.Modified;
                _db.SaveChanges();
            }
            else {
                _db.ExpCardUser.Add(ecu);
                _db.SaveChanges();
            }
        }

        public void EditExpCardCustomer(ExpCardCustomer ecc) {
            var chk = _db.ExpCardCustomer.Where(m => m.ExpCardID == ecc.ExpCardID).FirstOrDefault();
            if (chk != null)
            {
                chk.ExpCustomerID = ecc.ExpCustomerID;
                _db.Entry(chk).State = EntityState.Modified;
                _db.SaveChanges();
            }
            else
            {
                _db.ExpCardCustomer.Add(ecc);
                _db.SaveChanges();
            }
        }

        public bool CheckDateExpCardUser(int expCardID, DateTime startDate, DateTime endDate) {
            bool result = false;

            //0: 소유자, 1: 사용자, 2: 작성자
            result = _db.ExpCardUser.Where(m => m.ExpCardID == expCardID && m.UserType == 1 && m.ExpCardUsePeriod.Where(p => (p.StartDate <= endDate && p.EndDate >= endDate) || (p.StartDate <= startDate && p.EndDate >= startDate) ).Any()).Any();
            //if (cardUser != null) {
            //    var useDate = cardUser.ExpCardUsePeriod.FirstOrDefault();
            //    if (useDate.EndDate >= startDate || useDate.EndDate >= endDate) {
            //        result = true;
            //    }
            //}

            return result;
        }

        public void AddExpCardUse(ExpCardUser ecu) {
            _db.ExpCardUser.Add(ecu);
            _db.SaveChanges();
        }

        public void GetDeleteExpCardUser(int cardUserID) {
            var ecur = _db.ExpCardUser.Find(cardUserID);
            if (ecur != null) {
                int writerID = ecur.ID + 1;
                _db.ExpCardUser.Remove(ecur);
                _db.SaveChanges();

                var ecur2 = _db.ExpCardUser.Find(writerID);
                if (ecur2 != null) {
                    _db.ExpCardUser.Remove(ecur2);
                    _db.SaveChanges();
                }
            }
        }


        //카드사용 리스트 등 관리에 필요 추가. 박상선
        public List<ExpComCode> GetComCode(string comGroup)
        {
            var coms = _db.ExpComCode.Where(m => m.ComGroup == comGroup).OrderBy(m => m.ComSortSeq).ToList();
            return coms;
        }

        public IQueryable<ExpCardUser> GetExpCardUsersAll()
        {
            var cardUsers = _db.ExpCardUser.Where(m => m.UserType != 0).OrderByDescending(m => m.ID).AsQueryable();
            return cardUsers;
        }

        public IQueryable<ExpCardApvList> GetExpCardApvList() {
            var list = _db.ExpCardApvList.OrderByDescending(m => m.AppDate).AsQueryable();
            return list;
        }

        public void ExpCardApvListChangeRemark(long ecalID, string remark) {
            var chk = _db.ExpCardApvList.Find(ecalID);
            if (chk != null) {
                chk.Remark = remark;
                _db.Entry(chk).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void ExpCardApvListChangeStatus(int status, long[] ecalIDs) {
            foreach (var id in ecalIDs) {
                var apv = _db.ExpCardApvList.Find(id);
                if (apv != null) {
                    apv.ApvStatus = status;
                    _db.Entry(apv).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

    }
}
