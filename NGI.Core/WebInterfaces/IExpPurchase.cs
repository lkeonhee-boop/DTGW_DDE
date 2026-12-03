using NGI.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NGI.Core.WebInterfaces
{
    public interface IExpPurchase
    {
        List<ExpPurchaseRequestTemp> GetExpPurchaseRequestTemps(int accountID, int tempType);
        void CustomAddExpPurchaseRequestTemp(int accountID);
        void Custom3ChangeUnitAmoTemp(long eprtID,decimal unitAmo);
        void CustomDeleteExpPurchaseRequestTemp(long eprtID);
        void Custom3ChangeQuantity(long eprtID,decimal quantity);
        void Custom3ChangeUnit(long eprtID,int unitID);
        void Custom3ChangeName(long eprtID,string name);
        List<ExpComCode> GetExpUnits();
        int CheckValidationPurchaseRequest(int accountID);
        List<ExpPurchaseRequest> GetExpPurchaseRequestsByDocCode(long docID);
        ExpPurchaseRequestCondition GetExpPurchaseRequestConditionByDocCode(long docID);
        ExpComCode GetExpComCodeByCode(int comCodeID);
        ExpCurrency GetExpCurrencyByCode(int expCurrencyID);
        List<ExpComCode> GetExpComCodesByCodes(List<int> ids);

        
    }
}
