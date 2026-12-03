using NGI.Core;
using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Web.Filters
{
    public class AuditTrail : ActionFilterAttribute
    {
        public int AuditLevel { get; set; }//1:5H, 2:5H+Detail, 3:5H+Detail+Etc[Header외]
        public int Act { get; set; }
        public int DirectObject { get; set; }
        public long AuditID { get; set; }

        public override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            AuditID = 0;

            var accountID = (int)filterContext.Controller.ViewBag.USERID;
            if (accountID != 0)
            {
                using (var _db = new GroupwareEntities())
                {
                    var accountName = _db.Account.Where(m => m.ID == accountID).Select(m => m.AccountName).FirstOrDefault();
                    var request = filterContext.HttpContext.Request;
                    ServiceAudit audit = new ServiceAudit
                    {
                        AccountID = accountID,
                        Name = accountName,
                        WhenDate = DateTime.Now,
                        WhereString = request.RawUrl,
                        DirectObject = DirectObject,
                        Act = Act,
                        LogLevel = AuditLevel,
                        IPAddress = request.ServerVariables["HTTP_X_FORWARDED_FOR"] ?? request.UserHostAddress
                    };

                    if (AuditLevel > 1)
                    {
                        ServiceAuditDetail auditDetail = new ServiceAuditDetail
                        {
                            Detail = SerializeRequest(request),
                            SaveType = 1//1: Input 로그, 2: Validation 로그, 3:요청처리결과로그,4:DB저장로그(origin),5:4:DB저장로그(new)
                        };
                        audit.ServiceAuditDetail.Add(auditDetail);
                    }

                    _db.ServiceAudit.Add(audit);
                    _db.SaveChanges();
                    AuditID = audit.ID;
                    // 액션에서 같은 요청의 감사로그 ID 를 쓸 수 있도록 (필터 인스턴스는 요청 간 공유되므로 속성 대신 HttpContext 에 보관)
                    filterContext.HttpContext.Items["AuditTrail.AuditID"] = audit.ID;
                }
            }
        }

        public override void OnResultExecuted(ResultExecutedContext filterContext)
        {
            if (AuditLevel > 1)
            {
                var modelStates = filterContext.Controller.ViewData.ModelState;
                var message = string.Join("|", modelStates.Values
                                                .SelectMany(v => v.Errors)
                                                .Select(e => e.ErrorMessage));
                if (!string.IsNullOrEmpty(message) && AuditID != 0)
                {
                    ServiceAuditDetail auditDetail = new ServiceAuditDetail
                    {
                        ServiceAuditID = AuditID,
                        Detail = message,
                        SaveType = 2//1: Input 로그, 2: Validation 로그, 3:요청처리결과로그,4:DB저장로그(origin),5:4:DB저장로그(new)
                    };

                    using (var _db = new GroupwareEntities())
                    {
                        _db.ServiceAuditDetail.Add(auditDetail);
                        _db.SaveChanges();

                    }

                }
            }

            var status = filterContext.Controller.ControllerContext.HttpContext.Response.StatusDescription;
            if (status == "OK" && AuditID != 0)
            {
                ServiceAuditDetail auditDetail = new ServiceAuditDetail
                {
                    ServiceAuditID = AuditID,
                    Detail = "Status:OK",
                    SaveType = 3//1: Input 로그, 2: Validation 로그, 3:요청처리결과로그,4:DB저장로그(origin),5:4:DB저장로그(new)
                };
                using (var _db = new GroupwareEntities())
                {
                    _db.ServiceAuditDetail.Add(auditDetail);
                    _db.SaveChanges();

                }
            }
        }

        private string SerializeRequest(HttpRequestBase request)
        {
            string[] Input;
            string[] Value;
            switch (AuditLevel)
            {
                case 0:
                case 1:
                default:
                    return "";
                case 2:
                    List<string> formVals = new List<string>();
                    request.Form.AllKeys
                        .Where(m => m.ToString() != "__RequestVerificationToken" && m.ToString() != "X-Requested-With")
                        .ToList()
                        .ForEach(x => formVals.Add(request.Unvalidated.Form[x]));//html 허용
                    Value = formVals.ToArray();
                    Input = request.Form.AllKeys.Where(m => m.ToString() != "__RequestVerificationToken" && m.ToString() != "X-Requested-With").ToArray();

                    string detail = "";
                    for (int i = 0; i < Input.Length; i++)
                    {
                        Value[i] = Value[i].Replace(",", " ");
                        detail = detail + Input[i] + "|" + Value[i];
                        if ((i + 1) < Input.Length)
                        {
                            detail = detail + ",";
                        }
                    }

                    //return Json.Encode(new { Input, Value });
                    return detail;
            }
        }



    }
}