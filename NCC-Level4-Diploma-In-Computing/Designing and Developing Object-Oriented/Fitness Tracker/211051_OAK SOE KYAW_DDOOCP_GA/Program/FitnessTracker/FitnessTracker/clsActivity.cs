using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitnessTracker
{
    class clsActivity
    {
        String FitnessActivityID, FitnessActivityName, MOne, MTwo, MThree;

        public String AID
        {
            get { return FitnessActivityID; }
            set { FitnessActivityID = value; }
        }
        public String AName
        {
            get { return FitnessActivityName; }
            set { FitnessActivityName = value; }
        }
        public String M1
        {
            get { return MOne; }
            set { MOne = value; }
        }
        public String M2
        {
            get { return MTwo; }
            set { MTwo = value; }
        }
        public String M3
        {
            get { return MThree; }
            set { MThree = value; }
        }
    }
}
