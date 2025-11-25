using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4_Sorting_Data_In_DataView
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DataTable dT = new DataTable();

            dT.Columns.Add("ID", typeof(int));
            dT.Columns.Add("Name", typeof(string));
            dT.Columns.Add("Country", typeof(string));
            dT.Columns.Add("Salary", typeof(Double));
            dT.Columns.Add("Date", typeof(DateTime));

            dT.Rows.Add(1, "Mohamed Abu-Hadhoud", "Jordon", 5000, DateTime.Now);
            dT.Rows.Add(2, "Ahmed Samman", "Egypt", 525.5, DateTime.Now);
            dT.Rows.Add(3, "Fadi Ali", "USA", 730.5, DateTime.Now);
            dT.Rows.Add(4, "Gehad Farok", "London", 800, DateTime.Now);
            dT.Rows.Add(5, "Kamel Tamer", "Oman", 7000, DateTime.Now);

            DataView dV = dT.DefaultView;

            Console.WriteLine("DataView created from DataTable:");

            for (int i = 0; i < dV.Count; i++)
            {
                Console.WriteLine("{0}, {1}, {2}, {3}",
                    dV[i]["ID"], dV[i]["Name"], dV[i]["Country"], dV[i]["Salary"]);

                //OR
                //Console.WriteLine("{0}, {1}, {2}, {3}", dV[i][0], dV[i][1], dV[i][2], dV[i][3]);
            }


            //Sort the DataView by Name in Ascending order
            Console.WriteLine("\n\nDataView sorted by Name in Ascending order:");

            dV.Sort = "Name ASC";

            for (int i = 0; i < dV.Count; i++)
            {
                Console.WriteLine("{0}, {1}, {2}, {3}",
                    dV[i]["ID"], dV[i]["Name"], dV[i]["Country"], dV[i]["Salary"]);
                //OR
                //Console.WriteLine("{0}, {1}, {2}, {3}", dV[i][0], dV[i][1], dV[i][2], dV[i][3]);
            }
        }
    }
}
