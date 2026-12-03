using NGI.Common.Resources;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.ViewModels
{
    public class LoginVM
    {
        [CustomRequiredAttribute]
        //[Required(ErrorMessage = "{0} 필드가 필요합니다.")]
        [CustomDisplayNameAttribute("이메일")]
        [EmailAddress]
        public string Email { get; set; }

        //[CustomRequiredAttribute]
        [CustomRequiredAttribute]
        [DataType(DataType.Password)]
        [CustomDisplayNameAttribute("암호")]
        public string Password { get; set; }
        [CustomDisplayNameAttribute("비밀키")]
        public string SecurityKey { get; set; }

        [CustomDisplayNameAttribute("이메일 저장")]
        public bool RememberMe { get; set; }

        public string ReturnURL { get; set; }
    }
}
