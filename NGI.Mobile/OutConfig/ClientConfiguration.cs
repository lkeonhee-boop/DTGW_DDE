using System;
using System.Configuration;

namespace NGI.Mobile.OutConfig
{
    /// <summary>
    /// D365 연동 접속 정보.
    /// 실제 값은 Web.config 의 appSettings file="AppSettings.Secrets.config" (git 제외) 에서 읽는다.
    /// 키 형식: D365:{OneBox|TEST|LIVE}:{속성명}  — AppSettings.Secrets.config.example 참고
    /// </summary>
    public partial class ClientConfiguration
    {
        /*
            aosUri– Dynamics 365 for Finance and Operations AOS URL
            activeDirectoryTenant– The Azure AD / AD FS tenant (authority)
            activeDirectoryClientAppId– The client ID of the app registration
            activeDirectoryClientAppSecret– The secret key of the app registration
            activeDirectoryResource– The AOS URL (no trailing slash)
        */

        public static ClientConfiguration Default { get { return ClientConfiguration.OneBox; } }

        public static ClientConfiguration OneBox = Load("OneBox");   // Local VM or Azure VM
        public static ClientConfiguration TEST = Load("TEST");       // TEST On-Prem
        public static ClientConfiguration LIVE = Load("LIVE");       // Live On-Prem

        private static ClientConfiguration Load(string env)
        {
            Func<string, string> get = name => ConfigurationManager.AppSettings["D365:" + env + ":" + name] ?? string.Empty;
            return new ClientConfiguration()
            {
                UriString = get("UriString"),
                ActiveDirectoryResource = get("ActiveDirectoryResource"),
                ActiveDirectoryTenant = get("ActiveDirectoryTenant"),
                ActiveDirectoryClientAppId = get("ActiveDirectoryClientAppId"),
                ActiveDirectoryClientAppSecret = get("ActiveDirectoryClientAppSecret"),
                UserName = get("UserName"),
                UserPassWord = get("UserPassWord"),
            };
        }

        public string UriString { get; set; }
        public string ActiveDirectoryResource { get; set; }
        public String ActiveDirectoryTenant { get; set; }
        public String ActiveDirectoryClientAppId { get; set; }

        public String ActiveDirectoryClientAppSecret { get; set; }

        public String UserName { get; set; }

        public String UserPassWord { get; set; }
    }
}
