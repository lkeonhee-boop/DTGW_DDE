using NETS.SSO.Client;
using NETS.SSO.Client.AuthCheck;
using NETS.SSO.Client.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace NGI.Web.Models
{
	public class LogonViewModel
	{
		public string UserIdTagName { get; private set; }
		public string PwdTagName { get; private set; }
		public string CredTypeTagName { get; private set; }
		public string ReturnUrlTagName { get; private set; }
		public string SiteTagName { get; private set; }

		public string KeyIdTagName { get; private set; }

		public string CodeTagName { get; private set; }

		public string SiteDNS { get; set; }

		public string ReturnUrl { get; set; }

		public string LogonUrl { get; set; }

		public LogonViewModel(SSOProvider provider)
		{
			UserIdTagName = provider.GetParamName(ParamInfo.USER_ID);
			PwdTagName = provider.GetParamName(ParamInfo.USER_PW);
			CredTypeTagName = provider.GetParamName(ParamInfo.CRED_TYPE);
			ReturnUrlTagName = provider.GetParamName(ParamInfo.RETURN_URL);
			SiteTagName = provider.GetParamName(ParamInfo.SITE_ID);
			KeyIdTagName = provider.GetParamName(ParamInfo.KEY_ID);
			CodeTagName = provider.GetParamName(ParamInfo.CODE);
		}

		public void SetPostInfo(AuthCheck auth, SSOProvider provider)
		{
			// SSO 인증 완료 후에, 사용자가 이동할 URL 정보를 설정한다.
			ReturnUrl = auth.CurrentRequest[ReturnUrlTagName];

			SSOSite ssoSite = auth.CurrentSSOSite;

			if (string.IsNullOrEmpty(ReturnUrl))
			{
				// 리턴 URL이 전달되지 않았다면, 이 웹 응용 프로그램에 설정되어 있는 기본 리턴 URL을 사용한다.
				ReturnUrl = ssoSite.GetDefaultReturnUrl(auth.CurrentRequestBase);
				if (string.IsNullOrEmpty(ReturnUrl))
				{
					// TODO SSO 인증 정책에도 되돌아 갈 기본 리턴 URL이 등록되어 있지 않다면, 여기 적절한 ReturnUrl 값을 초기화 해야 한다.

				}
			}

			SiteDNS = auth.CurrentRequest[SiteTagName];
			if (string.IsNullOrEmpty(SiteDNS))
			{
				// SSO 인증 서버에서 웹 응용 프로그램 ID를 제공하지 않은 경우에, 이 웹 응용 프로그램 ID를 사용한다.
				SiteDNS = ssoSite.SiteDNS;
			}

			LogonUrl = auth.CurrentSSOSite.GetLogonUrl(auth.CurrentRequestBase);
		}
	}
}