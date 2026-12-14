using System;
using System.Collections.Generic;
using System.Text;
using Test2_24015243.Attendance;
using Test2_24015243.Labs;

namespace Test2_24015243
{
    public  class Student
    {
        public iAttendance _attendance;
        public iLabType _lab; 
        public string  Name { get; set; }
        public string  Id { get; set; }
        public StudentType Type { get; set; }

        public Student (string nam, string id, StudentType typ)
        {
            Name = nam;
            Id = id;
            Type = typ;

            if (typ == StudentType.Internal)
            {
                _attendance = new InternalAttendance();
                _lab = new InClassLab();
            }else {
                _attendance = new onlineAttendance();
                _lab = new distanceLab();
            }
        }

    }
}