using NGI.Common.Enums;
using NGI.Core.Models;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ExpCustom9DocRepo : IExpCustom9Doc
    {
        protected AXDBEntities _db;
        protected GroupwareEntities _db2;
        public ExpCustom9DocRepo(AXDBEntities db, GroupwareEntities db2)
        {
            _db = db;
            _db2 = db2;
        }

        //2021-06-07 vendorname 없는 항목은 view 에서 조회하지 않도록 함
        public List<DT_EA_PAYMENTTRANS> GetDT_EA_PAYMENTTRANS(string requestkey, string dataarea)
        {
              var list = _db.DT_EA_PAYMENTTRANS.Where(m => m.REQUESTKEY == requestkey && m.DATAAREAID == dataarea && !string.IsNullOrEmpty(m.VENDORNAME)).OrderBy(m => m.TRANSRECID).ToList();

            return list;
        }
        //2021-06-07 vendorname 없는 항목은 view 에서 조회하지 않도록 함
        public List<DT_EA_PAYMENTDETAIL> GetDT_EA_PAYMENTDETAIL(string requestkey, long transrecid)
        {
            var list = _db.DT_EA_PAYMENTDETAIL.Where(m => m.REQUESTKEY == requestkey && m.TRANSRECID == transrecid && !string.IsNullOrEmpty(m.VENDORNAME)).OrderBy(m => m.DETAILRECID).ToList();

            return list;
        }
        public List<DT_EA_PAYMENTREQ> GetDT_EA_PAYMENTREQ(string requestkey, string dataarea)
        {
            var list = _db.DT_EA_PAYMENTREQ.Where(m => m.REQUESTKEY == requestkey && m.DATAAREAID == dataarea).OrderBy(m => m.REQUESTKEY).ToList();

            return list;
        }

        public int CheckValidationExpPaymentReq(string refNo,int accountID) {
            refNo = refNo.Trim();//공백제거

            int result = 0;
            var account = _db2.Account.Find(accountID);
            var toDay = DateTime.Now;
            
            if (string.IsNullOrEmpty(refNo)) {
                result = 1;

                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = accountID,
                    Name = account.AccountName,
                    WhenDate = toDay,
                    WhereString = "D365연동 지급기안서 REQUESTKEY : [" + refNo + "] 값없음오류",
                    DirectObject = (int)ServiceDirectObject.D365연동,
                    Act = (int)ServiceAct.시행,
                    LogLevel = 1,
                    IPAddress = ""
                };

                _db2.ServiceAudit.Add(audit);
                _db2.SaveChanges();

                return result;
            }

            var dep = _db.DT_EA_PAYMENTREQ.Where(m => m.REQUESTKEY == refNo && m.DATAAREAID == "DTIR").OrderBy(m => m.REQUESTKEY).FirstOrDefault();
            if (dep != null)
            {
                DateTime dateValue;
                if (!DateTime.TryParse(dep.REQUESTDATE, out dateValue))
                {
                    result = 1;
                    //날짜값 오류
                    ServiceAudit audit = new ServiceAudit
                    {
                        AccountID = accountID,
                        Name = account.AccountName,
                        WhenDate = toDay,
                        WhereString = "D365연동 지급기안서 REQUESTKEY : [" + refNo + "] 날짜값오류 :" + "[" + dep.REQUESTDATE + "]",
                        DirectObject = (int)ServiceDirectObject.D365연동,
                        Act = (int)ServiceAct.시행,
                        LogLevel = 1,
                        IPAddress = ""
                    };

                    _db2.ServiceAudit.Add(audit);
                    _db2.SaveChanges();
                    return result;
                }
                else {
                    ServiceAudit audit = new ServiceAudit
                    {
                        AccountID = accountID,
                        Name = account.AccountName,
                        WhenDate = toDay,
                        WhereString = "D365연동 지급기안서 REQUESTKEY : [" + refNo + "] 정상",
                        DirectObject = (int)ServiceDirectObject.D365연동,
                        Act = (int)ServiceAct.시행,
                        LogLevel = 1,
                        IPAddress = ""
                    };

                    _db2.ServiceAudit.Add(audit);
                    _db2.SaveChanges();
                }

                //ExpPaymentReq epre = new ExpPaymentReq
                //{
                //    DocumentID = adID,
                //    Dataareaid = dep.DATAAREAID,
                //    Journalnum = dep.JOURNALNUM,
                //    Requestkey = dep.REQUESTKEY,
                //    ReqDate = Convert.ToDateTime(dep.REQUESTDATE),
                //    Description = dep.DESCRIPTION,
                //    Createemployee = dep.CREATEEMPLOYEE,
                //    Businessarea = dep.BUSINESSAREA,
                //    Eadocno = "",
                //    Requestdate = dep.REQUESTDATE,
                //    Partition = dep.PARTITION,
                //    Recid = dep.RECID,
                //    Recversion = dep.RECVERSION,
                //    Modifieddatetime = dep.MODIFIEDDATETIME,
                //    Modifiedby = dep.MODIFIEDBY,
                //    Createddatetime = dep.CREATEDDATETIME,
                //    Createdby = dep.CREATEDBY
                //};
                //상기 저장로직이므로 값들을 체크 해봐야 한다?
            }
            else {
                //레코드없음 오류임 저장해야함
                result = 1;
                //해당키의 값이 D365에서 리턴되지 않았음
                ServiceAudit audit = new ServiceAudit
                {
                    AccountID = accountID,
                    Name = account.AccountName,
                    WhenDate = toDay,
                    WhereString = "D365연동 지급기안서 REQUESTKEY : [" + refNo + "] 레코드없음 오류",
                    DirectObject = (int)ServiceDirectObject.D365연동,
                    Act = (int)ServiceAct.시행,
                    LogLevel = 1,
                    IPAddress = ""
                };

                _db2.ServiceAudit.Add(audit);
                _db2.SaveChanges();

                return result;
            }

            return result;

        }


    }
}
