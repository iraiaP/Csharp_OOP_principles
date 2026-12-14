using System;
using System.Collections.Generic;
using System.Text;

namespace Test2_24015243.Attendance
{
    public class onlineAttendance : iAttendance
    {
        public string attendance = "Online";
        public string getAttendance()
        {

            return attendance;
        }
    }
}
