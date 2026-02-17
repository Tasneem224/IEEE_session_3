using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace session_4
{

    public class Person
    {


        #region attributes
        public int name;
        public int age;
        public int PN;
        public int ID;
        #endregion

       public Person(  )
        {
            Console.WriteLine("C1");
        }
       public Person(int x)
        {
            Console.WriteLine("C2");
        }
       public Person(int x,int y)
        {
            Console.WriteLine("Cy");
        }



        #region method
        public void Print()
        {

        } 
        #endregion


    }
    public class  Employee: Person
    {
        
    }


}
