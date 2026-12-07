using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebRepositories
{
    public class ApprovalRepo : IApproval
    {
        protected GroupwareEntities _db;
        public ApprovalRepo(GroupwareEntities db)
        {
            _db = db;
        }
       
        public int GetFirstApprovalLineManagementIDByAccountID(int accountID)
        {
            var firstID = 0;
            firstID = _db.ApprovalLineManagement.Where(m => m.AccountID == accountID).OrderByDescending(m => m.Name).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<ApprovalLineManagement> GetApprovalLineManagementsByAccountID(int accountID)
        {
            var alms = _db.ApprovalLineManagement.Where(m => m.AccountID == accountID).OrderByDescending(m => m.Name).ToList();
            return alms;
        }

        public void AddApprovalLineManagement(ApprovalLineManagement alm, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalLineManagement.Add(alm);
            _db.SaveChanges();
        }

        public void DeletePersonalApprovalLine(int approvalLineManagementID, bool saveAudit, int auditAccountID)
        {
            var alm = _db.ApprovalLineManagement.Find(approvalLineManagementID);
            if (alm != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ApprovalLineManagement.Remove(alm);
                _db.SaveChanges();
            }
        }

        public void EditApprovalLineManagement(ApprovalLineManagement alm, int[] appLineAccounts, int[] approvalTypes, int[] appLineRefAccounts, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.Entry(alm).State = EntityState.Modified;

            var alssIDs = _db.ApprovalLineSet.Where(m => m.ApprovalLineManagementID == alm.ID && m.ApprovalType != 1).OrderBy(m => m.OrderNo).Select(m => m.AccountID).ToList();
            for (int i = 0; i < appLineAccounts.Length; i++)
            {
                int editAccountID = appLineAccounts[i];
                var chkRe = _db.ApprovalLineSet.Where(m => m.AccountID == editAccountID && m.ApprovalLineManagementID == alm.ID && m.ApprovalType != 1).FirstOrDefault();
                if (chkRe == null)
                {
                    ApprovalLineSet als = new ApprovalLineSet
                    {
                        ApprovalLineManagementID = alm.ID,
                        AccountID = editAccountID,
                        ApprovalType = approvalTypes[i],
                        OrderNo = i + 1
                    };
                    _db.ApprovalLineSet.Add(als);
                }
                else
                {
                    //결재타입,정렬번호
                    chkRe.ApprovalType = approvalTypes[i];
                    chkRe.OrderNo = i + 1;
                    _db.Entry(alm).State = EntityState.Modified;
                }
            }

            foreach (var accountID in alssIDs)
            {
                var chk = appLineAccounts.Where(m => m == accountID).Any();
                if (!chk)
                {
                    var als = _db.ApprovalLineSet.Where(m => m.AccountID == accountID && m.ApprovalLineManagementID == alm.ID && m.ApprovalType != 1).FirstOrDefault();
                    if (als != null)
                    {
                        _db.ApprovalLineSet.Remove(als);
                    }
                }
            }

            if (appLineRefAccounts != null)
            {
                var alssIDs2 = _db.ApprovalLineSet.Where(m => m.ApprovalLineManagementID == alm.ID && m.ApprovalType == 1).Select(m => m.AccountID).ToList();
                for (int i = 0; i < appLineRefAccounts.Length; i++)
                {
                    int editAccountID = appLineRefAccounts[i];
                    var chkRe = _db.ApprovalLineSet.Where(m => m.AccountID == editAccountID && m.ApprovalLineManagementID == alm.ID && m.ApprovalType == 1).FirstOrDefault();
                    if (chkRe == null)
                    {
                        ApprovalLineSet als = new ApprovalLineSet
                        {
                            ApprovalLineManagementID = alm.ID,
                            AccountID = editAccountID,
                            ApprovalType = 1,
                            OrderNo = 0
                        };
                        _db.ApprovalLineSet.Add(als);
                    }
                    else
                    {
                        //결재타입,정렬번호
                        chkRe.ApprovalType = 1;
                        chkRe.OrderNo = 0;

                        _db.Entry(alm).State = EntityState.Modified;
                    }
                }

                foreach (var accountID in alssIDs2)
                {
                    var chk = appLineRefAccounts.Where(m => m == accountID).Any();
                    if (!chk)
                    {
                        var als = _db.ApprovalLineSet.Where(m => m.AccountID == accountID && m.ApprovalLineManagementID == alm.ID && m.ApprovalType == 1).FirstOrDefault();
                        if (als != null)
                        {
                            _db.ApprovalLineSet.Remove(als);
                        }
                    }
                }
            }
            else
            {
                var alss = _db.ApprovalLineSet.Where(m => m.ApprovalLineManagementID == alm.ID && m.ApprovalType == 1).ToList();
                if (alss != null)
                {
                    _db.ApprovalLineSet.RemoveRange(alss);
                }
            }
            _db.SaveChanges();
        }

        public ApprovalLineManagement GetApprovalLineManagementByCode(int approvalLineManagementID)
        {
            var alm = _db.ApprovalLineManagement.Find(approvalLineManagementID);
            return alm;
        }

        public IQueryable<ApprovalAlternative> GetApprovalAlternativesByAccountCode(int accountID)
        {
            var aas = _db.ApprovalAlternative.Where(m => m.Delegator == accountID).OrderByDescending(m => m.ID).AsQueryable();
            return aas;
        }

        public string AddApprovalAlternative(ApprovalAlternative aa, bool saveAudit, int auditAccountID)
        {
            string result = "success";//pre, duplicated

            //이미 결재자로 지정되어 있는지, 자신이 두명을 대리결재자로 지정하였는지
            //Delegator => 위임자:본인ID

            var chk = _db.ApprovalAlternative.Where(m => m.AccountID == aa.AccountID && ((m.StartDate <= aa.StartDate && aa.StartDate <= m.EndDate) || (m.StartDate <= aa.EndDate && aa.EndDate <= m.EndDate))).Any();


            if (!chk)
            {
                chk = _db.ApprovalAlternative.Where(m => m.Delegator == aa.Delegator && ((m.StartDate <= aa.StartDate && aa.StartDate <= m.EndDate) || (m.StartDate <= aa.EndDate && aa.EndDate <= m.EndDate))).Any();
                if (!chk)
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = auditAccountID;
                    _db.ApprovalAlternative.Add(aa);
                    _db.SaveChanges();
                }
                else
                {
                    result = "duplicated";
                }

            }
            else
            {
                result = "pre";
            }

            return result;
        }

        public void StopApprovalAlternative(int alternativeID, bool saveAudit, int auditAccountID)
        {
            var aa = _db.ApprovalAlternative.Find(alternativeID);
            if (aa != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                aa.EndDate = DateTime.Now;
                _db.Entry(aa).State = EntityState.Modified;
                //대결자로 셋팅된 delegatorID = 0 처리
                var aas = _db.ApprovalLine.Where(m => m.AccountID == aa.Delegator && m.DelegatorID != 0).ToList();
                foreach (var item in aas)
                {
                    item.DelegatorID = 0;
                    _db.Entry(item).State = EntityState.Modified;
                }

                _db.SaveChanges();
            }
        }

        public void AddApprovalSecurityTypeAccount(ApprovalSecurityTypeAccount asta, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalSecurityTypeAccount.Add(asta);
            _db.SaveChanges();
        }

        public void EditApprovalSecurityTypeAccount(int accountID, int astID, bool securityType, bool saveAudit, int auditAccountID)
        {
            var asta = _db.ApprovalSecurityTypeAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (asta != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                asta.ApprovalSecurityTypeID = astID;
                asta.IsSecurity = securityType;
                _db.Entry(asta).State = EntityState.Modified;
                _db.SaveChanges();
            }
            else
            {
                ApprovalSecurityTypeAccount astaNew = new ApprovalSecurityTypeAccount
                {
                    AccountID = accountID,
                    ApprovalSecurityTypeID = astID,
                    IsSecurity = securityType
                };
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ApprovalSecurityTypeAccount.Add(astaNew);
                _db.SaveChanges();
            }
        }

        public ApprovalSecurityTypeAccount GetApprovalSecurityTypeAccountByAccountCode(int accountID)
        {
            var asta = _db.ApprovalSecurityTypeAccount.Where(m => m.AccountID == accountID).FirstOrDefault();
            return asta;
        }

        public List<ApprovalAccountBox> GetApprovalAccountBoxesByAccountCode(int accountID)
        {
            //만들어진 개인결재함이 없는경우 자동생성
            var aabs = _db.ApprovalAccountBox.Where(m => m.AccountID == accountID).ToList();
            var dts = _db.ApprovalDocumentType.Where(m => m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            foreach (var item in dts)
            {
                var chk = aabs.Where(m => m.DocumentTypeID == item.ID).Any();
                if (!chk)
                {
                    ApprovalAccountBox aab = new ApprovalAccountBox
                    {
                        AccountID = accountID,
                        Name = item.Name,
                        DocumentTypeID = item.ID
                    };
                    _db.ApprovalAccountBox.Add(aab);
                    _db.SaveChanges();
                }
                else
                {
                    //문서명이 변경된 경우 문서명 변경
                    var aab = aabs.Where(m => m.DocumentTypeID == item.ID).FirstOrDefault();
                    if (item.Name != aab.Name)
                    {
                        aab.Name = item.Name;
                        _db.Entry(aab).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                }
            }

            var aabsNew = _db.ApprovalAccountBox.Where(m => m.AccountID == accountID).OrderBy(m => m.ApprovalDocumentType.OrderNo).ToList();
            return aabsNew;
        }

        public List<ApprovalDepartmentBox> GetApprovalDepartmentBoxesByAccountCode(int departmentID)
        {
            var chkAdbs = _db.ApprovalDepartmentBox.Where(m => m.DepartmentID == departmentID).OrderBy(m => m.ApprovalDocumentType.OrderNo).ToList();
            var dts = _db.ApprovalDocumentType.Where(m => m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            foreach (var item in dts)
            {
                var chk = chkAdbs.Where(m => m.DocumentTypeID == item.ID).Any();
                if (!chk)
                {
                    ApprovalDepartmentBox adb = new ApprovalDepartmentBox
                    {
                        DepartmentID = departmentID,
                        Name = item.Name,
                        DocumentTypeID = item.ID
                    };
                    _db.ApprovalDepartmentBox.Add(adb);
                    _db.SaveChanges();
                }
                else
                {
                    //문서명이 변경된 경우 문서명 변경
                    var aab = chkAdbs.Where(m => m.DocumentTypeID == item.ID).FirstOrDefault();
                    if (item.Name != aab.Name)
                    {
                        aab.Name = item.Name;
                        _db.Entry(aab).State = EntityState.Modified;
                        _db.SaveChanges();
                    }
                }
            }

            var adbs = _db.ApprovalDepartmentBox.Where(m => m.DepartmentID == departmentID).OrderBy(m => m.ApprovalDocumentType.OrderNo).ToList();
            return adbs;
        }

        public List<ApprovalCorporation> GetApprovalCorporationsByAccountCode(int accountID)
        {
            var cchkAcs = _db.ApprovalCorporation.Where(m => m.ApprovalCorporationAccount.Where(p => p.AccountID == accountID).Any()).ToList();
            var departments = _db.Department.Where(m => m.StateFlag && m.ViewState).OrderBy(m => m.TreeLevel).ThenBy(m => m.OrderNo).ToList();
            foreach (var cor in cchkAcs)
            {
                var chkDepts = _db.ApprovalPartBox.Where(m => m.ApprovalCorporationID == cor.ID).ToList();
                foreach (var item in departments)
                {
                    var chk = chkDepts.Where(m => m.DepartmentID == item.ID).Any();
                    if (!chk)
                    {
                        ApprovalPartBox apb = new ApprovalPartBox
                        {
                            ApprovalCorporationID = cor.ID,
                            Name = item.DepartmentName,
                            DepartmentID = item.ID
                        };
                        _db.ApprovalPartBox.Add(apb);
                        _db.SaveChanges();
                    }
                    else
                    {
                        //부서명이 변경된 경우 문서명 변경
                        var dept = chkDepts.Where(m => m.DepartmentID == item.ID).FirstOrDefault();
                        if (item.DepartmentName != dept.Name)
                        {
                            dept.Name = item.DepartmentName;
                            _db.Entry(dept).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            var ids = cchkAcs.Select(m => m.ID).ToList();
            var deptBoxes = _db.ApprovalPartBox.Where(m => ids.Contains(m.ApprovalCorporationID)).OrderBy(m => m.ApprovalCorporationID).ToList();
            var dts = _db.ApprovalDocumentType.Where(m => m.StateFlag).OrderBy(m => m.OrderNo).ToList();
            foreach (var deptBox in deptBoxes)
            {
                var chkApdbs = _db.ApprovalPartDocumentBox.Where(m => m.ApprovalPartBoxID == deptBox.ID).ToList();
                foreach (var item in dts)
                {
                    //부서명함, 문서서식명함 둘다 체크
                    var chk = chkApdbs.Where(m => m.DocumentTypeID == item.ID).Any();
                    if (!chk)
                    {
                        ApprovalPartDocumentBox apdb = new ApprovalPartDocumentBox
                        {
                            ApprovalPartBoxID = deptBox.ID,
                            Name = item.Name,
                            DocumentTypeID = item.ID
                        };
                        _db.ApprovalPartDocumentBox.Add(apdb);
                        _db.SaveChanges();
                    }
                    else
                    {
                        //문서명이 변경된 경우 문서명 변경
                        var apdb = chkApdbs.Where(m => m.DocumentTypeID == item.ID).FirstOrDefault();
                        if (item.Name != apdb.Name)
                        {
                            apdb.Name = item.Name;
                            _db.Entry(apdb).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                    }
                }
            }

            var acs = _db.ApprovalCorporation.Where(m => m.ApprovalCorporationAccount.Where(p => p.AccountID == accountID).Any()).ToList();
            return acs;
        }

        public int GetApprovalMyBoxCount(int accountID)
        {
            int count = 0;
            //내 결재함 : 내가 결재할 모든 문서(반려문서 제외)
            var ids = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()).Select(m => m.ID).ToList();

            foreach (var id in ids)
            {
                var lastApp = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == id).OrderByDescending(m => m.ID).FirstOrDefault();
                if (lastApp != null)
                {
                    if (lastApp.ApprovalTypeID != 3)
                    {
                        count = count + 1;
                    }
                }
            }
            //검토그룹
            var ids2 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalParalleLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()).ToList();

            foreach (var id in ids2)
            {
                ////필수 결재라인에 없는 검토 결재자는 대상문서함에서 조회 안됨~!
                if (_db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == id.ApprovalDocumentTypeID && m.CorporationID == id.CorporationID && m.AccountID == accountID).Any())
                {
                    count = count + 1;
                }

            }
            return count;
        }

        public int GetApprovalReturnBoxCount(int accountID)
        {
            int count = 0;
            //반려 문서함
            var ids = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()).Select(m => m.ID).ToList();

            foreach (var id in ids)
            {
                var lastApp = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == id).OrderByDescending(m => m.ID).FirstOrDefault();
                if (lastApp != null)
                {
                    if (lastApp.ApprovalTypeID == 3)
                    {
                        count = count + 1;
                    }
                }
            }
            return count;
        }

        public int GetApprovalIngCount(int accountID)
        {
            int count = 0;
            //내결재진행중인 문서(내가 작성하고 다른사람이 갖고 있는 문서)
            count = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID == accountID && m.ApprovalLine.Where(p => (p.AccountID != accountID && p.IsCurrent)).Any()).Count();
            return count;
        }

        public int GetApprovalOtherIngCount(int accountID)
        {
            int count = 0;
            int count2 = 0;
            //결재진행중인 문서(내가 작성하지않았고 합의/결재/결재완료에 내가 존재하는 문서이고 결재완료되지 않은 문서)
            count = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && m.ApprovalLine.Where(p => (p.AccountID == accountID && (p.ApprovalType == 2 || p.ApprovalType == 4 || p.ApprovalType == 5) && !p.IsCurrent)).Any() && m.ApprovalLine.Where(p => p.AccountID == accountID).FirstOrDefault().OrderNo < m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().OrderNo ).Count();

            //검토그룹
            count2 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && m.ApprovalParalleLine.Where(p => p.AccountID == accountID && !p.IsCurrent && p.IsApproval ).Any()).Select(m => m.ID).Count();

            count = count + count2;

            return count;
        }

        public int GetApprovalTempCount(int accountID)
        {
            int count = 0;
            //임시저장문서 : 내가 작성하고 임시저장중인 문서
            count = _db.ApprovalDocument.Where(m => m.IsSaveTemporary && m.AccountID == accountID).Count();
            return count;
        }

        public int GetApprovalRefCount(int accountID)
        {
            int count = 0;
            //참조문서 : 참조로 내가 등록된 문서 : ApprovalType == 1
            count = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.ApprovalType == 1)).Any()).Count();
            return count;
        }

        public int GetApprovalEndCount(int accountID)
        {
            int count = 0;
            //결재완료문서 : 내가 작성하고, 결재가 완료된 문서
            count = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.AccountID == accountID && m.IsApprovalEnd).Count();
            return count;
        }

        public IQueryable<ApprovalDocument> GetApprovalDocumentsByBoxType(string boxType, int boxID, int accountID)
        {
            //내가 결재할 수 있는 모든문서(반려문서 포함), 대결자로서의 결재 포함
            //결재진행중인 문서(내가 작성하고 다른사람이 갖고 있는 문서)
            //임시저장문서 : 내가 작성하고 임시저장중인 문서
            //참조문서 : 참조로 내가 등록된 문서
            //결재완료문서 : 내가 작성하고, 결재가 완료된 문서
            switch (boxType)
            {
                case "myBox":
                case "return":
                    var ids = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()).Select(m => m.ID).ToList();

                    List<long> myIDs = new List<long>();
                    List<long> returunIDs = new List<long>();
                    foreach (var id in ids)
                    {
                        var lastApp = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == id).OrderByDescending(m => m.ID).FirstOrDefault();
                        if (lastApp != null)
                        {
                            if (lastApp.ApprovalTypeID == 3)
                            {
                                returunIDs.Add(id);
                            }
                            else
                            {
                                myIDs.Add(id);
                            }
                        }
                    }
                   

                    if (boxType == "myBox")
                    {
                        //필수 결재라인에 없는 검토 결재자는 대상문서함에서 조회 안됨~!                        
                        var apfs = _db.ApprovalParallelAccount.Where(m => m.AccountID == accountID).Select(p => p.ApprovalDocumentTypeID).ToList();

                        //원본
                        //var ads1 = _db.ApprovalDocument.Where(m => myIDs.Contains(m.ID) && m.IsSaveTemporary == false && m.IsApprovalEnd == false && (m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()) || (m.ApprovalParalleLine.Where(p => p.AccountID == accountID && p.IsCurrent).Any())).OrderByDescending(m => m.RegDate).AsQueryable();
                        var ads1 = _db.ApprovalDocument.Where(m => myIDs.Contains(m.ID) && m.IsSaveTemporary == false && m.IsApprovalEnd == false && (m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()) || (m.ApprovalParalleLine.Where(p => p.AccountID == accountID && p.IsCurrent && apfs.Contains(m.ApprovalDocumentTypeID)).Any())).OrderByDescending(m => m.RegDate).AsQueryable();

                        return ads1;
                    }
                    else
                    {
                        var adsReturn = _db.ApprovalDocument.Where(m => returunIDs.Contains(m.ID) && m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent) || (p.DelegatorID == accountID && p.IsCurrent)).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                        return adsReturn;
                    }
                case "temp":
                    var ads2 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary && m.AccountID == accountID).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads2;
                case "ing":
                    var ads3 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID == accountID && m.ApprovalLine.Where(p => (p.AccountID != accountID && p.IsCurrent)).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                     
                    //ads3.Append(_db.ApprovalDocument.Where(m => m.ApprovalParalleLine.Where(p => p.AccountID == accountID && p.IsCurrent).Any()).AsQueryable());
                    //ads3 = 

                    return ads3;
                case "ing2":
                    //기존
                    //var ads10 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && (m.ApprovalLine.Where(p => (p.AccountID == accountID && (p.ApprovalType == 2 || p.ApprovalType == 4 || p.ApprovalType == 5 || p.ApprovalType == 6) && !p.IsCurrent)).Any()) && m.ApprovalLine.Where(p => p.AccountID == accountID).FirstOrDefault().OrderNo < m.ApprovalLine.Where(p => p.IsCurrent).FirstOrDefault().OrderNo).OrderByDescending(m => m.RegDate).AsQueryable();
                    //var ads10 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && (m.ApprovalLine.Where(p => (p.AccountID == accountID && (p.ApprovalType == 2 || p.ApprovalType == 4 || p.ApprovalType == 5 || p.ApprovalType == 6) && !p.IsCurrent && p.IsApproval)).Any()) || (m.ApprovalParalleLine.Where(p => p.AccountID == accountID && p.IsApproval && !p.IsCurrent).Any() )).OrderByDescending(m => m.RegDate).AsQueryable();
                    //var ads10 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && ((m.ApprovalLine.Where(p => p.AccountID == accountID && p.ApprovalType != 1 && !p.IsCurrent && p.IsApproval) || (m.ApprovalParalleLine.Where(p => p.AccountID == accountID && !p.IsCurrent && p.IsApproval))).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    var ads10 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && (m.ApprovalLine.Where(p => p.AccountID == accountID && p.ApprovalType != 1 && !p.IsCurrent && p.IsApproval).Any() || m.ApprovalParalleLine.Where(p => p.AccountID == accountID && !p.IsCurrent && p.IsApproval).Any())).OrderByDescending(m => m.RegDate).AsQueryable();
                    //var ads13 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.AccountID != accountID && (m.ApprovalParalleLine.Where(p => p.AccountID == accountID && p.IsApproval && !p.IsCurrent).Any())).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads10;
                case "refference":
                    //반려/회수문서 참조에서 모두 보게끔 수정 2021-08-04
                    var ads4 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.ApprovalType == 1)).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads4;
                case "end":
                    var ads5 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.AccountID == accountID && m.IsApprovalEnd).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads5;
                case "end2":
                    var ads11 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd && m.AccountID != accountID && m.ApprovalLine.Where(p => (p.AccountID == accountID && (p.ApprovalType == 2 || p.ApprovalType == 4 || p.ApprovalType == 5) && !p.IsCurrent)).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads11;
                case "accountBox":
                    var ads6 = _db.ApprovalDocument.Where(m => m.ApprovalAccountDocument.Where(p => p.ApprovalAccountBoxID == boxID).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads6;
                case "partBox":
                    var ads7 = _db.ApprovalDocument.Where(m => m.ApprovalDepartmentDocument.Where(p => p.ApprovalDepartmentBoxID == boxID).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads7;
                case "comBox":
                    var ads8 = _db.ApprovalDocument.Where(m => m.ApprovalPartDocument.Where(p => p.ApprovalPartDocumentBoxID == boxID).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads8;
                default:
                    var ads9 = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd == false && m.ApprovalLine.Where(p => (p.AccountID == accountID && p.IsCurrent)).Any()).OrderByDescending(m => m.RegDate).AsQueryable();
                    return ads9;
            }
        }

        public ApprovalAccountBox GetApprovalAccountBoxByCode(int boxID)
        {
            var aab = _db.ApprovalAccountBox.Find(boxID);
            return aab;
        }
        public ApprovalDepartmentBox GetApprovalDepartmentBoxByCode(int boxID)
        {
            var aab = _db.ApprovalDepartmentBox.Find(boxID);
            return aab;
        }
        public ApprovalPartDocumentBox GetApprovalPartDocumentBoxByCode(int boxID)
        {
            var aab = _db.ApprovalPartDocumentBox.Find(boxID);
            return aab;
        }

        public ApprovalDocument GetApprovalDocumentByCode(long docID)
        {
            var doc = _db.ApprovalDocument.Find(docID);
            return doc;
        }

        public int GetFirstApprovalAccountBoxIDByAccountCode(int accountID)
        {
            var firstID = _db.ApprovalAccountBox.Where(m => m.AccountID == accountID).OrderBy(m => m.ApprovalDocumentType.OrderNo).Select(m => m.ID).FirstOrDefault();
            return firstID;
        }

        public List<ApprovalLine> GetApprovalLinesByDocumentCode(long docID)
        {
            var als = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.OrderNo).ToList();
            return als;
        }
        public List<ApprovalParalleLine> GetApprovalParalleLineByDocumentCode(long docID)
        {
            var aps = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.GroupID).ToList();
            return aps;
        }

        public List<ApprovalLineHistory> GetApprovalLineHistoriesByDocumentCode(long docID)
        {
            var alhs = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == docID && m.ApprovalLine.ApprovalType != 6).OrderBy(m => m.RegDate).ToList();

            var alhs2 = _db.ApprovalParalleLineHistory.Where(m => m.ApprovalParalleLine.ApprovalDocumentID == docID).OrderBy(m => m.RegDate).ToList();

            
            foreach (var ah2 in alhs2)
            {
                ApprovalLineHistory alh = new ApprovalLineHistory
                {

                    ApprovalLineID = ah2.ApprovalLineID,
                    ApprovalTypeID = ah2.ApprovalTypeID,
                    RegDate = ah2.RegDate,
                    Comment = ah2.Comment
                };
                alhs.Add(alh);
            }
           
            return alhs;
        }

        public List<ApprovalLineHistory> GetApprovalLineHistoriesByDocumentCode2(long docID)
        {
            var alhs = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == docID ).OrderBy(m => m.RegDate).ToList();

            return alhs;
        }


        public List<ApprovalLineHistory> GetApprovalLineHistoriesExByDocumentCode(long docID)
        {
            var alhs = _db.ApprovalLineHistory.Where(m => m.ApprovalLine.ApprovalDocumentID == docID && m.ApprovalLine.ApprovalType != 1).OrderBy(m => m.RegDate).ToList();
            var alhs2 = _db.ApprovalParalleLineHistory.Where(m => m.ApprovalParalleLine.ApprovalDocumentID == docID).OrderBy(m => m.RegDate).ToList();


            foreach (var ah2 in alhs2)
            {
                ApprovalLineHistory alh = new ApprovalLineHistory
                {
                    ApprovalLineID = ah2.ApprovalLineID,
                    ApprovalTypeID = ah2.ApprovalTypeID,
                    RegDate = ah2.RegDate,
                    Comment = ah2.Comment
                };
                alhs.Add(alh);
            }

            return alhs;
        }

        public List<ApprovalParalleLineHistory> GetApprovalParalleLineHistoriesByDocumentCode(long docID)
        {
            var alhs2 = _db.ApprovalParalleLineHistory.Where(m => m.ApprovalParalleLine.ApprovalDocumentID == docID).OrderBy(m => m.RegDate).ToList();


            return alhs2;
        }

        public List<ApprovalDocument> GetApprovalDocumentsByCodes(List<long> ids)
        {
            var docs = _db.ApprovalDocument.Where(m => ids.Contains(m.ID)).OrderBy(m => m.ApprovalDocumentType.OrderNo).ThenBy(m => m.Title).ToList();
            return docs;
        }

        public void AddApprovalAttachment(ApprovalAttachment aa)
        {
            _db.ApprovalAttachment.Add(aa);
            _db.SaveChanges();
        }

        public void AddApprovalDocument(ApprovalDocument ad, bool saveAudit, int auditAccountID)
        {
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalDocument.Add(ad);
            _db.SaveChanges();
        }

        public List<string> GetDocumentNoByDocumentType(int approvalDocumentTypeID, int corporationID, int accountID)
        {
            var toDay = DateTime.Now;
            string docNo = "";
            var dt = _db.ApprovalDocumentType.Find(approvalDocumentTypeID);
            string separator = "";
            switch (dt.Separator)
            {
                case 0:
                    separator = "-";
                    break;
                case 1:
                    separator = "/";
                    break;
                case 2:
                    separator = ".";
                    break;
                case 3:
                    separator = " ";
                    break;
            }

            if (dt.DNo1)
            {
                docNo = _db.ApprovalCorporation.Find(corporationID).ShortName;
                docNo = docNo + separator;
            }

            if (dt.DNo2)
            {
                var deptName = _db.Account.Where(m => m.ID == accountID).FirstOrDefault().Department.ShortName;
                docNo = docNo + deptName;
                docNo = docNo + separator;
            }

            if (dt.DNo3)
            {
                docNo = docNo + dt.ShortName;
                docNo = docNo + separator;
            }

            if (dt.DNo4)
            {
                docNo = docNo + toDay.ToString("yyyy");
                docNo = docNo + separator;
            }

            if (dt.DNo5)
            {
                docNo = docNo + toDay.ToString("MM");
                docNo = docNo + separator;
            }

            //문서타입의 최종번호 얻어오기
            var ad = _db.ApprovalDocument.Where(m => m.DocumentNo.Contains(docNo) && m.ApprovalDocumentTypeID == approvalDocumentTypeID && !m.IsSaveTemporary).OrderByDescending(m => m.DocumentNo).Select(m => m.DocumentNumber).FirstOrDefault();

            long maxDocNumber = 1;
            if (ad != null)
            {
                maxDocNumber = long.Parse(ad) + 1;
            }

            docNo = docNo + maxDocNumber.ToString("D" + dt.DocumentNo);
            List<string> results = new List<string>();
            results.Add(maxDocNumber.ToString("D" + dt.DocumentNo));
            results.Add(docNo);

            return results;
        }

        public List<ApprovalRefferenceDocument> GetRefferenceDocumentsByParentDocumentCode(long docID)
        {
            var ids = _db.ApprovalRefferenceDocument.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.RegDate).ToList();
            return ids;
        }

        public List<ApprovalAttachment> GetApprovalAttachmentsByDocumentCode(long docID)
        {
            var files = _db.ApprovalAttachment.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.RegDate).ToList();
            return files;
        }

        public ApprovalAttachment GetApprovalAttachmentByCode(long longID)
        {
            var file = _db.ApprovalAttachment.Find(longID);
            return file;
        }

        public List<string> GetApprovalAttachmentPathsByDocumentCode(long docID)
        {
            var filePaths = _db.ApprovalAttachment.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.FileName).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public void CheckRefferenceAccount(long docID, int accountID)
        {
            var al = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType == 1 && m.AccountID == accountID).FirstOrDefault();
            if (al != null)
            {
                if (!al.IsApproval)
                {
                    al.IsApproval = true;
                    al.IsAlternative = false;
                    al.IsCurrent = false;
                    _db.Entry(al).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
        }

        public void AddApprovalRefference(long docID, List<long> ids, int accountID)
        {
            var toDay = DateTime.Now;
            foreach (var id in ids)
            {
                var drs = _db.ApprovalRefferenceDocument.Where(m => m.ApprovalDocumentID == docID && m.RefferenceID == id).Any();
                if (!drs)
                {
                    ApprovalRefferenceDocument ard = new ApprovalRefferenceDocument
                    {
                        ApprovalDocumentID = docID,
                        AccountID = accountID,
                        RegDate = toDay,
                        RefferenceID = id
                    };

                    _db.ApprovalRefferenceDocument.Add(ard);
                    _db.SaveChanges();
                }
            }
        }

        public void DeleteApprovalRefferenceDocument(long refID)
        {
            var ard = _db.ApprovalRefferenceDocument.Find(refID);
            if (ard != null)
            {
                _db.ApprovalRefferenceDocument.Remove(ard);
                _db.SaveChanges();
            }
        }

        public void DeleteApprovalAttachment(long fileID)
        {
            var file = _db.ApprovalAttachment.Find(fileID);
            if (file != null)
            {
                _db.ApprovalAttachment.Remove(file);
                _db.SaveChanges();
            }
        }

        public List<ApprovalComment> GetApprovalCommentsByDocumentCode(long docID)
        {
            var comments = _db.ApprovalComment.Where(m => m.ApprovalDocumentID == docID).OrderByDescending(m => m.ID).ToList();
            var comments2 = _db.ApprovalParalleComment.Where(m => m.ApprovalDocumentID == docID).OrderByDescending(m => m.ID).ToList();

            foreach (var ah2 in comments2)
            {
                ApprovalComment alh = new ApprovalComment
                {
                    ID = ah2.ID,
                    ApprovalDocumentID = ah2.ApprovalDocumentID,
                    ApprovalLineID = ah2.ApprovalParalleLineID,
                    RegDate = ah2.RegDate,
                    Comment = ah2.Comment
                };
                comments.Add(alh);
            }


            return comments;
        }

        public void AddApprovalComment(ApprovalComment ac)
        {
            _db.ApprovalComment.Add(ac);
            _db.SaveChanges();
        }

        public void AddApprovalParalleLine(ApprovalParalleLine ac)
        {
            _db.ApprovalParalleLine.Add(ac);
            _db.SaveChanges();
        }

        public void AddApprovalParalleComment(ApprovalParalleComment ac)
        {
            _db.ApprovalParalleComment.Add(ac);
            _db.SaveChanges();
        }

        public ApprovalComment GetApprovalCommentByCode(long commentID)
        {
            var comment = _db.ApprovalComment.Find(commentID);
            return comment;
        }


        public ApprovalParalleComment GetApprovalParalleCommentByCode(long commentID)
        {
            var comment = _db.ApprovalParalleComment.Find(commentID);
            return comment;
        }

        public void EditApprovalParalleComment(ApprovalParalleComment ac)
        {
            _db.Entry(ac).State = EntityState.Modified;
            _db.SaveChanges();
        }
        public void EditApprovalComment(ApprovalComment ac)
        {
            _db.Entry(ac).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public void DeleteApprovalParalleComment(long acID)
        {
            var comment = _db.ApprovalParalleComment.Find(acID);
            if (comment != null)
            {
                _db.ApprovalParalleComment.Remove(comment);
                _db.SaveChanges();
            }
        }
        public void DeleteApprovalComment(long acID)
        {
            var comment = _db.ApprovalComment.Find(acID);
            if (comment != null)
            {
                _db.ApprovalComment.Remove(comment);
                _db.SaveChanges();
            }
        }

        public void DeleteApprovalDocument(long docID, bool saveAudit, int auditAccountID)
        {
            var als = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == docID).ToList();
            if(als != null)
            {
                foreach(var item in als)
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = auditAccountID;
                    _db.ApprovalParalleLine.Remove(item);
                    _db.SaveChanges();
                }
                
            }

            var doc = _db.ApprovalDocument.Find(docID);
            if (doc != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ApprovalDocument.Remove(doc);
                _db.SaveChanges();
            }
        }

        public void DeleteApprovalLine(long appLineID, bool saveAudit, int auditAccountID)
        {
            var al = _db.ApprovalLine.Find(appLineID);
            long docID = al.ApprovalDocumentID;
            bool wasCurrent = al.IsCurrent;   // 2026-12-07
            if (al.ApprovalType == 1)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ApprovalLine.Remove(al);
                _db.SaveChanges();
            }
            else
            {
                var als = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.ApprovalType != 1 && m.OrderNo > al.OrderNo).OrderBy(m => m.OrderNo).ToList();
                int i = al.OrderNo;
                foreach (var aal in als)
                {
                    aal.OrderNo = i;
                    _db.Entry(aal).State = EntityState.Modified;
                    _db.SaveChanges();
                    i = i + 1;
                }

                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.ApprovalLine.Remove(al);
                _db.SaveChanges();

                var endAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType != 1).OrderByDescending(m => m.OrderNo).FirstOrDefault();
                endAl.ApprovalType = 5;
                _db.Entry(endAl).State = EntityState.Modified;
                _db.SaveChanges();

                // 2026-12-07 지운 라인이 현재 차례였으면 다음 라인으로 차례를 넘긴다
                // (예: 검토그룹 구성원이 모두 결재선에 있어 검토 단계가 빠지는 경우 - 현재 차례가 없어져 알림 발송에서 오류)
                if (wasCurrent && als.Count > 0)
                {
                    var nextAl = als[0];
                    nextAl.IsCurrent = true;
                    if (nextAl.ApprovalType == 6)
                    {
                        // 다음도 검토 단계면 그 검토그룹 구성원이 처리 대상
                        long groupID = nextAl.AccountID;
                        var nextApls = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == docID && m.GroupID == groupID && !m.IsApproval).ToList();
                        foreach (var apl in nextApls)
                        {
                            apl.IsCurrent = true;
                            int altID = GetAlternativeAccountIDByDelegatorID(apl.AccountID);
                            if (altID != 0) apl.DelegatorID = altID;
                            _db.Entry(apl).State = EntityState.Modified;
                        }
                    }
                    else
                    {
                        int alternativeAccountID = GetAlternativeAccountIDByDelegatorID(nextAl.AccountID);
                        if (alternativeAccountID != 0) nextAl.DelegatorID = alternativeAccountID;
                    }
                    _db.Entry(nextAl).State = EntityState.Modified;
                    _db.SaveChanges();
                }
            }
        }


        public void DeleteApprovalParalleLine(long appLineID, bool saveAudit, int auditAccountID)
        {
            var al = _db.ApprovalParalleLine.Find(appLineID);
            long docID = al.ApprovalDocumentID;
            
            var als = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID).ToList();
            
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            _db.ApprovalParalleLine.Remove(al);
            _db.SaveChanges();
            
        }

        public void ChangeApprovalLineApprovalType(long appLineID, int appType, bool saveAudit, int auditAccountID)
        {
            var al = _db.ApprovalLine.Find(appLineID);
            if (al != null)
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                al.ApprovalType = appType;
                _db.Entry(al).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }

        public void AddAccountChangeApprovalLine(long docID, int[] accountIDs,int[] appIsforce, bool saveAudit, int auditAccountID)
        {
            //추가시 주의 : 결재완료자가 필수결재자인지 체크, 이미 결재한자가 있는지 체크할것
            var als = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType != 1).OrderBy(m => m.OrderNo).ToList();
            List<ApprovalLine> tempAls = new List<ApprovalLine>();

             var alps = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == docID).ToList();
            //var ap = _db.ApprovalParalleLine.Find();
            //검토가 있는지 먼저 체크
            long IntParalleId = 0;

            if(alps != null) //검토가 있음
            {
                alps = alps.Where(m => accountIDs.Contains(m.AccountID)).ToList();
                if (alps.Any())
                {
                    foreach (var item in alps)
                    {
                        IntParalleId = item.GroupID;
                        var ap = _db.ApprovalParalleLine.Find(item.ID);
                        _db.SaveAudit = saveAudit;
                        _db.AccountID = auditAccountID;
                        _db.ApprovalParalleLine.Remove(ap);
                        _db.SaveChanges();
                    }
                }
            }


            for (var i = 0; i < accountIDs.Length; i++)
            {
                var accountID = accountIDs[i];
                var isforce = appIsforce[i] == 1 ? true : false;
                var chk = als.Where(m => m.AccountID == accountID && m.IsForce == isforce).Any();
                if (!chk)
                {
                    var doc = _db.ApprovalDocument.Find(docID);
                    //var forceLine = _db.ApprovalForceAccount.Where(m => m.AccountID == accountID && m.CorporationID == doc.CorporationID && m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID).FirstOrDefault();
                    var appTypeInt = 4; //결재
                                        //if (forceLine != null)
                                        //{
                                        //   appTypeInt = forceLine.ApprovalType;
                                        // }

                    ApprovalLine al = new ApprovalLine
                    {
                        AccountID = accountID,
                        ApprovalDocumentID = docID,
                        OrderNo = 0,
                        ApprovalType = appTypeInt,
                        IsCurrent = false,
                        IsAlternative = false,
                        IsApproval = false,
                        IsForce = false
                        //IsForce = GetIsForceApprovalForceAccount(doc.ApprovalDocumentTypeID, accountID, doc.CorporationID)
                    };
                    tempAls.Add(al);
                }
            }

            //자신을 다시 선택할 수 있으므로 선택된 직원이 존재하면 아래로직이 시행되게함
            if (tempAls.Count() > 0)
            {
                var doc = _db.ApprovalDocument.Find(docID);
                //필수 최종결재
                var endAccountID = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID && m.ApprovalType == 5 && m.CorporationID == doc.CorporationID).Select(m => m.AccountID).FirstOrDefault();
                // 현재 결재라인에 결재안된 순서
                var als2 = als.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType != 1 && m.ApprovalType != 5 && !m.IsApproval).OrderBy(m => m.OrderNo).ToList();
                // 현재 결재라인 최종결재자
                var endAl = als.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType == 5 && !m.IsApproval).OrderBy(m => m.OrderNo).FirstOrDefault();
                //결재완료자가 필수결재완료자인 경우, 필수결재자 앞이고 이미결재한경우 또는 문서를 소유한 직원뒤 , 아닌경우 뒤쪽으로 추가

                //if (endAccountID == endAl.AccountID)
                //{
                //    int j = 2;
                //    if (als2.Count() > 0)
                //    {
                //        j = als2.Min(m => m.OrderNo) ;
                //    }
                //    _db.SaveAudit = saveAudit;
                //    _db.AccountID = auditAccountID;
                //    foreach (var al in tempAls)
                //    {
                //        al.OrderNo = j;
                //        j = j + 1;
                //        _db.ApprovalLine.Add(al);
                //    }
                //    endAl.OrderNo = j;
                //    _db.Entry(endAl).State = EntityState.Modified;
                //}
                //else
                //{
                int j = als.Min(m => m.OrderNo)+ 1;
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                //기존 결재선중 j보다 큰것은 Temp만큼 증가
                foreach (var ac in als)
                {
                    if(ac.OrderNo >= j)
                    {
                        ac.OrderNo = ac.OrderNo + tempAls.Count();
                        _db.Entry(ac).State = EntityState.Modified;
                    }
                }
                int z = 1;
                foreach (var al in tempAls)
                {
                    al.OrderNo = j;
                    j = j + 1;
                    if (tempAls.Count() == z)
                    {
                        al.ApprovalType = 4;
                    }
                    _db.ApprovalLine.Add(al);
                    z = z + 1;
                }
                   // endAl.ApprovalType = 4;
                    //var chk = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID && (m.ApprovalType == 2 || m.ApprovalType == 4) && m.AccountID == endAl.AccountID).FirstOrDefault();
                    //if (chk != null)
                    //{
                    //    endAl.ApprovalType = chk.ApprovalType;
                   // }
                    //_db.Entry(endAl).State = EntityState.Modified;
                //}
                //순서 재배치

               


                _db.SaveChanges();
            }
        }

        public void AddAccountChangeRefApprovalLine(long docID, int[] accountIDs, bool saveAudit, int auditAccountID)
        {
            var als = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.ApprovalType == 1).ToList();
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            for (var i = 0; i < accountIDs.Length; i++)
            {
                var accountID = accountIDs[i];
                var chk = als.Where(m => m.AccountID == accountID).Any();
                if (!chk)
                {
                    ApprovalLine al = new ApprovalLine
                    {
                        AccountID = accountID,
                        ApprovalDocumentID = docID,
                        OrderNo = 0,
                        ApprovalType = 1,
                        IsCurrent = false,
                        IsAlternative = false,
                        IsApproval = false
                    };
                    _db.ApprovalLine.Add(al);
                }
            }
            _db.SaveChanges();
        }

        public string SortAccountChangeApprovalLine(long currentID, int newOrderNo, bool saveAudit, int auditAccountID)
        {
            string result = "success";
            int oldOrderNo = 0;
            var al = _db.ApprovalLine.Find(currentID);

            //이미 결재하였는지 체크, 문서소유자도 순서변경 불가
            var chkPreApp = _db.ApprovalLine.Where(m => m.OrderNo == newOrderNo && m.ApprovalDocumentID == al.ApprovalDocumentID && (m.IsApproval || m.IsCurrent)).Any();
            if (chkPreApp)
            {
                result = "notMove";
                return result;
            }

            //필수결재완료자 체크 
            var doc = _db.ApprovalDocument.Find(al.ApprovalDocumentID);
            var endAccountID = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID && m.ApprovalType == 5 && m.CorporationID == doc.CorporationID).Select(m => m.AccountID).FirstOrDefault();
            var endAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == doc.ID && m.ApprovalType == 5 && !m.IsApproval).OrderBy(m => m.OrderNo).FirstOrDefault();
            if (endAccountID == endAl.AccountID && endAl.OrderNo == newOrderNo)
            {
                result = "notMove";
                return result;
            }

            var als = _db.ApprovalLine.Where(m => m.OrderNo != 1 && m.ApprovalType != 1 && !m.IsApproval && m.ApprovalDocumentID == al.ApprovalDocumentID).OrderBy(m => m.OrderNo).ToList();
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            oldOrderNo = als.Where(m => m.ID == currentID).Select(p => p.OrderNo).FirstOrDefault();
            //정렬변경된 직원이 최종자리인지 확인
            if (endAl.OrderNo == newOrderNo)
            {
                endAl.ApprovalType = 4;
                var chk = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID && (m.ApprovalType == 2 || m.ApprovalType == 4) && m.AccountID == endAl.AccountID).FirstOrDefault();
                if (chk != null)
                {
                    endAl.ApprovalType = chk.ApprovalType;
                }
                al.ApprovalType = 5;
            }

            //바꿀 넘버와 현재 결재라인의 번호가 같은거하고 다음꺼가 필수이면 변경 불가
            //다음이 없으면 최종결재

            //if(als.Where(m => m.OrderNo == newOrderNo && m.IsForce).Any() && als.Where(m =>m.OrderNo == (newOrderNo + 1) && m.IsForce).Any())
            //{
            //    result = "notMove";
            //    return result;
            //}
            else
            {
                //바꿀번호 앞과 바꿀 번호가 필수이면 변경불가
                int CalTerm = 1;
                if(newOrderNo < oldOrderNo)
                {
                    CalTerm = -1;
                }

                if (als.Where(m => m.OrderNo == (newOrderNo + CalTerm) && m.IsForce).Any() && als.Where(m => m.OrderNo == newOrderNo && m.IsForce).Any())
                {
                    result = "notMove";
                    return result;
                }
            }



            int i = als.Min(m => m.OrderNo);
            foreach (var item in als)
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

            //결재완료자가 앞으로 이동한 경우
            if (al.ApprovalType == 5)
            {
                al.ApprovalType = 4;
                var chk = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == doc.ApprovalDocumentTypeID && (m.ApprovalType == 2 || m.ApprovalType == 4) && m.AccountID == al.AccountID).FirstOrDefault();
                if (chk != null)
                {
                    al.ApprovalType = chk.ApprovalType;
                }
                var endReAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == doc.ID).OrderByDescending(m => m.OrderNo).FirstOrDefault();
                endReAl.ApprovalType = 5;
                _db.Entry(al).State = EntityState.Modified;
                _db.Entry(endReAl).State = EntityState.Modified;
                _db.SaveChanges();
            }

            return result;
        }

        public List<string> GetAttachmentFilePathsByApprovalLineCode(long appLineID)
        {
            var filePaths = _db.ApprovalAttachment.Where(m => m.ApprovalLineID == appLineID).Select(m => m.FilePath).ToList();
            return filePaths;
        }

        public void DeleteApprovalLineChildTablesByApprovalLineCode(long appLineID)
        {
            var al = _db.ApprovalLine.Find(appLineID);
            if (al != null)
            {
                var accountID = al.AccountID;
                var refs = _db.ApprovalRefferenceDocument.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.AccountID == accountID).ToList();
                if (refs.Count() > 0)
                {
                    _db.ApprovalRefferenceDocument.RemoveRange(refs);
                    _db.SaveChanges();
                }

                var comments = _db.ApprovalComment.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.ApprovalLine.AccountID == accountID).ToList();
                if (comments.Count() > 0)
                {
                    _db.ApprovalComment.RemoveRange(comments);
                    _db.SaveChanges();
                }

                var attachments = _db.ApprovalAttachment.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.ApprovalLine.AccountID == accountID).ToList();
                if (attachments.Count() > 0)
                {
                    _db.ApprovalAttachment.RemoveRange(attachments);
                    _db.SaveChanges();
                }

            }
        }

        public void EditApprovalDocument(ApprovalDocument doc, string chkSend, string comment, bool saveAudit, int auditAccountID)
        {
            var toDay = DateTime.Now;
            _db.SaveAudit = saveAudit;
            _db.AccountID = auditAccountID;
            if (chkSend == "send")
            {
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                _db.Entry(doc).State = EntityState.Modified;
                _db.SaveChanges();
            }
            else
            {
                int accountID = doc.AccountID;
                var meAl = _db.ApprovalLine.Where(m => m.AccountID == accountID && m.ApprovalDocumentID == doc.ID).FirstOrDefault();
                meAl.IsCurrent = false;
                meAl.IsApproval = true;
                ApprovalLineHistory alh = new ApprovalLineHistory
                {
                    ApprovalLineID = meAl.ID,
                    ApprovalTypeID = meAl.ApprovalType,
                    RegDate = toDay,
                    Comment = comment
                };
                meAl.ApprovalLineHistory.Add(alh);
                _db.Entry(meAl).State = EntityState.Modified;

                var nextAl = _db.ApprovalLine.Where(m => m.OrderNo == (meAl.OrderNo + 1) && m.ApprovalDocumentID == doc.ID).FirstOrDefault();
                nextAl.IsCurrent = true;
                //다음 결재자의 대결여부 체크
                var chk = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == nextAl.AccountID).FirstOrDefault();
                if (chk != null)
                {
                    nextAl.DelegatorID = chk.AccountID;
                }

                _db.Entry(nextAl).State = EntityState.Modified;

                if(nextAl.ApprovalType == 6)
                {
                    var nextAPl = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == nextAl.ApprovalDocumentID && m.GroupID == nextAl.AccountID).ToList();
                    foreach (var apl in nextAPl)
                    {
                        apl.IsCurrent = true;
                        var chkapl = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == apl.AccountID).FirstOrDefault();
                        if (chkapl != null)
                        {
                            apl.DelegatorID = chkapl.AccountID;
                        }
                        _db.Entry(apl).State = EntityState.Modified;
                    }

                    _db.SaveChanges();
                }

                _db.Entry(doc).State = EntityState.Modified;
                _db.SaveChanges();
            }
        }


        public void ReturnApprovalDocument(long alID, bool saveAudit, int auditAccountID)
        {
            //지급기안서인 경우 문서회수시 재상신 불가해야 함
            var al = _db.ApprovalLine.Find(alID);
            bool chk = false;
            long docID = 0;
            if (al.ApprovalDocument.ApprovalDocumentType.CustomType == 9) {
                chk = true;
                docID = al.ApprovalDocumentID;
            }

            if (al != null)
            {
                var nextAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.OrderNo == (al.OrderNo + 1)).FirstOrDefault();
                _db.SaveAudit = saveAudit;
                _db.AccountID = auditAccountID;
                al.IsCurrent = true;
                al.IsApproval = false;

                //결재History 삭제 
                //var alh = _db.ApprovalLineHistory.Where(m => m.ApprovalLineID == al.ID && m.ApprovalTypeID == 6 ).FirstOrDefault();
                
                //if (alh != null)
                //{
                //    _db.SaveAudit = saveAudit;
                //    _db.AccountID = auditAccountID;
                //    _db.ApprovalLineHistory.Remove(alh);
                //    _db.SaveChanges();
                //}

                //검토그룹내 결재 초기화
                //검토그룹이 있으면 전부 초기화 한다.
                if (al.ApprovalType == 6)
                {
                    //var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.IsApproval).ToList();
                    var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID ).ToList();

                    foreach (var item in apa)
                    {
                        item.IsCurrent = true;
                        item.IsApproval = false;
                        _db.Entry(item).State = EntityState.Modified;

                        ////검토히스토리삭제 
                        //var aplh = _db.ApprovalParalleLineHistory.Where(m => m.ApprovalLineID == item.ID && m.ApprovalTypeID == 6).FirstOrDefault();

                        //if (aplh != null)
                        //{
                        //    _db.SaveAudit = saveAudit;
                        //    _db.AccountID = auditAccountID;
                        //    _db.ApprovalParalleLineHistory.Remove(aplh);
                        //    _db.SaveChanges();
                        //}
                    }
                    _db.SaveChanges();

                    //검토그룹 초기화 끝
                }
                nextAl.IsCurrent = false;
                nextAl.IsApproval = false;
                nextAl.IsAlternative = false;
                nextAl.DelegatorID = 0;
                //검토그룹내 결재 초기화
                //검토그룹이 있으면 전부 초기화 한다.
                if (nextAl.ApprovalType == 6)
                {
                    //var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.IsApproval).ToList();
                    var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == nextAl.ApprovalDocumentID).ToList();

                    foreach (var item in apa)
                    {
                        item.IsCurrent = false;
                        item.IsApproval = false;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    _db.SaveChanges();
                    //검토그룹 초기화 끝
                }
                _db.Entry(al).State = EntityState.Modified;
                _db.Entry(nextAl).State = EntityState.Modified;

                var isFirst = al.OrderNo == 1 && al.IsCurrent;
                if (isFirst)
                {
                    var refAls = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.ApprovalType == 1).ToList();
                    foreach (var item in refAls)
                    {
                        item.IsNotice = false;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                }
                _db.SaveChanges();
            }

            if (chk){
                var chkRec = _db.ExpPaymentStatus.Where(m => m.ApprovalDocumentID == docID).FirstOrDefault();
                if (chkRec != null)
                {
                    chkRec.IsReturn = true;
                    _db.Entry(chkRec).State = EntityState.Modified;
                    _db.SaveChanges();
                }
                else {
                    ExpPaymentStatus eps = new ExpPaymentStatus
                    {
                        ApprovalDocumentID = docID,
                        IsReturn = true
                    };
                    _db.ExpPaymentStatus.Add(eps);
                    _db.SaveChanges();
                }
            }
        }

        public void ActiveApproval(long alID, string flag, string comment, int accountID, bool saveAudit)
        {
            var al = _db.ApprovalLine.Find(alID);
            var toDay = DateTime.Now;
            if (string.IsNullOrEmpty(comment))
            {
                comment = "";
            }

            if (flag == "back")
            {
                if (al.ApprovalType == 6) //검토에서 반려시
                {

                    var apa2 = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.AccountID == accountID && m.GroupID == al.AccountID).FirstOrDefault();

                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    apa2.IsCurrent = false;
                    apa2.IsApproval = false;
                    apa2.DelegatorID = 0;//현재의 내가 대결인 경우 대결자 초기화 하고, 대결로 결재했음을 기록 IsAlternative = true
                    if (apa2.AccountID != accountID)
                    {
                        var oriMe = _db.Account.Find(accountID);
                        apa2.IsAlternative = true;
                        comment = "대결처리 : " + oriMe.AccountName + " \r\n " + comment;
                    }

                    ApprovalParalleLineHistory alh = new ApprovalParalleLineHistory
                    {
                        ApprovalLineID = apa2.ID,
                        ApprovalTypeID = 6,
                        RegDate = toDay,
                        Comment = comment
                    };

                    apa2.ApprovalParalleLineHistory.Add(alh);
                    _db.Entry(apa2).State = EntityState.Modified;
                    _db.SaveChanges();

                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    al.IsCurrent = false;
                    al.IsApproval = false;
                    al.DelegatorID = 0;//반려한자가 대결자인 경우 초기화
                    if (al.AccountID != accountID)
                    {
                        var oriMe = _db.Account.Find(accountID);
                        comment =  oriMe.AccountName + " \r\n " + comment;
                    }
                    ApprovalLineHistory alh2 = new ApprovalLineHistory
                    {
                        ApprovalLineID = al.ID,
                        ApprovalTypeID = 3,
                        RegDate = toDay,
                        Comment = comment
                    };
                    al.ApprovalLineHistory.Add(alh2);
                    _db.Entry(al).State = EntityState.Modified;
                    _db.SaveChanges();

                }
                else
                {
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    al.IsCurrent = false;
                    al.IsApproval = false;
                    al.DelegatorID = 0;//반려한자가 대결자인 경우 초기화
                    if (al.AccountID != accountID)
                    {
                        var oriMe = _db.Account.Find(accountID);
                        comment = "대결처리 : " + oriMe.AccountName + " \r\n " + comment;
                    }
                    ApprovalLineHistory alh = new ApprovalLineHistory
                    {
                        ApprovalLineID = al.ID,
                        ApprovalTypeID = 3,
                        RegDate = toDay,
                        Comment = comment
                    };

                    al.ApprovalLineHistory.Add(alh);
                    _db.Entry(al).State = EntityState.Modified;
                    _db.SaveChanges();
                }

                    // 1) 현재결재자 이전 결재라인 정보를 모두 리스트 한다(참조제외)
                    var preAls = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.OrderNo < al.OrderNo && m.ApprovalType != 1).OrderByDescending(m => m.OrderNo).ToList();

                    foreach (var item in preAls)
                    {
                        if (item.OrderNo == 1)
                        {
                            item.IsCurrent = true;
                        }
                        else
                        {
                            item.IsCurrent = false;
                        }
                        item.IsApproval = false;
                        item.IsAlternative = false;
                        item.DelegatorID = 0;
                        _db.Entry(item).State = EntityState.Modified;
                    }
                    _db.SaveChanges();

                    //검토그룹이 있으면 전부 초기화 한다.
                    var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID).ToList();

                    foreach (var item in apa)
                    {
                        item.IsCurrent = false;
                        item.IsApproval = false;
                        item.IsAlternative = false;
                        item.DelegatorID = 0;//현재의 내가 대결인 경우 대결자 초기화 하고, 대결로 결재했음을 기록 IsAlternative = true

                        _db.Entry(item).State = EntityState.Modified;
                    }
                    _db.SaveChanges();
                    //검토그룹 초기화 끝

                    bool chk = false;
                    long docID = 0;
                    if (al.ApprovalDocument.ApprovalDocumentType.CustomType == 9)
                    {
                        chk = true;
                        docID = al.ApprovalDocumentID;
                    }
                    if (chk)
                    {
                        var chkRec = _db.ExpPaymentStatus.Where(m => m.ApprovalDocumentID == docID).FirstOrDefault();
                        if (chkRec != null)
                        {
                            chkRec.IsReturn = true;
                            _db.Entry(chkRec).State = EntityState.Modified;
                            _db.SaveChanges();
                        }
                        else
                        {
                            ExpPaymentStatus eps = new ExpPaymentStatus
                            {
                                ApprovalDocumentID = docID,
                                IsReturn = true
                            };
                            _db.ExpPaymentStatus.Add(eps);
                            _db.SaveChanges();
                        }
                    }
                    //반려시 카드 및 세금계산서 상태 변경
                    ChangeRelationDataOnApprovalReturn(al.ApprovalDocumentID);

                    //var preAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.OrderNo == (al.OrderNo - 1)).FirstOrDefault();
                    //preAl.IsCurrent = true;
                    //preAl.IsApproval = false;
                    //preAl.IsAlternative = false;
                    ////이전 결재자의 대결여부 체크
                    //var chk = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == preAl.AccountID).FirstOrDefault();
                    //if (chk != null)
                    //{
                    //    preAl.DelegatorID = chk.AccountID;
                    //}

                    //_db.Entry(preAl).State = EntityState.Modified;

                    //_db.SaveChanges();
                
            }
            else
            {
                if (al.ApprovalType == 6)
                {
                    
                    var apa = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.AccountID == accountID && m.GroupID == al.AccountID ).FirstOrDefault();
                                        
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    apa.IsCurrent = false;
                    apa.IsApproval = true;
                    apa.DelegatorID = 0;//현재의 내가 대결인 경우 대결자 초기화 하고, 대결로 결재했음을 기록 IsAlternative = true
                    if (apa.AccountID != accountID)
                    {
                        var oriMe = _db.Account.Find(accountID);
                        apa.IsAlternative = true;
                        comment = "대결처리 : " + oriMe.AccountName + " \r\n " + comment;
                    }
                    
                    ApprovalParalleLineHistory alh = new ApprovalParalleLineHistory
                    {
                        ApprovalLineID = apa.ID,
                        ApprovalTypeID = al.ApprovalType,
                        RegDate = toDay,
                        Comment = comment
                    };

                    apa.ApprovalParalleLineHistory.Add(alh);
                    _db.Entry(apa).State = EntityState.Modified;
                    _db.SaveChanges();

                    //검토그룹중 결재 안한 사람 결재대상에서 제외
                    var apa2 = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.AccountID != accountID && m.GroupID == al.AccountID).ToList();
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    foreach (var apl2 in apa2)
                    {
                        apl2.IsCurrent = false;                        
                        _db.Entry(apl2).State = EntityState.Modified;
                    }                    
                    _db.SaveChanges();

                    //검토그룹이 모두 결재 했는지 확인~!
                    //if(_db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID &&  m.GroupID == al.AccountID && m.IsCurrent).Count() == 0) //모두 결재
                    //{
                    var nextAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.OrderNo == (al.OrderNo + 1)).FirstOrDefault();
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    al.IsCurrent = false;
                    al.IsApproval = true;
                    al.DelegatorID = 0;//현재의 내가 대결인 경우 대결자 초기화 하고, 대결로 결재했음을 기록 IsAlternative = true
                        
                    if (nextAl != null)
                    {
                        nextAl.IsCurrent = true;
                        //다음 결재자의 대결여부 체크
                        var chk = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == nextAl.AccountID).FirstOrDefault();
                        if (chk != null)
                        {
                            nextAl.DelegatorID = chk.AccountID;
                        }
                        _db.Entry(nextAl).State = EntityState.Modified;

                        //다음결재가 검토그룹일경우~!
                        if(nextAl.ApprovalType == 6)
                        {
                            var nextAPl = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.GroupID == nextAl.AccountID).ToList();
                            foreach(var apl in nextAPl)
                            {
                                apl.IsCurrent = true;
                                var chkapl = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == apl.AccountID).FirstOrDefault();
                                if (chkapl != null)
                                {
                                    apl.DelegatorID = chkapl.AccountID;
                                }
                                _db.Entry(apl).State = EntityState.Modified;
                            }
                                
                            _db.SaveChanges();
                        }
                    }
                    ApprovalLineHistory alh2 = new ApprovalLineHistory
                    {
                        ApprovalLineID = al.ID,
                        ApprovalTypeID = al.ApprovalType,
                        RegDate = toDay,
                        Comment = comment
                    };

                    al.ApprovalLineHistory.Add(alh2);
                    _db.Entry(al).State = EntityState.Modified;
                    _db.SaveChanges();
                    //}
                }
                else
                {
                    var nextAl = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.OrderNo == (al.OrderNo + 1)).FirstOrDefault();
                    _db.SaveAudit = saveAudit;
                    _db.AccountID = accountID;
                    al.IsCurrent = false;
                    al.IsApproval = true;
                    al.DelegatorID = 0;//현재의 내가 대결인 경우 대결자 초기화 하고, 대결로 결재했음을 기록 IsAlternative = true
                    if (al.AccountID != accountID)
                    {
                        var oriMe = _db.Account.Find(accountID);
                        al.IsAlternative = true;
                        comment = "대결처리 : " + oriMe.AccountName + " \r\n " + comment;
                    }

                    if (nextAl != null)
                    {
                        nextAl.IsCurrent = true;
                        //다음 결재자의 대결여부 체크
                        var chk = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == nextAl.AccountID).FirstOrDefault();
                        if (chk != null)
                        {
                            nextAl.DelegatorID = chk.AccountID;
                        }
                        _db.Entry(nextAl).State = EntityState.Modified;
                        //다음결재가 검토그룹일경우~!
                        if (nextAl.ApprovalType == 6)
                        {
                            var nextAPl = _db.ApprovalParalleLine.Where(m => m.ApprovalDocumentID == al.ApprovalDocumentID && m.GroupID == nextAl.AccountID).ToList();
                            foreach (var apl in nextAPl)
                            {
                                apl.IsCurrent = true;
                                var chkapl = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == apl.AccountID).FirstOrDefault();
                                if (chkapl != null)
                                {
                                    apl.DelegatorID = chkapl.AccountID;
                                }
                                _db.Entry(apl).State = EntityState.Modified;
                            }

                            _db.SaveChanges();
                        }
                    }

                    //결재완료인 경우 : 문서함에 문서등록 및 해당문서 종료 처리
                    if (al.ApprovalType == 5)
                    {
                        var doc = _db.ApprovalDocument.Find(al.ApprovalDocumentID);
                        doc.IsApprovalEnd = true;

                        //개인문서함
                        var boxID = _db.ApprovalAccountBox.Where(m => m.AccountID == doc.AccountID && m.DocumentTypeID == doc.ApprovalDocumentTypeID).Select(m => m.ID).FirstOrDefault();
                        ApprovalAccountDocument aad = new ApprovalAccountDocument
                        {
                            ApprovalAccountBoxID = boxID,
                            ApprovalDocumentID = doc.ID
                        };

                        _db.ApprovalAccountDocument.Add(aad);
                        ////부서문서함
                        //var deptBoxID = _db.ApprovalDepartmentBox.Where(m => m.DepartmentID == doc.DepartmentID && m.DocumentTypeID == doc.ApprovalDocumentTypeID).Select(m => m.ID).FirstOrDefault();
                        //ApprovalDepartmentDocument add = new ApprovalDepartmentDocument
                        //{
                        //    ApprovalDepartmentBoxID = deptBoxID,
                        //    ApprovalDocumentID = doc.ID
                        //};
                        //_db.ApprovalDepartmentDocument.Add(add);

                        ////회사문서함
                        //var corPartBoxID = _db.ApprovalPartBox.Where(m => m.ApprovalCorporationID == doc.CorporationID && m.DepartmentID == doc.DepartmentID).Select(m => m.ID).FirstOrDefault();
                        //var partBoxID = _db.ApprovalPartDocumentBox.Where(m => m.ApprovalPartBoxID == corPartBoxID && m.DocumentTypeID == doc.ApprovalDocumentTypeID).Select(m => m.ID).FirstOrDefault();
                        //ApprovalPartDocument apd = new ApprovalPartDocument
                        //{
                        //    ApprovalPartDocumentBoxID = partBoxID,
                        //    ApprovalDocumentID = doc.ID
                        //};
                        //_db.ApprovalPartDocument.Add(apd);

                        _db.Entry(doc).State = EntityState.Modified;
                    }

                    ApprovalLineHistory alh = new ApprovalLineHistory
                    {
                        ApprovalLineID = al.ID,
                        ApprovalTypeID = al.ApprovalType,
                        RegDate = toDay,
                        Comment = comment
                    };

                    al.ApprovalLineHistory.Add(alh);
                    _db.Entry(al).State = EntityState.Modified;
                    _db.SaveChanges();

                    //결재완료인 경우 : 문서함에 문서등록 및 해당문서 종료 처리
                    if (al.ApprovalType == 5)
                    {
                        ChangeRelationDataOnApprovalEnd(al.ApprovalDocumentID);
                    }
                }
            }
        }

        //결재완료시 연동데이터 처리 메서드
        private void ChangeRelationDataOnApprovalEnd(long docID) {
            //결재완료시 연동데이터 처리
            var doc = _db.ApprovalDocument.Find(docID);
            var customType = doc.ApprovalDocumentType.CustomType;
            if (customType != 0)
            {
                switch (customType)
                {
                    case 1://경비기안서 일반/법인
                    case 2://경비기안서 출장
                        var egcsOri = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (egcsOri.Count() > 0)
                        {
                            //카드의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var egc in egcsOri)
                            {
                                var cardExp = _db.ExpCardApvList.Find(egc.ExpCardApvListID);
                                cardExp.ApvStatus = 30;
                                _db.Entry(cardExp).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 4://구매처등록 => 결재완료시 데이터 송신? 서비스 호출?
                        break;
                    case 5://지출결의서
                        var etbs = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (etbs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var item in etbs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 30;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 6://경비기안서(E-Tax)
                        var eebs = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (eebs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리
                            foreach (var item in eebs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 30;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                }
            }
        }

        //반려시 연동데이터 처리 메서드
        private void ChangeRelationDataOnApprovalReturn(long docID)
        {
            //결재반려시 연동데이터 처리
            var doc = _db.ApprovalDocument.Find(docID);
            var customType = doc.ApprovalDocumentType.CustomType;
            if (customType != 0)
            {
                switch (customType)
                {
                    case 1://경비기안서 일반/법인
                    case 2://경비기안서 출장
                        var egcsOri = _db.ExpGeneralCard.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (egcsOri.Count() > 0)
                        {
                            //카드의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리 60: 임시저장 70: 반려
                            foreach (var egc in egcsOri)
                            {
                                var cardExp = _db.ExpCardApvList.Find(egc.ExpCardApvListID);
                                cardExp.ApvStatus = 70;
                                _db.Entry(cardExp).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 4://구매처등록 => 결재완료시 데이터 송신? 서비스 호출?
                        break;
                    case 5://지출결의서
                        var etbs = _db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (etbs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50: 상계처리 60: 임시저장 70: 반려
                            foreach (var item in etbs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 70;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                    case 6://경비기안서(E-Tax)
                        var eebs = _db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).ToList();

                        if (eebs.Count() > 0)
                        {
                            //세금계산서의 상태값을 변경상태 ApvStatus 10: 미작성 20: 진행중 30: 완료 40: 개인납부 50:  60: 임시저장 70: 반려
                            foreach (var item in eebs)
                            {
                                var tax = _db.ExpTaxList.Find(item.ExpTaxListID);
                                tax.TaxStatus = 70;
                                _db.Entry(tax).State = EntityState.Modified;
                            }
                            _db.SaveChanges();
                        }
                        break;
                }
            }
        }

        public bool CheckExistCorporationByAccountCode(int accountID)
        {
            var chk = false;
            chk = _db.ApprovalCorporationAccount.Where(m => m.AccountID == accountID).Any();
            return chk;
        }

        //필수결재라인 여부확인
        public bool GetIsForceApprovalForceAccount(int docid,int accountid, int corporationid)
        {
            var chk = false;
            chk = _db.ApprovalForceAccount.Where(m => m.ApprovalDocumentTypeID == docid && m.AccountID == accountid && m.CorporationID == corporationid).Any();
            return chk;
        }
        //필수검토라인 여부확인
        public bool GetIsForceApprovalParalleAccount(int docid, int groupid, int accountid, int corporationid)
        {
            var chk = false;
            chk = _db.ApprovalParallelAccount.Where(m => m.ApprovalDocumentTypeID == docid && m.AccountID == accountid && m.CorporationID == corporationid && m.GroupID == groupid && m.IsForce).Any();
            return chk;
        }

        public int GetAlternativeAccountIDByDelegatorID(int delegatorID)
        {
            //delegatorID : 다음결재자 ID
            var toDay = DateTime.Now;
            var aa = _db.ApprovalAlternative.Where(m => m.StartDate < toDay && m.EndDate > toDay && m.Delegator == delegatorID).FirstOrDefault();
            int accountID = 0;
            if (aa != null)
            {
                accountID = aa.AccountID;
            }
            return accountID;//다음결재자가 지정한 대리결재자ID
        }

        public void CheckExistApprovalAlert(int accountID)
        {
            var chk = _db.ApprovalAlert.Where(m => m.AccountID == accountID && m.IsMail && m.IsMessage && m.IsMail2 && m.IsMessage2 && m.IsMail3 && m.IsMessage3 && m.IsMail4 && m.IsMessage4 && m.IsMail5 && m.IsMessage5).Any();
            if (!chk)
            {
                ApprovalAlert aa = new ApprovalAlert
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
                _db.ApprovalAlert.Add(aa);
                _db.SaveChanges();
            }
        }

        public ApprovalAlert GetApprovalAlertByAccountCode(int accountID)
        {
            var aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
            if (aa == null)
            {
                ApprovalAlert alert = new ApprovalAlert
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
                _db.ApprovalAlert.Add(alert);
                _db.SaveChanges();

                aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
            }

            return aa;
        }

        public List<ApprovalAlert> GetApprovalAlertsByAccountCodes(int[] accountIDs)
        {
            var aas = _db.ApprovalAlert.Where(m => accountIDs.Contains(m.AccountID)).ToList();
            var aaIDs = aas.Select(m => m.AccountID).ToList();

            foreach (var accountID in accountIDs)
            {
                if (!aaIDs.Contains(accountID))
                {
                    ApprovalAlert alert = new ApprovalAlert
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
                    _db.ApprovalAlert.Add(alert);
                    _db.SaveChanges();
                }

                var aa = _db.ApprovalAlert.Where(m => m.AccountID == accountID).FirstOrDefault();
                aas.Add(aa);
            }

            return aas;
        }

        public void EditApprovalLine(ApprovalLine al)
        {
            _db.Entry(al).State = EntityState.Modified;
            _db.SaveChanges();
        }

        public long GetApprovalDocumentIDByApprovalLineID(long alID)
        {
            long docID = 0;
            var al = _db.ApprovalLine.Find(alID);
            if (al != null)
            {
                docID = al.ApprovalDocumentID;
            }

            return docID;
        }

        public IQueryable<ApprovalDocument> GetApprovalDocumentsAll()
        {
            var ads = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false && m.IsApprovalEnd).OrderByDescending(m => m.RegDate).AsQueryable();
            return ads;
        }

        public IQueryable<ApprovalDocument> GetSaupbuApprovalDocumentsAll()
        {
            var ads = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false).OrderByDescending(m => m.RegDate).AsQueryable();
            return ads;
        }

        public IQueryable<ApprovalDocument> GetApprovalDocumentsIngAll()
        {
            var ads = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false).OrderByDescending(m => m.RegDate).AsQueryable();
            return ads;
        }

        public IQueryable<ApprovalDocument> GetApprovalDueDocumentsAll() {
            
            var ads = _db.ApprovalDocument.Where(m => m.IsSaveTemporary == false).OrderByDescending(m => m.RegDate).AsQueryable();
            return ads;
        }

        public ApprovalLine GetApprovalLineByCode(long alID) {
            var al = _db.ApprovalLine.Find(alID);
            return al;
        }

        public int GetAccountIdOnReturn(List<long> alIDs) {
            var alh = _db.ApprovalLineHistory.Where(m => alIDs.Contains(m.ApprovalLineID) && m.ApprovalTypeID == 3).OrderByDescending(m => m.ID).FirstOrDefault();
            int accountID = 0;
            if (alh != null) {
                accountID = alh.ApprovalLine.AccountID;
            }
            return accountID;
        }

        public ExpPaymentReq GetExpPaymentReqByDocCode(long docID) {
            var epr = _db.ExpPaymentReq.Where(m => m.DocumentID == docID).FirstOrDefault();
            return epr;
        }

        public ApprovalDocument GetApprovalDocumentByDocCode(string refno) {
            var doc = _db.ApprovalDocument.Where(m => m.DocumentNo == refno).FirstOrDefault();
            return doc;
        }

        public List<ApprovalDocumentRefferenceVM> GetApprovalDocumentRefferencesByBoxType(int pageCall, int pageCountCall, string searchStr, string startDateStr, string endDateStr, string accountName, string deptName, string docNo, string sorting, string isSecurity, int approvalDocumentTypeID, int accountID) {

            if (string.IsNullOrEmpty(searchStr)) {
                searchStr = "";
            }

            if (string.IsNullOrEmpty(startDateStr))
            {
                startDateStr = "";
            }

            if (string.IsNullOrEmpty(endDateStr))
            {
                endDateStr = "";
            }

            if (string.IsNullOrEmpty(accountName))
            {
                accountName = "";
            }

            if (string.IsNullOrEmpty(deptName))
            {
                deptName = "";
            }

            if (string.IsNullOrEmpty(docNo))
            {
                docNo = "";
            }

            if (string.IsNullOrEmpty(sorting))
            {
                sorting = "";
            }

            if (string.IsNullOrEmpty(isSecurity))
            {
                isSecurity = "all";
            }

            var lists = _db.Database.SqlQuery<ApprovalDocumentRefferenceVM>("GetApprovalDocumentRefferencesByBoxType @pageCall, @pageCountCall, @AccountId, @searchStr, @startDateStr, @endDateStr, @accountName, @deptName, @docNo, @sorting, @IsSecurity, @ApprovalDocumentTypeID ", new SqlParameter("@pageCall", pageCall), new SqlParameter("@pageCountCall", pageCountCall), new SqlParameter("@AccountId", accountID), new SqlParameter("@searchStr", searchStr), new SqlParameter("@startDateStr", startDateStr), new SqlParameter("@endDateStr", endDateStr), new SqlParameter("@accountName", accountName), new SqlParameter("@deptName", deptName), new SqlParameter("@docNo", docNo), new SqlParameter("@sorting", sorting), new SqlParameter("@IsSecurity", isSecurity), new SqlParameter("@ApprovalDocumentTypeID", approvalDocumentTypeID)).ToList();

            return lists;
        }

        public bool CheckChangeCorporation(long docID, int corporationID) {
            bool chkChange = false;
            var chk = _db.ApprovalDocument.Where(m => m.ID == docID && m.CorporationID == corporationID).Any();
            if (!chk) {
                chkChange = true;
            }
            return chkChange;
        }

        public List<FundExcelPM> GetFundExeDocuments(string startDate, string endDate, string docIDs) {
            var lists = _db.Database.SqlQuery<FundExcelPM>("SP_ExportExcel @startDate, @endDate, @docIDs ", new SqlParameter("@startDate", startDate), new SqlParameter("@endDate", endDate), new SqlParameter("@docIDs", docIDs)).ToList();

            return lists;
        }

        public List<FundExcelPM> GetFundExeTotDocuments(int fundExeManagerDocumentID, int fundExeManagerCorporationID, string searchStr, string isApproval, string payment, string startDateStr, string endDateStr)
        {
            var lists = _db.Database.SqlQuery<FundExcelPM>("SP_ExportExcelTot @startDate, @endDate, @fundExeManagerDocumentID,@fundExeManagerCorporationID,@searchStr,@isApproval,@payment ",new SqlParameter("@startDate", startDateStr), new SqlParameter("endDate", endDateStr), new SqlParameter("@fundExeManagerDocumentID", fundExeManagerDocumentID), new SqlParameter("@fundExeManagerCorporationID", fundExeManagerCorporationID),new SqlParameter("@searchStr", searchStr), new SqlParameter("@isApproval", isApproval), new SqlParameter("@payment", payment)).ToList();

            return lists;
        }

        //2022-06-17 : 결재라인에 사용중지된 직원이 있는경우 알림처리, 참조제외
        public string CheckAccountUseNot(long docID) {
            string results = "";
            var als = _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.Account.StateFlag == false && m.IsApproval == false && m.ApprovalDocument.AccountID != m.AccountID && m.ApprovalType != 1).Select(m => m.Account.AccountName).ToArray();
            results = string.Join(",", als);
            return results;
        }

    }
}
