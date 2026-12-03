using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Common.Resources
{
    public class CustomRequiredAttribute : ValidationAttribute
    {
        public CustomRequiredAttribute()
        {
            ErrorMessage = _Language.Get("{0}이(가) 필요합니다");
        }

        public override bool IsValid(object value)
        {
            if (value != null && !string.IsNullOrEmpty(value.ToString()))
            {
                return true;
            }

            ErrorMessage = _Language.Get("{0}이(가) 필요합니다");

            return false; // base.IsValid(value);
        }
    }


}
