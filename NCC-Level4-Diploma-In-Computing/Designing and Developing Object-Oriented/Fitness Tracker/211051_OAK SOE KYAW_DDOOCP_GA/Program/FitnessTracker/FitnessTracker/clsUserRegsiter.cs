using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    class clsUserRegsiter
    {
        String UserID, UserName, UserPassword, UserPhone, UserEmail;

        public String UID
        {
            get { return UserID; }
            set { UserID = value; }
        }
        public String UName
        {
            get { return UserName; }
            set { UserName = value; }
        }
        public String UPassword
        {
            get { return UserPassword; }
            set { UserPassword = value; }
        }
        public String UPhone
        {
            get { return UserPhone; }
            set { UserPhone = value; }
        }
        public String UEmail
        {
            get { return UserEmail; }
            set { UserEmail = value; }
        }
    }
}
