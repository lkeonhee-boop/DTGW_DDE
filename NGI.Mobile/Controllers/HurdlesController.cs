using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NGI.Mobile.Controllers
{
    public class HurdlesController : Controller
    {
        public ActionResult Error(string errorState)
        {
            ViewBag.ErrorState = errorState;
            return View();
        }
    }
}