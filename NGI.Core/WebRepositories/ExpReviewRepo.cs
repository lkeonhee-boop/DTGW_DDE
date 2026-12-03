using NGI.Core.Models;
using NGI.Core.ViewModels;
using NGI.Core.WebInterfaces;
using System;
using System.Collections.Generic;
using System.Linq;

namespace NGI.Core.WebRepositories
{
    /// <summary>
    /// 2026-12-03 지출결의서 검토 (재경팀)
    /// - 대상: 상신된 지출결의서(일반, 법인카드: CustomType 1) / E-Tax 거래처(5) / E-Tax 임직원(6)
    /// - 라인: ExpGeneral, ExpGeneralCardDetail, ExpTaxBill, ExpCustomerTaxBill, ExpETaxBill
    /// - 손익 라인: 비용계정 코드(MainAccountID) 첫 자리가 4~9 (1~3 = 자산/부채/자본 → 검토 대상 아님)
    /// </summary>
    public class ExpReviewRepo : IExpReview
    {
        public static readonly int[] TargetCustomTypes = { 1, 5, 6 };
        private static readonly string[] PLAccountPrefixes = { "4", "5", "6", "7", "8", "9" };
        private const int DirectObject = (int)NGI.Common.Enums.ServiceDirectObject.지출결의서검토;

        protected GroupwareEntities _db;
        public ExpReviewRepo(GroupwareEntities db)
        {
            _db = db;
        }

        public static bool IsPLAccount(string mainAccountID)
        {
            return !string.IsNullOrEmpty(mainAccountID) && PLAccountPrefixes.Contains(mainAccountID.Substring(0, 1));
        }

        public static string PLCategoryText(int? value)
        {
            switch (value)
            {
                case 1: return "영업";
                case 2: return "투자";
                case 3: return "재무";
                default: return "";
            }
        }

        #region 조회조건
        public List<ExpReviewOptionVM> GetDocTypeOptions()
        {
            return _db.ApprovalDocumentType
                      .Where(m => TargetCustomTypes.Contains(m.CustomType))
                      .OrderBy(m => m.CustomType).ThenBy(m => m.ID)
                      .Select(m => new ExpReviewOptionVM { ID = m.ID, Text = m.Name })
                      .ToList();
        }

        public List<ExpReviewOptionVM> GetCorporationOptions()
        {
            return _db.ApprovalCorporation
                      .OrderBy(m => m.ID)
                      .Select(m => new ExpReviewOptionVM { ID = m.ID, Text = m.Name })
                      .ToList();
        }
        #endregion

        #region 결의서 목록
        private class LineInfo
        {
            public long DocID { get; set; }
            public decimal TotalAmt { get; set; }
            public string AccountCode { get; set; }
            public int? PLCategory { get; set; }
            public bool ReviewYn { get; set; }
            public int? ReviewAccountID { get; set; }
            public DateTime? ReviewDate { get; set; }
        }

        private List<LineInfo> GetLineInfos(List<long> ids)
        {
            var list = new List<LineInfo>();
            list.AddRange(_db.ExpGeneral.Where(m => ids.Contains(m.ApprovalDocumentID))
                .Select(m => new LineInfo { DocID = m.ApprovalDocumentID, TotalAmt = m.TotalAmt, AccountCode = m.ExpAccount.MainAccountID, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn, ReviewAccountID = m.ReviewAccountID, ReviewDate = m.ReviewDate }).ToList());
            list.AddRange(_db.ExpGeneralCardDetail.Where(m => ids.Contains(m.ExpGeneralCard.ApprovalDocumentID))
                .Select(m => new LineInfo { DocID = m.ExpGeneralCard.ApprovalDocumentID, TotalAmt = m.TotalAmt, AccountCode = m.ExpAccount.MainAccountID, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn, ReviewAccountID = m.ReviewAccountID, ReviewDate = m.ReviewDate }).ToList());
            list.AddRange(_db.ExpTaxBill.Where(m => ids.Contains(m.ApprovalDocumentID))
                .Select(m => new LineInfo { DocID = m.ApprovalDocumentID, TotalAmt = m.TotalAmt, AccountCode = m.ExpAccount.MainAccountID, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn, ReviewAccountID = m.ReviewAccountID, ReviewDate = m.ReviewDate }).ToList());
            list.AddRange(_db.ExpCustomerTaxBill.Where(m => ids.Contains(m.ApprovalDocumentID))
                .Select(m => new LineInfo { DocID = m.ApprovalDocumentID, TotalAmt = m.TotalAmt, AccountCode = m.ExpAccount.MainAccountID, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn, ReviewAccountID = m.ReviewAccountID, ReviewDate = m.ReviewDate }).ToList());
            list.AddRange(_db.ExpETaxBill.Where(m => ids.Contains(m.ApprovalDocumentID))
                .Select(m => new LineInfo { DocID = m.ApprovalDocumentID, TotalAmt = m.TotalAmt, AccountCode = m.ExpAccount.MainAccountID, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn, ReviewAccountID = m.ReviewAccountID, ReviewDate = m.ReviewDate }).ToList());
            return list;
        }

        /// <summary>반려(작성자에게 돌아간) 문서: 작성자 라인이 현재 차례이고 마지막 결재 이력이 반려(3)</summary>
        private HashSet<long> GetReturnedDocIDs(List<long> ids)
        {
            var drafterCurrent = _db.ApprovalLine
                .Where(l => ids.Contains(l.ApprovalDocumentID) && l.OrderNo == 1 && l.IsCurrent)
                .Select(l => l.ApprovalDocumentID).Distinct().ToList();
            if (drafterCurrent.Count == 0) return new HashSet<long>();

            var lastTypes = _db.ApprovalLineHistory
                .Where(h => drafterCurrent.Contains(h.ApprovalLine.ApprovalDocumentID))
                .GroupBy(h => h.ApprovalLine.ApprovalDocumentID)
                .Select(g => new { DocID = g.Key, Type = g.OrderByDescending(h => h.ID).Select(h => h.ApprovalTypeID).FirstOrDefault() })
                .ToList();
            return new HashSet<long>(lastTypes.Where(m => m.Type == 3).Select(m => m.DocID));
        }

        public List<ExpReviewDocVM> GetDocs(DateTime fromDate, DateTime toDate, int? docTypeID, int? corpID, int? status, int? plCategory, string searchStr)
        {
            var toExclusive = toDate.Date.AddDays(1);
            var query = _db.ApprovalDocument.Where(m => !m.IsSaveTemporary
                                                     && TargetCustomTypes.Contains(m.ApprovalDocumentType.CustomType)
                                                     && m.RegDate >= fromDate && m.RegDate < toExclusive);
            if (docTypeID != null && docTypeID != 0) query = query.Where(m => m.ApprovalDocumentTypeID == docTypeID);
            if (corpID != null && corpID != 0) query = query.Where(m => m.CorporationID == corpID);
            if (!string.IsNullOrWhiteSpace(searchStr))
            {
                var s = searchStr.Trim();
                query = query.Where(m => m.DocumentNo.Contains(s) || m.Title.Contains(s) || m.Account.AccountName.Contains(s));
            }

            var docs = query.Select(m => new
            {
                m.ID,
                m.DocumentNo,
                DocTypeName = m.ApprovalDocumentType.Name,
                m.ApprovalDocumentType.CustomType,
                WriterName = m.Account.AccountName,
                CorporationName = m.ApprovalCorporation.Name,
                m.RegDate,
                m.IsApprovalEnd
            }).ToList();
            if (docs.Count == 0) return new List<ExpReviewDocVM>();

            var ids = docs.Select(m => m.ID).ToList();
            var lines = GetLineInfos(ids).ToLookup(m => m.DocID);
            var returned = GetReturnedDocIDs(ids);
            var approvals = _db.ExpReviewDocument.Where(m => ids.Contains(m.ApprovalDocumentID)).ToDictionary(m => m.ApprovalDocumentID);

            var reviewerIDs = approvals.Values.Select(m => m.ReviewAccountID)
                .Concat(lines.SelectMany(g => g).Where(m => m.ReviewAccountID != null).Select(m => m.ReviewAccountID.Value))
                .Distinct().ToList();
            var names = _db.Account.Where(m => reviewerIDs.Contains(m.ID)).ToDictionary(m => m.ID, m => m.AccountName);

            var result = new List<ExpReviewDocVM>();
            foreach (var d in docs)
            {
                var docLines = lines[d.ID].ToList();
                var plLines = docLines.Where(m => IsPLAccount(m.AccountCode)).ToList();

                ExpReviewDocument approval;
                approvals.TryGetValue(d.ID, out approval);

                int st = d.IsApprovalEnd ? ExpReviewStatus.Completed
                       : returned.Contains(d.ID) ? ExpReviewStatus.Returned
                       : approval != null ? ExpReviewStatus.Approved
                       : ExpReviewStatus.Reviewing;

                int? reviewerID = approval != null ? approval.ReviewAccountID
                    : docLines.Where(m => m.ReviewAccountID != null).OrderByDescending(m => m.ReviewDate).Select(m => m.ReviewAccountID).FirstOrDefault();
                string reviewerName = null;
                if (reviewerID != null) names.TryGetValue(reviewerID.Value, out reviewerName);

                result.Add(new ExpReviewDocVM
                {
                    ID = d.ID,
                    DocumentNo = d.DocumentNo,
                    DocTypeName = d.DocTypeName,
                    CustomType = d.CustomType,
                    WriterName = d.WriterName,
                    CorporationName = d.CorporationName,
                    RegDate = d.RegDate,
                    TotalAmt = docLines.Sum(m => m.TotalAmt),
                    PLLineCount = plLines.Count,
                    ReviewedCount = plLines.Count(m => m.ReviewYn),
                    Status = st,
                    ReviewerName = reviewerName
                });

                if (plCategory != null && plCategory != 0)
                {
                    // 손익범주 조건: 해당 손익범주로 지정된 손익 라인이 있는 결의서 (-1 = 미지정 라인이 있는 결의서)
                    bool match = plCategory == -1 ? plLines.Any(m => m.PLCategory == null) : plLines.Any(m => m.PLCategory == plCategory);
                    if (!match) result.RemoveAt(result.Count - 1);
                }
            }

            if (status != null && status != 0) result = result.Where(m => m.Status == status).ToList();
            return result.OrderByDescending(m => m.RegDate).ThenByDescending(m => m.ID).ToList();
        }

        public ExpReviewDocVM GetDoc(long docID)
        {
            var d = _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => new { m.RegDate }).FirstOrDefault();
            if (d == null) return null;
            return GetDocs(d.RegDate.Date, d.RegDate.Date, null, null, null, null, null).FirstOrDefault(m => m.ID == docID);
        }
        #endregion

        #region 라인
        private class LineRow
        {
            public string Kind { get; set; }
            public long ID { get; set; }
            public string Remark { get; set; }
            public decimal TotalAmt { get; set; }
            public DateTime? AccountingDate { get; set; }
            public int ExpStandRemarkID { get; set; }
            public string StandRemarkName { get; set; }
            public string AccountCode { get; set; }
            public string AccountName { get; set; }
            public int ExpCostCenterID { get; set; }
            public string CostCenterName { get; set; }
            public int? PLCategory { get; set; }
            public bool ReviewYn { get; set; }
        }

        private List<LineRow> GetLineRows(long docID)
        {
            var rows = new List<LineRow>();
            rows.AddRange(_db.ExpGeneral.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID)
                .Select(m => new LineRow { Kind = ExpReviewLineKind.General, ID = m.ID, Remark = m.ExpRemark, TotalAmt = m.TotalAmt, AccountingDate = m.AccountingDate, ExpStandRemarkID = m.ExpStandRemarkID, StandRemarkName = m.ExpStandRemark.Name, AccountCode = m.ExpAccount.MainAccountID, AccountName = m.ExpAccount.Name, ExpCostCenterID = m.ExpCostCenterID, CostCenterName = m.ExpCostCenter.Name, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn }).ToList());
            rows.AddRange(_db.ExpGeneralCardDetail.Where(m => m.ExpGeneralCard.ApprovalDocumentID == docID).OrderBy(m => m.GeneralCardID).ThenBy(m => m.ID)
                .Select(m => new LineRow { Kind = ExpReviewLineKind.Card, ID = m.ID, Remark = m.ExpRemark, TotalAmt = m.TotalAmt, AccountingDate = m.ExpGeneralCard.AccountingDate, ExpStandRemarkID = m.ExpStandRemarkID, StandRemarkName = m.ExpStandRemark.Name, AccountCode = m.ExpAccount.MainAccountID, AccountName = m.ExpAccount.Name, ExpCostCenterID = m.ExpCostCenterID, CostCenterName = m.ExpCostCenter.Name, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn }).ToList());
            rows.AddRange(_db.ExpTaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID)
                .Select(m => new LineRow { Kind = ExpReviewLineKind.TaxBill, ID = m.ID, Remark = m.Memo, TotalAmt = m.TotalAmt, AccountingDate = m.AccountingDate, ExpStandRemarkID = m.ExpStandRemarkID, StandRemarkName = m.ExpStandRemark.Name, AccountCode = m.ExpAccount.MainAccountID, AccountName = m.ExpAccount.Name, ExpCostCenterID = m.ExpCostCenterID, CostCenterName = m.ExpCostCenter.Name, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn }).ToList());
            rows.AddRange(_db.ExpCustomerTaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID)
                .Select(m => new LineRow { Kind = ExpReviewLineKind.CustomerTaxBill, ID = m.ID, Remark = m.Memo, TotalAmt = m.TotalAmt, AccountingDate = m.AccountingDate, ExpStandRemarkID = m.ExpStandRemarkID, StandRemarkName = m.ExpStandRemark.Name, AccountCode = m.ExpAccount.MainAccountID, AccountName = m.ExpAccount.Name, ExpCostCenterID = m.ExpCostCenterID, CostCenterName = m.ExpCostCenter.Name, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn }).ToList());
            rows.AddRange(_db.ExpETaxBill.Where(m => m.ApprovalDocumentID == docID).OrderBy(m => m.ID)
                .Select(m => new LineRow { Kind = ExpReviewLineKind.ETaxBill, ID = m.ID, Remark = m.Memo, TotalAmt = m.TotalAmt, AccountingDate = m.AccountingDate, ExpStandRemarkID = m.ExpStandRemarkID, StandRemarkName = m.ExpStandRemark.Name, AccountCode = m.ExpAccount.MainAccountID, AccountName = m.ExpAccount.Name, ExpCostCenterID = m.ExpCostCenterID, CostCenterName = m.ExpCostCenter.Name, PLCategory = m.PLCategory, ReviewYn = m.ReviewYn }).ToList());
            return rows;
        }

        public List<ExpReviewLineVM> GetLines(long docID)
        {
            var rows = GetLineRows(docID);
            var historyKeys = GetHistoryKeys(docID);
            int no = 0;
            return rows.Select(r => new ExpReviewLineVM
            {
                Key = r.Kind + ":" + r.ID,
                No = ++no,
                Remark = r.Remark,
                TotalAmt = r.TotalAmt,
                AccountingDate = r.AccountingDate,
                ExpStandRemarkID = r.ExpStandRemarkID,
                StandRemarkName = r.StandRemarkName,
                AccountCode = r.AccountCode,
                AccountName = r.AccountName,
                ExpCostCenterID = r.ExpCostCenterID,
                CostCenterName = r.CostCenterName,
                IsPL = IsPLAccount(r.AccountCode),
                PLCategory = r.PLCategory,
                ReviewYn = r.ReviewYn,
                HasHistory = historyKeys.Contains(r.Kind + ":" + r.ID)
            }).ToList();
        }

        /// <summary>결의서 작성자의 법인(ExpCompany)</summary>
        private int? GetExpCompanyID(long docID)
        {
            return _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => m.Account.ExpCompanyID).FirstOrDefault();
        }

        public List<ExpReviewOptionVM> GetStandRemarkOptions(long docID)
        {
            var corID = GetExpCompanyID(docID) ?? 0;
            var list = (from s in _db.ExpStandRemark
                        where s.ExpCompanyID == corID && s.UseYn
                        let acc = (from x in _db.ExpAccountStandRemark
                                   join a in _db.ExpAccount on x.ExpAccountID equals a.ID
                                   where x.StandRemarkID == s.ID && x.PartType == "C"
                                   select new { a.MainAccountID, a.Name }).FirstOrDefault()
                        orderby s.Code
                        select new { s.ID, s.Code, s.Name, AccCode = acc.MainAccountID, AccName = acc.Name }).ToList();
            return list.Select(m => new ExpReviewOptionVM
            {
                ID = m.ID,
                Text = m.Name + (string.IsNullOrEmpty(m.AccCode) ? "" : " (" + m.AccCode + " " + m.AccName + ")")
            }).ToList();
        }

        public List<ExpReviewOptionVM> GetCostCenterOptions(long docID)
        {
            var corpName = _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => m.ApprovalCorporation.Name).FirstOrDefault();
            return _db.ExpCostCenter.Where(m => m.UseYn && m.DTBUSINESSUNIT == corpName)
                      .OrderBy(m => m.Name)
                      .Select(m => new ExpReviewOptionVM { ID = m.ID, Text = m.Name + " (" + m.CostCode + ")" })
                      .ToList();
        }
        #endregion

        #region 저장 / 검토 승인 / 반려
        /// <summary>검토 화면에서 수정 가능한 상태인지 (결재 진행 중 + 반려 아님 + 검토 승인 전)</summary>
        private string CheckEditable(long docID)
        {
            var doc = GetDoc(docID);
            if (doc == null) return "결의서를 찾을 수 없습니다";
            switch (doc.Status)
            {
                case ExpReviewStatus.Completed: return "결재가 완료된 결의서는 수정할 수 없습니다";
                case ExpReviewStatus.Returned: return "반려된 결의서는 수정할 수 없습니다";
                case ExpReviewStatus.Approved: return "이미 검토 승인된 결의서입니다";
            }
            return null;
        }

        private class Editable
        {
            public string Kind;
            public object Entity;
            public int ExpStandRemarkID { get { return (int)Get("ExpStandRemarkID"); } set { Set("ExpStandRemarkID", value); } }
            public int ExpAccountID { get { return (int)Get("ExpAccountID"); } set { Set("ExpAccountID", value); } }
            public int ExpCostCenterID { get { return (int)Get("ExpCostCenterID"); } set { Set("ExpCostCenterID", value); } }
            public int? PLCategory { get { return (int?)Get("PLCategory"); } set { Set("PLCategory", value); } }
            public bool ReviewYn { get { return (bool)Get("ReviewYn"); } set { Set("ReviewYn", value); } }
            public int? ReviewAccountID { set { Set("ReviewAccountID", value); } }
            public DateTime? ReviewDate { set { Set("ReviewDate", value); } }
            private object Get(string name) { return Entity.GetType().GetProperty(name).GetValue(Entity); }
            private void Set(string name, object value) { Entity.GetType().GetProperty(name).SetValue(Entity, value); }
        }

        private Editable FindLine(long docID, string key)
        {
            if (string.IsNullOrEmpty(key) || key.Length < 3 || key[1] != ':') return null;
            long id;
            if (!long.TryParse(key.Substring(2), out id)) return null;
            var kind = key.Substring(0, 1);
            object entity = null;
            switch (kind)
            {
                case ExpReviewLineKind.General: entity = _db.ExpGeneral.FirstOrDefault(m => m.ID == id && m.ApprovalDocumentID == docID); break;
                case ExpReviewLineKind.Card: entity = _db.ExpGeneralCardDetail.FirstOrDefault(m => m.ID == id && m.ExpGeneralCard.ApprovalDocumentID == docID); break;
                case ExpReviewLineKind.TaxBill: entity = _db.ExpTaxBill.FirstOrDefault(m => m.ID == id && m.ApprovalDocumentID == docID); break;
                case ExpReviewLineKind.CustomerTaxBill: entity = _db.ExpCustomerTaxBill.FirstOrDefault(m => m.ID == id && m.ApprovalDocumentID == docID); break;
                case ExpReviewLineKind.ETaxBill: entity = _db.ExpETaxBill.FirstOrDefault(m => m.ID == id && m.ApprovalDocumentID == docID); break;
            }
            return entity == null ? null : new Editable { Kind = kind, Entity = entity };
        }

        public int SaveLines(long docID, List<ExpReviewLineSaveVM> items, int accountID, long? auditID, out string message)
        {
            message = CheckEditable(docID);
            if (message != null) return 0;
            if (items == null || items.Count == 0) return 0;

            var corID = GetExpCompanyID(docID) ?? 0;
            var corpName = _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => m.ApprovalCorporation.Name).FirstOrDefault();
            var docNo = _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => m.DocumentNo).FirstOrDefault();

            var before = GetLineRows(docID).ToDictionary(r => r.Kind + ":" + r.ID);
            var lineNos = before.Keys.Select((k, i) => new { k, i }).ToDictionary(m => m.k, m => m.i + 1);
            var now = DateTime.Now;
            var changes = new List<ExpReviewChangeVM>();

            foreach (var item in items.GroupBy(m => m.Key).Select(g => g.Last()))
            {
                LineRow old;
                if (item.Key == null || !before.TryGetValue(item.Key, out old)) continue;
                var line = FindLine(docID, item.Key);
                if (line == null) continue;

                var fields = new List<ExpReviewFieldChangeVM>();

                // 비용계정(표준적요): 같은 법인의 사용 중인 표준적요만, 계정은 차변(C) 계정으로
                if (item.ExpStandRemarkID != 0 && item.ExpStandRemarkID != old.ExpStandRemarkID)
                {
                    var remark = _db.ExpStandRemark.FirstOrDefault(m => m.ID == item.ExpStandRemarkID && m.ExpCompanyID == corID && m.UseYn);
                    if (remark == null) { message = "선택할 수 없는 표준적요입니다 (라인 " + lineNos[item.Key] + ")"; return 0; }
                    var acc = (from x in _db.ExpAccountStandRemark
                               join a in _db.ExpAccount on x.ExpAccountID equals a.ID
                               where x.StandRemarkID == remark.ID
                               orderby (x.PartType == "C" ? 0 : 1), x.ID
                               select a).FirstOrDefault();
                    if (acc == null) { message = "표준적요에 연결된 계정이 없습니다 (라인 " + lineNos[item.Key] + ")"; return 0; }

                    line.ExpStandRemarkID = remark.ID;
                    line.ExpAccountID = acc.ID;
                    fields.Add(new ExpReviewFieldChangeVM
                    {
                        Field = "비용계정(표준적요)",
                        Before = old.StandRemarkName + " (" + old.AccountCode + " " + old.AccountName + ")",
                        After = remark.Name + " (" + acc.MainAccountID + " " + acc.Name + ")"
                    });
                    old.AccountCode = acc.MainAccountID;   // 아래 손익 여부 판단은 바뀐 계정 기준
                }

                // 코스트센터: 결의서 사업부의 사용 중인 코스트센터만
                if (item.ExpCostCenterID != 0 && item.ExpCostCenterID != old.ExpCostCenterID)
                {
                    var cc = _db.ExpCostCenter.FirstOrDefault(m => m.ID == item.ExpCostCenterID && m.UseYn && m.DTBUSINESSUNIT == corpName);
                    if (cc == null) { message = "선택할 수 없는 코스트센터입니다 (라인 " + lineNos[item.Key] + ")"; return 0; }
                    line.ExpCostCenterID = cc.ID;
                    fields.Add(new ExpReviewFieldChangeVM { Field = "코스트센터", Before = old.CostCenterName, After = cc.Name });
                }

                // 손익범주 / 검토 여부: 손익 라인만 (비손익 라인은 비움)
                bool isPL = IsPLAccount(old.AccountCode);
                int? plCategory = isPL && item.PLCategory >= 1 && item.PLCategory <= 3 ? item.PLCategory : null;
                bool reviewYn = isPL && item.ReviewYn;
                if (plCategory != old.PLCategory)
                {
                    line.PLCategory = plCategory;
                    fields.Add(new ExpReviewFieldChangeVM { Field = "손익범주", Before = PLCategoryText(old.PLCategory), After = PLCategoryText(plCategory) });
                }
                if (reviewYn != old.ReviewYn)
                {
                    line.ReviewYn = reviewYn;
                    fields.Add(new ExpReviewFieldChangeVM { Field = "검토 여부", Before = old.ReviewYn ? "검토완료" : "미검토", After = reviewYn ? "검토완료" : "미검토" });
                }

                if (fields.Count == 0) continue;
                line.ReviewAccountID = accountID;
                line.ReviewDate = now;
                changes.Add(new ExpReviewChangeVM { DocumentNo = docNo, Key = item.Key, No = lineNos[item.Key], Remark = old.Remark, Fields = fields });
            }

            if (changes.Count == 0) return 0;

            WriteAudit(auditID, docID, docNo, "라인 저장", changes);
            _db.SaveChanges();
            return changes.Count;
        }

        public string ApproveDoc(long docID, int accountID, long? auditID)
        {
            var message = CheckEditable(docID);
            if (message != null) return message;

            var plLines = GetLineRows(docID).Where(r => IsPLAccount(r.AccountCode)).ToList();
            if (plLines.Any(r => !r.ReviewYn)) return "손익계정 라인이 모두 '검토완료'일 때 검토 승인할 수 있습니다";

            _db.ExpReviewDocument.Add(new ExpReviewDocument { ApprovalDocumentID = docID, ReviewAccountID = accountID, ReviewDate = DateTime.Now });
            var docNo = _db.ApprovalDocument.Where(m => m.ID == docID).Select(m => m.DocumentNo).FirstOrDefault();
            WriteAudit(auditID, docID, docNo, "검토 승인", null);
            _db.SaveChanges();
            return null;
        }

        public long GetCurrentApprovalLineID(long docID)
        {
            return _db.ApprovalLine.Where(m => m.ApprovalDocumentID == docID && m.IsCurrent && m.OrderNo > 1 && m.ApprovalType != 1)
                      .OrderBy(m => m.OrderNo).Select(m => m.ID).FirstOrDefault();
        }

        public void ClearReviewApproval(long docID)
        {
            var row = _db.ExpReviewDocument.Find(docID);
            if (row != null)
            {
                _db.ExpReviewDocument.Remove(row);
                _db.SaveChanges();
            }
        }

        /// <summary>
        /// [AuditTrail] 이 남긴 이번 요청의 감사로그에 결의서 표시 + 변경 전/후(JSON) 기록
        /// WhereString 의 "(#문서ID)" 로 결의서별 이력을 찾는다.
        /// </summary>
        private void WriteAudit(long? auditID, long docID, string docNo, string action, List<ExpReviewChangeVM> changes)
        {
            if (auditID == null) return;
            var audit = _db.ServiceAudit.Find(auditID.Value);
            if (audit == null) return;
            audit.WhereString = "지출결의서 검토 " + action + " : " + docNo + " (#" + docID + ")";
            if (changes != null && changes.Count > 0)
            {
                // 1: Input 로그, 2: Validation 로그, 3: 요청처리결과로그, 4: DB저장로그(origin), 5: DB저장로그(new)
                _db.ServiceAuditDetail.Add(new ServiceAuditDetail
                {
                    ServiceAuditID = audit.ID,
                    SaveType = 5,
                    Detail = Newtonsoft.Json.JsonConvert.SerializeObject(changes)
                });
            }
        }
        #endregion

        #region 변경 이력 (감사로그)
        private List<Tuple<ServiceAudit, List<ExpReviewChangeVM>>> GetDocAudits(long docID)
        {
            var marker = "(#" + docID + ")";
            var audits = _db.ServiceAudit.Where(m => m.DirectObject == DirectObject && m.WhereString.Contains(marker))
                            .OrderBy(m => m.ID).ToList();
            var result = new List<Tuple<ServiceAudit, List<ExpReviewChangeVM>>>();
            foreach (var a in audits)
            {
                var detail = a.ServiceAuditDetail.Where(m => m.SaveType == 5).OrderBy(m => m.ID).FirstOrDefault();
                if (detail == null || string.IsNullOrEmpty(detail.Detail)) continue;
                try
                {
                    var changes = Newtonsoft.Json.JsonConvert.DeserializeObject<List<ExpReviewChangeVM>>(detail.Detail);
                    if (changes != null) result.Add(Tuple.Create(a, changes));
                }
                catch (Newtonsoft.Json.JsonException) { }
            }
            return result;
        }

        private HashSet<string> GetHistoryKeys(long docID)
        {
            return new HashSet<string>(GetDocAudits(docID).SelectMany(t => t.Item2).Select(c => c.Key));
        }

        public List<ExpReviewHistoryVM> GetLineHistory(long docID, string key)
        {
            return GetDocAudits(docID)
                .SelectMany(t => t.Item2.Where(c => c.Key == key)
                    .Select(c => new ExpReviewHistoryVM { WhenDate = t.Item1.WhenDate, AccountName = t.Item1.Name, Fields = c.Fields ?? new List<ExpReviewFieldChangeVM>() }))
                .OrderByDescending(m => m.WhenDate)
                .ToList();
        }
        #endregion
    }
}
