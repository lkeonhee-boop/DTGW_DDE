using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Common.Resources
{
    public class CustomDisplayNameAttribute : DisplayNameAttribute
    {
        private readonly string Name;
        public CustomDisplayNameAttribute(string Name)
            : base()
        {
            this.Name = Name;
        }


        public override string DisplayName
        {
            get
            {
                return _Language.Get(Name);
            }
        }
    }
}
