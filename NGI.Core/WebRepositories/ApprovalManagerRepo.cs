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
    public class ApprovalManagerRepo : IApprovalManager
    {
        protected GroupwareEntities _db;
        public ApprovalManagerRepo(GroupwareEntities db) { _db = db; }

        public int GetFirstCorporationID()
        {
            var firstID = 0;
            firstID = _db.ApprovalCorporation.OrderBy(m => m.Name).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public int GetFirstDocumentTypeID()
        {
            var firstID = 0;
            firstID = _db.ApprovalDocumentType.OrderBy(m => m.OrderNo).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<ApprovalCorporation> GetApprovalCorporationList(string flag)
        {
            if (flag == "use")
            {
                var list = _db.ApprovalCorporation.Where(m => m.StateFlag).OrderBy(m => m.Name).ToList();
                return list;
            }
            else
            {
                var list = _db.ApprovalCorporation.OrderBy(m => m.Name).ToList();
                return list;
            }

        }

        public ApprovalCorporation GetApprovalCorporationByCode(int corporationID)
        {
            var corporation = _db.ApprovalCorporation.Find(corporationID);
            return corporation;
        }

        public void AddApprovalCorporation(ApprovalCorporation ac, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalCorporation.Add(ac);
            _db.SaveChanges();
            if (ac.IsPriority)
            {
                var cors = _db.ApprovalCorporation.Where(m => m.ID != ac.ID).ToList();
                foreach (var cor in cors)
                {
                    cor.IsPriority = false;
                    _db.Entry(cor).State = EntityState.Modified;
                }
                _db.SaveChanges();
            }
        }

        public void EditApprovalCorporation(ApprovalCorporation ac, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(ac).State = EntityState.Modified;
            _db.SaveChanges();
            if (ac.IsPriority)
            {
                var cors = _db.ApprovalCorporation.Where(m => m.ID != ac.ID).ToList();
                foreach (var cor in cors)
                {
                    cor.IsPriority = false;
                    _db.Entry(cor).State = EntityState.Modified;
                }
                _db.SaveChanges();
            }
        }

        public void AddAccountToCorporation(int corporationID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ApprovalCorporationAccount.Where(m => m.ApprovalCorporationID == corporationID).ToList();
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.ApprovalCorporationAccount.Remove(ac);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ApprovalCorporationAccount pa = new ApprovalCorporationAccount
                    {
                        ApprovalCorporationID = corporationID,
                        AccountID = item
                    };
                    _db.ApprovalCorporationAccount.Add(pa);
                }
            }
            _db.SaveChanges();

        }



        public void CorporationAccount(int corporationID, string flag, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            if (flag == "all")
            {
                var accountIDs = _db.Account.Where(m => m.AccountGroup.IsAdmin == false && m.StateFlag).Select(m => m.ID).ToList();
                var preAccounts = _db.ApprovalCorporationAccount.Where(m => m.ApprovalCorporationID == corporationID).ToList();
                foreach (var item in accountIDs)
                {
                    if (!preAccounts.Where(m => m.AccountID == item).Any())
                    {
                        ApprovalCorporationAccount pa = new ApprovalCorporationAccount
                        {
                            ApprovalCorporationID = corporationID,
                            AccountID = item
                        };
                        _db.ApprovalCorporationAccount.Add(pa);
                    }
                }
                _db.SaveChanges();
            }
            else
            { //delete
                var preAccounts = _db.ApprovalCorporationAccount.Where(m => m.ApprovalCorporationID == corporationID).ToList();
                _db.ApprovalCorporationAccount.RemoveRange(preAccounts);
                _db.SaveChanges();
            }
        }





        public void DeleteAccountToCorporation(int corporationID, int accountID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var acas = _db.ApprovalCorporationAccount.Where(m => m.ApprovalCorporationID == corporationID && m.AccountID == accountID).ToList();
            _db.ApprovalCorporationAccount.RemoveRange(acas);
            _db.SaveChanges();
        }



        public ApprovalDocumentType GetApprovalDocumentTypeByCode(int documentTypeID)
        {
            var dt = _db.ApprovalDocumentType.Find(documentTypeID);
            return dt;
        }

        public List<ApprovalDocumentType> GetApprovalDocumentTypeAll()
        {
            var dts = _db.ApprovalDocumentType.OrderBy(m => m.OrderNo).ToList();
            return dts;
        }

        public List<ApprovalDocumentType> GetApprovalDocumentTypeUseAll()
        {
            var dts = _db.ApprovalDocumentType.Where(m => m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            return dts;
        }

        public ApprovalCorporation GetPriorityCorporation()
        {
            var ap = _db.ApprovalCorporation.Where(m => m.IsPriority).FirstOrDefault();
            return ap;
        }

        public List<ApprovalDocumentBaseNumber> GetDocumentBaseNumbers()
        {
            var numbers = _db.ApprovalDocumentBaseNumber.OrderBy(m => m.ID).ToList();
            if (numbers.Count() == 0)
            {
                ApprovalDocumentBaseNumber adbn1 = new ApprovalDocumentBaseNumber
                {
                    Name = "corporation",
                    IsCheck = false,
                    StringLength = 4,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn1);
                _db.SaveChanges();
                ApprovalDocumentBaseNumber adbn2 = new ApprovalDocumentBaseNumber
                {
                    Name = "department",
                    IsCheck = true,
                    StringLength = 2,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn2);
                _db.SaveChanges();
                ApprovalDocumentBaseNumber adbn3 = new ApprovalDocumentBaseNumber
                {
                    Name = "document",
                    IsCheck = true,
                    StringLength = 2,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn3);
                _db.SaveChanges();
                ApprovalDocumentBaseNumber adbn4 = new ApprovalDocumentBaseNumber
                {
                    Name = "year",
                    IsCheck = false,
                    StringLength = 4,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn4);
                _db.SaveChanges();
                ApprovalDocumentBaseNumber adbn5 = new ApprovalDocumentBaseNumber
                {
                    Name = "month",
                    IsCheck = true,
                    StringLength = 2,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn5);
                _db.SaveChanges();
                ApprovalDocumentBaseNumber adbn6 = new ApprovalDocumentBaseNumber
                {
                    Name = "number",
                    IsCheck = true,
                    StringLength = 4,
                    Separator = 0
                };
                _db.ApprovalDocumentBaseNumber.Add(adbn6);
                _db.SaveChanges();

                var reNumbers = _db.ApprovalDocumentBaseNumber.OrderBy(m => m.ID).ToList();
                return reNumbers;
            }
            else
            {
                return numbers;
            }


        }

        public void ChangeSortingDocumentType(int currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var dts = _db.ApprovalDocumentType.OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var item in dts)
            {
                if (i == newOrderNo)
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                    else
                    {
                        i = i + 1;
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }

                }
                else
                {
                    if (item.ID == currentID)
                    {
                        item.OrderNo = newOrderNo;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    else
                    {
                        item.OrderNo = i;
                        _db.Entry(item).State = EntityState.Modified;
                        i = i + 1;
                    }
                }
            }
            _db.SaveChanges();
        }

        public void ChangeBaseDocumentNumber(string[] baseNumbers, int baseNumDigit, int baseSeparator, bool saveAudit, int auditAccountID)
        {
            var numbers = _db.ApprovalDocumentBaseNumber.OrderBy(m => m.ID).ToList();
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<string> baseNumberList = new List<string>();
            if (baseNumbers != null)
            {
                baseNumberList = new List<string>(baseNumbers);
            }

            foreach (var item in numbers)
            {
                var chk = baseNumberList.Where(m => m == item.Name).Any();
                if (chk)
                {
                    item.IsCheck = true;
                }
                else
                {
                    item.IsCheck = false;
                }

                if (item.Name == "number")
                {
                    item.IsCheck = true;
                    item.StringLength = baseNumDigit;
                }

                item.Separator = baseSeparator;
                _db.Entry(item).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void ChangeDocumentTypeNumber(int documentTypeID, string[] numbers, int numDigit, int separator, bool saveAudit, int auditAccountID)
        {
            var docType = _db.ApprovalDocumentType.Find(documentTypeID);
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<string> numberList = new List<string>();
            if (numbers != null)
            {
                numberList = new List<string>(numbers);
            }

            docType.DNo1 = numberList.Where(m => m == "corporation").Any();
            docType.DNo2 = numberList.Where(m => m == "department").Any();
            docType.DNo3 = numberList.Where(m => m == "document").Any();
            docType.DNo4 = numberList.Where(m => m == "year").Any();
            docType.DNo5 = numberList.Where(m => m == "month").Any();
            docType.Separator = separator;
            docType.DocumentNo = numDigit;

            _db.Entry(docType).State = EntityState.Modified;
            _db.SaveChanges();

        }

        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        public void ChangeSecurityType(int documentTypeID, int securityType, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var docType = _db.ApprovalDocumentType.Find(documentTypeID);
            docType.SecurityType = securityType;

            _db.Entry(docType).State = EntityState.Modified;
            _db.SaveChanges();
        }

        //2022-05-26 : 문서별 보안타입 기본값 설정 기능 추가
        public void ChangeIsFixed(int documentTypeID, bool isFixed, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var docType = _db.ApprovalDocumentType.Find(documentTypeID);
            docType.IsFixed = isFixed;

            _db.Entry(docType).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void AddAccountToAgreement(int documentTypeID, int corporationID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.ApprovalType == 2 && m.CorporationID == corporationID).ToList();
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.ApprovalForceAccount.Remove(ac);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ApprovalForceAccount pa = new ApprovalForceAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        ApprovalType = 2,//5:결재완료 1:참조 2:합의 4:결재
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalForceAccount.Add(pa);
                }
            }
            _db.SaveChanges();
        }
        public void DeleteAllAccountToAgreement(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 4:결재
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.ApprovalType == 2 && m.CorporationID == corporationID).ToList();
            _db.ApprovalForceAccount.RemoveRange(preAccounts);
            _db.SaveChanges();
        }

        public void DeleteAccountToAgreement(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var acas = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.AccountID == accountID && m.ApprovalType == 2 && m.CorporationID == corporationID).ToList();
            _db.ApprovalForceAccount.RemoveRange(acas);
            _db.SaveChanges();
        }

        public void AddAccountToRefference(int documentTypeID, int[] idKey, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.ApprovalType == 1 && m.CorporationID == corporationID).ToList();
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.ApprovalForceAccount.Remove(ac);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ApprovalForceAccount pa = new ApprovalForceAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        ApprovalType = 1,//5:결재완료 1:참조 2:합의 4:결재
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalForceAccount.Add(pa);
                }
            }
            _db.SaveChanges();
        }
        public void DeleteAllAccountToRefference(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 4:결재
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.ApprovalType == 1 && m.CorporationID == corporationID).ToList();
            _db.ApprovalForceAccount.RemoveRange(preAccounts);
            _db.SaveChanges();
        }
        public void DeleteAccountToRefference(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 4:결재
            var acas = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.AccountID == accountID && m.ApprovalType == 1 && m.CorporationID == corporationID).ToList();
            _db.ApprovalForceAccount.RemoveRange(acas);
            _db.SaveChanges();
        }

        public void AddAccountToApproval(int documentTypeID, int corporationID, int[] idKey, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType == 4 || m.ApprovalType == 5) && m.CorporationID == corporationID).ToList();
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.ApprovalForceAccount.Remove(ac);
                }
            }

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ApprovalForceAccount pa = new ApprovalForceAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        ApprovalType = 4,//5:결재완료 1:참조 2:합의 4:결재
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalForceAccount.Add(pa);
                }
            }
            _db.SaveChanges();
        }

        public void AddAccountToApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);
            List<int> OrderNos = new List<int>(idNumber);

            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType != 1) && m.CorporationID == corporationID).ToList();
            // _db.ApprovalForceAccount2.RemoveRange(preAccounts);
            foreach (var ac in preAccounts)
            {
                if (!accountIDs.Where(m => m == ac.AccountID).Any())
                {
                    _db.ApprovalForceAccount.Remove(ac);
                }

            }
            int i = 0;
            int ApprovalTypes = 4;
            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    //if ((i + 1) == accountIDs.Count)
                    //{
                    //    ApprovalTypes = 5;//5:결재완료 1:참조 2:합의 4:결재
                    //}
                    ApprovalForceAccount pa = new ApprovalForceAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        OrderNo = OrderNos[i],
                        ApprovalType = ApprovalTypes,
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalForceAccount.Add(pa);

                }
                else
                {
                    foreach (var ac in preAccounts)
                    {
                        if (ac.ApprovalType == 5)
                        {
                            ac.ApprovalType = 4;
                            _db.Entry(ac).State = EntityState.Modified;
                        }
                    }

                }
                i++;
            }
            _db.SaveChanges();
        }


        public void ChangeEndApproval2(int documentTypeID, int corporationID, int[] idKey, int[] idNumber, int[] arrapprovalTypes, bool saveAudit, int auditAccountID)
        {
            bool saveAudit1 = saveAudit;
            _db.SaveAudit = saveAudit1;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);
            List<int> OrderNos = new List<int>(idNumber);
            List<int> iarrapprovalType = new List<int>(arrapprovalTypes);
            int i = 0;
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType != 1) && m.CorporationID == corporationID).ToList();

            foreach (var item in accountIDs)
            {
                foreach (var ac in preAccounts)
                {

                    //5:결재완료 1:참조 2:합의 4:결재

                    if (ac.AccountID == accountIDs[i])
                    {

                        ac.OrderNo = OrderNos[i];


                        //if ((i + 1) == accountIDs.Count)
                        //{
                        //    ac.ApprovalType = 5;//5:결재완료 1:참조 2:합의 4:결재
                        //}
                        //else
                        //{
                            if (iarrapprovalType[i] == 5)
                            {
                                ac.ApprovalType = 4;
                            }
                            else
                            {
                                ac.ApprovalType = iarrapprovalType[i];
                            }
                        //}
                    }

                    _db.Entry(ac).State = EntityState.Modified;

                }
                i++;
            }

            _db.SaveChanges();
        }

        public void ChangeApprovalType(int documentTypeID, int corporationID, int chgAccountID, int chgApprovalType, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType != 1) && m.CorporationID == corporationID).ToList();
            foreach (var ac in preAccounts)
            {
                //5:결재완료 1:참조 2:합의 4:결재
                if (ac.AccountID == chgAccountID)
                {
                    ac.ApprovalType = chgApprovalType;
                    _db.Entry(ac).State = EntityState.Modified;
                }
            }
            _db.SaveChanges();
        }

        public void DeleteAccountToApproval2(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 3:검토 4:결재
            var acas = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.AccountID == accountID && (m.ApprovalType != 1) && m.CorporationID == corporationID).ToList();
            foreach (var acc in acas)
            {
                if (acc.ApprovalType == 6)
                {
                    var apa = _db.ApprovalParallelAccount.Where(m => m.GroupID == acc.AccountID && m.ApprovalDocumentTypeID == acc.ApprovalDocumentTypeID && m.CorporationID == acc.CorporationID).ToList();
                    _db.ApprovalParallelAccount.RemoveRange(apa);
                    _db.SaveChanges();
                }
            }
            _db.ApprovalForceAccount.RemoveRange(acas);
            _db.SaveChanges();

            //결재순서 UPDATE
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType != 1) && m.CorporationID == corporationID).OrderBy(m => m.OrderNo).ToList();
            int i = 1;
            foreach (var ac in preAccounts)
            {
                //5:결재완료 1:참조 2:합의 4:결재
                //if (i == preAccounts.Count)
                //{
                //    ac.ApprovalType = 5;//5:결재완료 1:참조 2:합의 4:결재
                //}
                ac.OrderNo = i;
                _db.Entry(ac).State = EntityState.Modified;
                i++;
            }
            _db.SaveChanges();
        }


        public void AddAccountParallel(int documentTypeID, int corporationID, int[] idKey, int grpID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>(idKey);

            var preAccounts = _db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.CorporationID == corporationID && m.GroupID == grpID).ToList();
            // _db.ApprovalForceAccount2.RemoveRange(preAccounts);
            //foreach (var ac in preAccounts)
            //{
            //    if (!accountIDs.Where(m => m == ac.AccountID).Any())
            //    {
            //        _db.ApprovalParallelAccount.Remove(ac);
            //    }
            //}

            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {
                    ApprovalParallelAccount pa = new ApprovalParallelAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        GroupID = grpID,
                        IsForce = false,
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalParallelAccount.Add(pa);

                }
            }
            _db.SaveChanges();
        }

        public void AddAccountToApprovalDept(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            List<int> accountIDs = new List<int>();
            int IntaccountID = 0;
            //검토그룹 "15" 확인필요~!!
            var accountDept = _db.Account.Where(m => m.AccountGroupID == 15).OrderBy(m => m.ID).ToList();

            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType != 1) && m.CorporationID == corporationID).OrderBy(m => m.OrderNo).ToList();

            var preAccounts2 = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType == 6) && m.CorporationID == corporationID).OrderBy(m => m.AccountID).ToList();
            // _db.ApprovalForceAccount2.RemoveRange(preAccounts);
            foreach (var ac in accountDept)
            {
                int IntCnt = preAccounts2.Where(m => m.AccountID == ac.ID).Count();
                if (IntCnt == 0)
                {
                    IntaccountID = ac.ID;
                    break;
                }
            }
            if (IntaccountID == 0)
            {
                return;
            }
            //int IntCnt = preAccounts2.Count();
            //if(IntCnt > 0)
            //{ 
            //    var DeptId = preAccounts2.LastOrDefault();                  
            //     IntaccountID = DeptId.AccountID + 1;
            //}

            accountIDs.Add(IntaccountID);

            int ApprovalTypes = 6;
            foreach (var item in accountIDs)
            {
                if (!preAccounts.Where(m => m.AccountID == item).Any())
                {

                    ApprovalForceAccount pa = new ApprovalForceAccount
                    {
                        ApprovalDocumentTypeID = documentTypeID,
                        AccountID = item,
                        OrderNo = 1,
                        ApprovalType = ApprovalTypes,
                        CorporationID = corporationID //전체:0 사업부:1~
                    };
                    _db.ApprovalForceAccount.Add(pa);

                }
            }
            int i = 2;
            foreach (var ac in preAccounts)
            {
                ac.OrderNo = i;
                _db.Entry(ac).State = EntityState.Modified;
                i++;
            }
            _db.SaveChanges();
        }

        public void ChangeAccountParallel(int documentTypeID, int endAccountID, bool saveAudit, int auditAccountID, bool isForce)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType == 4 || m.ApprovalType == 5)).ToList();
            foreach (var ac in preAccounts)
            {
                //5:결재완료 1:참조 2:합의 4:결재
                if (ac.AccountID == endAccountID)
                {
                    ac.ApprovalType = 5;
                }
                else
                {
                    ac.ApprovalType = 4;
                }
                _db.Entry(ac).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void DeleteAllAccountToApproval(int documentTypeID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 3:검토 4:결재
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.ApprovalType != 1 && m.CorporationID == corporationID).ToList();
            foreach (var acc in preAccounts)
            {
                if (acc.ApprovalType == 6)
                {
                    var apa = _db.ApprovalParallelAccount.Where(m => m.GroupID == acc.AccountID && m.ApprovalDocumentTypeID == acc.ApprovalDocumentTypeID && m.CorporationID == acc.CorporationID).ToList();
                    _db.ApprovalParallelAccount.RemoveRange(apa);
                    _db.SaveChanges();
                }
            }
            _db.ApprovalForceAccount.RemoveRange(preAccounts);
            _db.SaveChanges();
        }
        public void DeleteAccountToApproval(int documentTypeID, int accountID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 4:결재
            var acas = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.AccountID == accountID && (m.ApprovalType == 4 || m.ApprovalType == 5) && m.CorporationID == corporationID).ToList();
            _db.ApprovalForceAccount.RemoveRange(acas);
            _db.SaveChanges();
        }

        public void DeleteAccountToParalle(int documentTypeID, int groupID, int accountID, int corporationID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            //5:결재완료 1:참조 2:합의 4:결재
            var acas = _db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.AccountID == accountID && m.GroupID == groupID && m.CorporationID == corporationID).ToList();
            _db.ApprovalParallelAccount.RemoveRange(acas);
            _db.SaveChanges();
        }

        public void ChangeEndApproval(int documentTypeID, int endAccountID, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var preAccounts = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && (m.ApprovalType == 2 || m.ApprovalType == 4 || m.ApprovalType == 5)).ToList();
            foreach (var ac in preAccounts)
            {
                //5:결재완료 1:참조 2:합의 4:결재
                if (endAccountID == 0)
                {
                    if (ac.ApprovalType == 5)
                    {
                        ac.ApprovalType = 4;
                    }
                }
                else
                {
                    if (ac.AccountID == endAccountID)
                    {
                        ac.ApprovalType = 5;
                    }

                }
                _db.Entry(ac).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }

        public void ChangeForceApprovalParalle(int documentTypeID, int pGroupId, int endAccountID, int iForce, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var preAccounts = _db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == documentTypeID && m.GroupID == pGroupId).ToList();
            foreach (var ac in preAccounts)
            {
                //5:결재완료 1:참조 2:합의 4:결재
                if (ac.AccountID == endAccountID)
                {
                    if (iForce == 1)
                    {
                        ac.IsForce = true;
                    }
                    else
                    {
                        ac.IsForce = false;
                    }
                }
                _db.Entry(ac).State = EntityState.Modified;
            }
            _db.SaveChanges();
        }
        public void ChangeIsSign(int documentTypeID, bool isSign, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var dt = _db.ApprovalDocumentType.Find(documentTypeID);
            dt.IsSign = isSign;
            _db.Entry(dt).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void ChangeAppLine(int documentTypeID, int appLine, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            var dt = _db.ApprovalDocumentType.Find(documentTypeID);
            dt.AppLineType = appLine;
            _db.Entry(dt).State = EntityState.Modified;
            _db.SaveChanges();
        }
        public void AddApprovalDocumentType(ApprovalDocumentType document, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalDocumentType.Add(document);
            _db.SaveChanges();
        }

        public void EditApprovalDocumentType(ApprovalDocumentType document, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(document).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public int GetMaxOrderNoByDocumentType()
        {
            int maxOrderNo = 1;
            maxOrderNo = maxOrderNo + _db.ApprovalDocumentType.DefaultIfEmpty().Max(p => p == null ? 0 : p.OrderNo);
            return maxOrderNo;
        }

        public ApprovalAlert GetApprovalAlertByAccountID(int accountID)
        {
            var aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (aa == null)
            {
                ApprovalAlert approvalAlert = new ApprovalAlert
                {
                    AccountID = accountID,
                    IsMail = true,
                    IsMessage = true,
                    IsMail2 = true,
                    IsMessage2 = true,
                    IsMail3 = true,
                    IsMessage3 = true,
                    IsMail4 = true,
                    IsMessage4 = true,
                    IsMail5 = true,
                    IsMessage5 = true
                };

                _db.ApprovalAlert.Add(approvalAlert);
                _db.SaveChanges();
                aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
            }
            return aa;
        }

        public void ChangeApprovalAlert(bool isMail, bool isMessage, int appType, int accountID, bool saveAudit, int auditAccountID)
        {
            var aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (aa != null)
            {
                switch (appType)
                {
                    case 1:
                        aa.IsMessage = isMessage;
                        aa.IsMail = isMail;
                        break;
                    case 2:
                        aa.IsMessage2 = isMessage;
                        aa.IsMail2 = isMail;
                        break;
                    case 3:
                        aa.IsMessage3 = isMessage;
                        aa.IsMail3 = isMail;
                        break;
                    case 4:
                        aa.IsMessage4 = isMessage;
                        aa.IsMail4 = isMail;
                        break;
                    case 5:
                        aa.IsMessage5 = isMessage;
                        aa.IsMail5 = isMail;
                        break;
                }

                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.Entry(aa).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }
        public List<ApprovalParallelAccount> GetApprovalParallelAccount(int docTypeID)
        {
            var apa = _db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == docTypeID).ToList();
            return apa;
        }

        public List<ApprovalForceAccount> GetApprovalForceAccountsByDocumentTypeCode(int docTypeID)
        {
            var afas = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == docTypeID).OrderBy(m => m.ApprovalType).ToList();
            return afas;
        }

        public List<ApprovalCorporation> GetApprovalCorporationsByAccountCode(int accountID)
        {
            var cors = _db.ApprovalCorporationAccount.Where(m => m.AccountID == accountID).Select(m => m.ApprovalCorporation).OrderBy(m => m.Name).ToList();
            return cors;
        }

        public List<ExpBankGroup> GetExpBankGroups()
        {
            var list = _db.ExpBankGroup.OrderBy(m => m.Name).ToList();
            return list;
        }

        public IQueryable<ExpCustomer> GetExpCustomers()
        {
            var list = _db.ExpCustomer.OrderBy(m => m.VendName).AsQueryable();
            return list;
        }

    }
}
