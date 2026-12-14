using System;
using System.Collections.Generic;
using System.Text;

namespace Test2_24015243.Attendance
{
    public class InternalAttendance : iAttendance
    {
        public string attendance = "In - Class";
        public string getAttendance() {

            return attendance;
        }
    }
}
