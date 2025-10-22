using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    class clsAdmin
    {
        String AdministratorID, AdministratorName, AdministratorPassword, AdministratorPhone, AdministratorAddress, AdministratorEmail;

        public String AID
        {
            get { return AdministratorID; }
            set { AdministratorID = value; }
        }
        public String AName
        {
            get { return AdministratorName; }
            set { AdministratorName = value; }
        }
        public String APassword
        {
            get { return AdministratorPassword; }
            set { AdministratorPassword = value; }
        }
        public String APhone
        {
            get { return AdministratorPhone; }
            set { AdministratorPhone = value; }
        }
        public String AAddress
        {
            get { return AdministratorAddress; }
            set { AdministratorAddress = value; }
        }
        public String AEmail
        {
            get { return AdministratorEmail; }
            set { AdministratorEmail = value; }
        }
    }
}
