using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace overloading_constructor
{

    class student
    {
        int sid;
        string sname;

     public student( )
        {
            sid = 25;
            sname = "james";
        }
     public student(int sid, string sname)
        {
           this.sid = sid;
           this. sname = sname;

        }
    public void displaystudentdetails()
        {
            Console.WriteLine("student id is" + sid);
            Console.WriteLine("student name is" + sname);
        
        
        }

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            student obj = new student();
            obj.displaystudentdetails();
        }
    }
}
