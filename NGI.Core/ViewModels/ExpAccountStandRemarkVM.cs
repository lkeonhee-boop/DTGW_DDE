using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class ExpStandRemarkVM
    {
        public int ExpStandRemarkID { get; set; }
        public int ExpCompanyID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("표준적요명")]
        public string Name { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("표준적요명_표시언어")]
        public string NameEng { get; set; }
        public bool UseExp { get; set; }
        public bool UseCard { get; set; }
        public bool UseTrip { get; set; }
        public bool UseTax { get; set; }
        public bool UseYn { get; set; }
        public bool UsePre { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("부가세율")]
        public decimal VatRate { get; set; }
        public int ExpStandRemarkCID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("차변계정과목")]
        public string ExpStandRemarkC { get; set; }
        public int ExpStandRemarkCCode { get; set; }
        public int ExpStandRemarkDID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("대변계정과목")]
        public string ExpStandRemarkD { get; set; }
        public int ExpStandRemarkDCode { get; set; }
        public int ExpStandRemarkVID { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("부가세계정과목")]
        public string ExpStandRemarkV { get; set; }
        public int ExpStandRemarkVCode { get; set; }
        [CustomRequiredAttribute]
        [CustomDisplayNameAttribute("부가세그룹")]
        public int ExpVatCategoryID { get; set; }
        [CustomDisplayNameAttribute("적요카테고리")]
        public int ExpStandRemarkCategoryID { get; set; }
        
    }
}
