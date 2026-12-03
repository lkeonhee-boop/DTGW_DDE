using NETS.SSO.Client;
using NETS.SSO.Client.AuthCheck;
using NETS.SSO.Client.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Web;

namespace NGI.Mobile.Models
{
    public class HomeIndexViewModel
    {
		public string ErrorCode { get; set; }

		public string ErrorMessage { get; set; }

		public string LogoffUrl { get; set; }

		public string UserID { get; set; }

		public string UserAttribute { get; set; }

		public void SetSSOFaillData(AuthCheck auth)
		{
			ErrorCode = auth.ErrorCode.ToString();

			if (auth.ErrorCode == (int)AgentExceptionCode.SessionDuplicationCheckedLastPriority)
			{
				// SSO 인증 오류가 중복 로그인 위반이다. 중보 로그인 위반 관련 오류 메시지를 구성한다.
				ErrorMessage = $"중복 로그인 위반 오류. 후입자 IP : {auth.DuplicationIP}, 후입자 로그인 시간 : {auth.DuplicationTime}";
			}
			else if (auth.ErrorCode == (int)AgentExceptionCode.NoExistUserIDSessionValue)
			{
				ErrorMessage = "The authentication session does not exist.";        // 인증 세션이 존재하지 않습니다.
			}
			else if (auth.ErrorCode == (int)AgentExceptionCode.TokenIdleTimeout)
			{
				ErrorMessage = "The authentication idle time has been exceeded.";   // 인증 유휴 시간을 초과하였습니다.
			}
			else if (auth.ErrorCode == (int)AgentExceptionCode.TokenExpired)
			{
				ErrorMessage = "The authentication period has expired.";   // 인증 기한이 만료되었습니다.
			}

		}

		public void SetSSOSuccessData(AuthCheck auth)
		{
			// 인증된 사용자 ID를 추출한다.
			UserID = auth.UserID;
			ErrorCode = auth.ErrorCode.ToString();

			// 인증된 사용자를 위해서 제공된 사용자 속성 정보를 추출해서 화면에 뿌릴 
			// 정보를 구성한다.
			foreach (string key in auth.UserInfoCollection.Keys)
			{
				UserAttribute += key + "=" + auth.UserInfoCollection[key] + "; ";
			}

			// 로그오프 기능을 위해서 로그오프 URL을 구성한다.
			LogoffUrl = auth.CurrentSSOSite.GetLogoffUrl(auth.CurrentRequest) + "?" +
					auth.CurrentSSOProvider.RequestSSOSiteParam + "=" +
					auth.CurrentSSOSite.SiteDNS + "&" +
					auth.CurrentSSOProvider.GetParamName(ParamInfo.RETURN_URL) + "=" +
					HttpUtility.UrlEncode(auth.ThisURL, Encoding.UTF8);
		}
	}
}