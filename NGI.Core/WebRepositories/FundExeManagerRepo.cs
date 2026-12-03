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
    public class FundExeManagerRepo : IFundExeManager
    {
        protected GroupwareEntities _db;
        public FundExeManagerRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public void ChangePayStatus(string idKey, int payStatus, int auditAccountID, bool saveAudit) {
            _db.AccountID = auditAccountID;
            _db.SaveAudit = saveAudit;

            var chks = idKey.Split('_');
            long id = Convert.ToInt64(chks[1]);
            var toDay = DateTime.Now;

            switch (chks[0]) {
                case "egc":
                    var egc = _db.ExpGeneralCard.Find(id);
                    if (egc != null) {
                        var preData = egc.PayStatusStr;
                        egc.PayStatus = payStatus;
                        _db.Entry(egc).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalCardPayInfoHistory hist1 = new ApprovalCardPayInfoHistory { 
                            ExpGeneralCardID = egc.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = egc.PayStatusStr
                        };
                        _db.ApprovalCardPayInfoHistory.Add(hist1);
                        _db.SaveChanges();
                    }
                    break;
                case "eg":
                    var eg = _db.ExpGeneral.Find(id);
                    if (eg != null)
                    {
                        var preData = eg.PayStatusStr;
                        eg.PayStatus = payStatus;
                        _db.Entry(eg).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalGeneralPayInfoHistory hist2 = new ApprovalGeneralPayInfoHistory
                        {
                            ExpGeneralID = eg.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = eg.PayStatusStr
                        };
                        _db.ApprovalGeneralPayInfoHistory.Add(hist2);
                        _db.SaveChanges();
                    }
                    break;
                case "etb":
                    var etb = _db.ExpTaxBill.Find(id);
                    if (etb != null)
                    {
                        var preData = etb.PayStatusStr;
                        etb.PayStatus = payStatus;
                        _db.Entry(etb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalTaxPayInfoHistory hist3 = new ApprovalTaxPayInfoHistory
                        {
                            ExpTaxBillID = etb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = etb.PayStatusStr
                        };
                        _db.ApprovalTaxPayInfoHistory.Add(hist3);
                        _db.SaveChanges();
                    }
                    break;
                case "ectb":
                    var ectb = _db.ExpCustomerTaxBill.Find(id);
                    if (ectb != null)
                    {
                        var preData = ectb.PayStatusStr;
                        ectb.PayStatus = payStatus;
                        _db.Entry(ectb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalCustomerTaxPayInfoHistory hist4 = new ApprovalCustomerTaxPayInfoHistory
                        {
                            ExpCustomerTaxBillID = ectb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = ectb.PayStatusStr
                        };
                        _db.ApprovalCustomerTaxPayInfoHistory.Add(hist4);
                        _db.SaveChanges();
                    }
                    break;
                case "eetb":
                    var eetb = _db.ExpETaxBill.Find(id);
                    if (eetb != null)
                    {
                        var preData = eetb.PayStatusStr;
                        eetb.PayStatus = payStatus;
                        _db.Entry(eetb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalETaxPayInfoHistory hist5 = new ApprovalETaxPayInfoHistory
                        {
                            ExpETaxBillID = eetb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = eetb.PayStatusStr
                        };
                        _db.ApprovalETaxPayInfoHistory.Add(hist5);
                        _db.SaveChanges();
                    }
                    break;
                case "ep":
                    var ep = _db.ExpPrepayment.Find(id);
                    if (ep != null)
                    {
                        var preData = ep.PayStatusStr;
                        ep.PayStatus = payStatus;
                        _db.Entry(ep).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalPrePayInfoHistory hist6 = new ApprovalPrePayInfoHistory
                        {
                            ExpPrepaymentID = ep.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 1,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = ep.PayStatusStr
                        };
                        _db.ApprovalPrePayInfoHistory.Add(hist6);
                        _db.SaveChanges();
                    }
                    break;
            }
        }

        public void ChangeSelectedPayStatus(string[] idKeys, int payStatus, int auditAccountID, bool saveAudit) {
            _db.AccountID = auditAccountID;
            _db.SaveAudit = saveAudit;

            var toDay = DateTime.Now;

            foreach (var idKey in idKeys) {
                var chks = idKey.Split('_');
                long id = Convert.ToInt64(chks[1]);

                switch (chks[0])
                {
                    case "egc":
                        var egc = _db.ExpGeneralCard.Find(id);
                        if (egc != null)
                        {
                            var preData = egc.PayStatusStr;
                            egc.PayStatus = payStatus;
                            _db.Entry(egc).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalCardPayInfoHistory hist1 = new ApprovalCardPayInfoHistory
                            {
                                ExpGeneralCardID = egc.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = egc.PayStatusStr
                            };
                            _db.ApprovalCardPayInfoHistory.Add(hist1);
                        }
                        break;
                    case "eg":
                        var eg = _db.ExpGeneral.Find(id);
                        if (eg != null)
                        {
                            var preData = eg.PayStatusStr;
                            eg.PayStatus = payStatus;
                            _db.Entry(eg).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalGeneralPayInfoHistory hist2 = new ApprovalGeneralPayInfoHistory
                            {
                                ExpGeneralID = eg.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = eg.PayStatusStr
                            };
                            _db.ApprovalGeneralPayInfoHistory.Add(hist2);
                        }
                        break;
                    case "etb":
                        var etb = _db.ExpTaxBill.Find(id);
                        if (etb != null)
                        {
                            var preData = etb.PayStatusStr;
                            etb.PayStatus = payStatus;
                            _db.Entry(etb).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalTaxPayInfoHistory hist3 = new ApprovalTaxPayInfoHistory
                            {
                                ExpTaxBillID = etb.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = etb.PayStatusStr
                            };
                            _db.ApprovalTaxPayInfoHistory.Add(hist3);
                        }
                        break;
                    case "ectb":
                        var ectb = _db.ExpCustomerTaxBill.Find(id);
                        if (ectb != null)
                        {
                            var preData = ectb.PayStatusStr;
                            ectb.PayStatus = payStatus;
                            _db.Entry(ectb).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalCustomerTaxPayInfoHistory hist4 = new ApprovalCustomerTaxPayInfoHistory
                            {
                                ExpCustomerTaxBillID = ectb.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = ectb.PayStatusStr
                            };
                            _db.ApprovalCustomerTaxPayInfoHistory.Add(hist4);
                        }
                        break;
                    case "eetb":
                        var eetb = _db.ExpETaxBill.Find(id);
                        if (eetb != null)
                        {
                            var preData = eetb.PayStatusStr;
                            eetb.PayStatus = payStatus;
                            _db.Entry(eetb).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalETaxPayInfoHistory hist5 = new ApprovalETaxPayInfoHistory
                            {
                                ExpETaxBillID = eetb.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = eetb.PayStatusStr
                            };
                            _db.ApprovalETaxPayInfoHistory.Add(hist5);
                        }
                        break;
                    case "ep":
                        var ep = _db.ExpPrepayment.Find(id);
                        if (ep != null)
                        {
                            var preData = ep.PayStatusStr;
                            ep.PayStatus = payStatus;
                            _db.Entry(ep).State = EntityState.Modified;

                            //변경사항 히스토리 저장
                            ApprovalPrePayInfoHistory hist6 = new ApprovalPrePayInfoHistory
                            {
                                ExpPrepaymentID = ep.ID,
                                AccountID = auditAccountID,
                                RegDate = toDay,
                                ChangeData = 1,//1: 상태값변경, 2: 비고변경
                                PreData = preData,
                                NextData = ep.PayStatusStr
                            };
                            _db.ApprovalPrePayInfoHistory.Add(hist6);
                        }
                        break;
                }
            }
            _db.SaveChanges();
        }

        public void ChangePayRemark(string idKey, string payRemark, int auditAccountID, bool saveAudit) {
            _db.AccountID = auditAccountID;
            _db.SaveAudit = saveAudit;

            var chks = idKey.Split('_');
            long id = Convert.ToInt64(chks[1]);
            var toDay = DateTime.Now;

            switch (chks[0])
            {
                case "egc":
                    var egc = _db.ExpGeneralCard.Find(id);
                    if (egc != null)
                    {
                        var preData = egc.PayRemark;
                        if (string.IsNullOrEmpty(preData)) {
                            preData = "";
                        }
                        egc.PayRemark = payRemark;
                        _db.Entry(egc).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalCardPayInfoHistory hist1 = new ApprovalCardPayInfoHistory
                        {
                            ExpGeneralCardID = egc.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = egc.PayRemark
                        };
                        _db.ApprovalCardPayInfoHistory.Add(hist1);
                        _db.SaveChanges();
                    }
                    break;
                case "eg":
                    var eg = _db.ExpGeneral.Find(id);
                    if (eg != null)
                    {
                        var preData = eg.PayRemark;
                        if (string.IsNullOrEmpty(preData))
                        {
                            preData = "";
                        }

                        eg.PayRemark = payRemark;
                        _db.Entry(eg).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalGeneralPayInfoHistory hist2 = new ApprovalGeneralPayInfoHistory
                        {
                            ExpGeneralID = eg.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = eg.PayRemark
                        };
                        _db.ApprovalGeneralPayInfoHistory.Add(hist2);
                        _db.SaveChanges();
                    }
                    break;
                case "etb":
                    var etb = _db.ExpTaxBill.Find(id);
                    if (etb != null)
                    {
                        var preData = etb.PayRemark;
                        if (string.IsNullOrEmpty(preData))
                        {
                            preData = "";
                        }

                        etb.PayRemark = payRemark;
                        _db.Entry(etb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalTaxPayInfoHistory hist3 = new ApprovalTaxPayInfoHistory
                        {
                            ExpTaxBillID = etb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = etb.PayRemark
                        };
                        _db.ApprovalTaxPayInfoHistory.Add(hist3);
                        _db.SaveChanges();
                    }
                    break;
                case "ectb":
                    var ectb = _db.ExpCustomerTaxBill.Find(id);
                    if (ectb != null)
                    {
                        var preData = ectb.PayRemark;
                        if (string.IsNullOrEmpty(preData))
                        {
                            preData = "";
                        }

                        ectb.PayRemark = payRemark;
                        _db.Entry(ectb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalCustomerTaxPayInfoHistory hist4 = new ApprovalCustomerTaxPayInfoHistory
                        {
                            ExpCustomerTaxBillID = ectb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = ectb.PayRemark
                        };
                        _db.ApprovalCustomerTaxPayInfoHistory.Add(hist4);
                        _db.SaveChanges();
                    }
                    break;
                case "eetb":
                    var eetb = _db.ExpETaxBill.Find(id);
                    if (eetb != null)
                    {
                        var preData = eetb.PayRemark;
                        if (string.IsNullOrEmpty(preData))
                        {
                            preData = "";
                        }

                        eetb.PayRemark = payRemark;
                        _db.Entry(eetb).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalETaxPayInfoHistory hist5 = new ApprovalETaxPayInfoHistory
                        {
                            ExpETaxBillID = eetb.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = eetb.PayRemark
                        };
                        _db.ApprovalETaxPayInfoHistory.Add(hist5);
                        _db.SaveChanges();
                    }
                    break;
                case "ep":
                    var ep = _db.ExpPrepayment.Find(id);
                    if (ep != null)
                    {
                        var preData = ep.PayRemark;
                        if (string.IsNullOrEmpty(preData))
                        {
                            preData = "";
                        }

                        ep.PayRemark = payRemark;
                        _db.Entry(ep).State = EntityState.Modified;

                        //변경사항 히스토리 저장
                        ApprovalPrePayInfoHistory hist6 = new ApprovalPrePayInfoHistory
                        {
                            ExpPrepaymentID = ep.ID,
                            AccountID = auditAccountID,
                            RegDate = toDay,
                            ChangeData = 2,//1: 상태값변경, 2: 비고변경
                            PreData = preData,
                            NextData = ep.PayRemark
                        };
                        _db.ApprovalPrePayInfoHistory.Add(hist6);
                        _db.SaveChanges();
                    }
                    break;
            }

        }

        public List<ApprovalCardPayInfoHistory> GetApprovalCardPayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalCardPayInfoHistory.Where(m => m.ExpGeneralCardID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalGeneralPayInfoHistory> GetApprovalGeneralPayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalGeneralPayInfoHistory.Where(m => m.ExpGeneralID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalTaxPayInfoHistory> GetApprovalTaxPayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalTaxPayInfoHistory.Where(m => m.ExpTaxBillID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalCustomerTaxPayInfoHistory> GetApprovalCustomerTaxPayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalCustomerTaxPayInfoHistory.Where(m => m.ExpCustomerTaxBillID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalETaxPayInfoHistory> GetApprovalETaxPayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalETaxPayInfoHistory.Where(m => m.ExpETaxBillID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalPrePayInfoHistory> GetApprovalPrePayInfoHistoryByParentCode(long id) {
            var list = _db.ApprovalPrePayInfoHistory.Where(m => m.ExpPrepaymentID == id).OrderByDescending(m => m.RegDate).ToList();
            return list;
        }

        public List<ApprovalAttachment> GetApprovalAttachmentsByApprovalDocumentIDs(List<long> docIDs) {
            var filePaths = _db.ApprovalAttachment.Where(m => docIDs.Contains(m.ApprovalDocumentID)).OrderBy(m => m.ApprovalDocumentID).ThenBy(m => m.FileName).ToList();
            return filePaths;
        }


    }
}
