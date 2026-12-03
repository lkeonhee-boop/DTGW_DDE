using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpCard
    {
        
        IQueryable<ExpCard> GetExpCardsAll();
        int GetFirstExpCardID(string useType);
        ExpCard GetExpCardByCode(int cardID);
        IQueryable<ExpCardUser> GetExpCardUsersByCardID(int cardID);
        List<ExpCustomer> GetExpCustomersByCodes(List<string> custCodes);
        IQueryable<ExpCustomer> GetCustomerAll();
        List<ExpBankGroup> ExpBankGroupsByCodes(List<int?> bankCodes);
        void EditExpCard(ExpCard ec);
        void EditExpCardUser(ExpCardUser ecu);
        void EditExpCardCustomer(ExpCardCustomer ecc);
        bool CheckDateExpCardUser(int expCardID, DateTime startDate, DateTime endDate);
        void AddExpCardUse(ExpCardUser ecu);
        void GetDeleteExpCardUser(int cardUserID);

        //카드사용 리스트 등 관리에 필요 추가. 박상선
        List<ExpComCode> GetComCode(string comGroup);
        IQueryable<ExpCardUser> GetExpCardUsersAll();

        IQueryable<ExpCardApvList> GetExpCardApvList();
        void ExpCardApvListChangeRemark(long ecalID,string remark);
        void ExpCardApvListChangeStatus(int status, long[] ecalIDs);
    }
}
