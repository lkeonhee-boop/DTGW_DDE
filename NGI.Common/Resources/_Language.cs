using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Common.Resources
{
    [global::System.CodeDom.Compiler.GeneratedCodeAttribute("System.Resources.Tools.StronglyTypedResourceBuilder", "15.0.0.0")]
    [global::System.Diagnostics.DebuggerNonUserCodeAttribute()]
    [global::System.Runtime.CompilerServices.CompilerGeneratedAttribute()]
    public class _Language
    {
        private static global::System.Resources.ResourceManager resourceMan;

        private static global::System.Globalization.CultureInfo resourceCulture;

        [global::System.Diagnostics.CodeAnalysis.SuppressMessageAttribute("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
        internal _Language() { }

        public static global::System.Resources.ResourceManager ResourceManager
        {
            get
            {
                if (object.ReferenceEquals(resourceMan, null))
                {
                    global::System.Resources.ResourceManager temp = new global::System.Resources.ResourceManager("NGI.Common.Resources.Language", typeof(_Language).Assembly);
                    resourceMan = temp;
                }
                return resourceMan;
            }
        }


        [global::System.ComponentModel.EditorBrowsableAttribute(global::System.ComponentModel.EditorBrowsableState.Advanced)]
        public static global::System.Globalization.CultureInfo Culture
        {
            get
            {
                return resourceCulture;
            }
            set
            {
                resourceCulture = value;
            }
        }
        //data-val-required
        public static string Get(string key, params object[] args)
        {
            if (string.IsNullOrWhiteSpace(key))
                key = "NO";
            string trans = ResourceManager.GetString(key, resourceCulture);
            if (string.IsNullOrEmpty(trans))
                trans = key;
            if (args != null && args.Count() > 0)
                trans = string.Format(trans, args);
            return trans;
        }
        public static string GetChangeCulture(string language, string key, params object[] args)
        {
            System.Globalization.CultureInfo cultureLan = new System.Globalization.CultureInfo(language);
            if (string.IsNullOrWhiteSpace(key))
                key = "NO";
            string trans = ResourceManager.GetString(key, cultureLan);
            if (string.IsNullOrEmpty(trans))
                trans = key;
            if (args != null && args.Count() > 0)
                trans = string.Format(trans, args);
            return trans;
        }
    }
}
