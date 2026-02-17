namespace session_4
{
    public class Program
    {
        static void Main(string[] args)
        { 
            
        
            #region object
            //int x;


            //object o = 10;//value type

            //object o1 = "string";//referece type

            //object o2 ='c';


            //Point3D p1 = new Point3D();

            //p1.X = 10;
            //p1.Y = 20;
            //p1.z = 30;
            //Point2D p2 = new Point3D();
            ////Point3D p3 = new Point2D();
            //int a=5, b=6;

            //string sum;
            //sum = a + b;



            //object s = 2;
            //CLR
            //int sum1;
            //sum1 = 1 + 2 + s;

            //Console.WriteLine(sum);
            //Console.WriteLine(sum1);
            //sumint(a, b);

            //float c = 5.5f, d = 6.5f;
            //sumint(c, d);

            //char e = 'a', f = 'b';
            //sumint(e, f);


            //Boxing and unboxing





            //object has 3 functions 

            //ToString
            //Equals
            //GetHashCode

            //Point2D point4 = new Point2D();
            //point4.X = 10;
            //point4.Y = 5;
            //point4.v = 14;

            //Point2D point5 = new Point2D();
            //point5.X = 10;
            //point5.Y = 5;
            //point5.v = 14;

            //Console.WriteLine(point4.GetHashCode());
            //Console.WriteLine(point5.GetHashCode());

            //point4 = point5;

            //int c=point4.X = 20;
            //int c2=point5.X;


            //Console.WriteLine(c);
            //Console.WriteLine(c2)

            
            //Console.WriteLine(point4.GetHashCode());
            //Console.WriteLine(point5.GetHashCode());
            // int k = 10;
            // int j = 10;
            // Console.WriteLine( j.Equals(k));

            //string f= k.ToString();
            // Console.WriteLine(k);
            // Console.WriteLine(k.ToString());
            // Console.WriteLine("//////////");
            // Console.WriteLine(p1);
            // Console.WriteLine(p1.ToString()); 
            #endregion



            //Fun d = new Fun();
            //d.x = 10;

            //Console.WriteLine(PrintHello());

            ////sum(x,y);
            //Console.WriteLine(sum(x,y));

            //swap(ref a,ref b);
            //Console.WriteLine(a);//5
            //Console.WriteLine(b);//6
            //SumSub(a, b, out int sum, out int sub);
            //Console.WriteLine(sum);
            //Console.WriteLine(sub);
            //Console.WriteLine(SumSub(a, b, out  sum, out  sub));

            #region Params
            //int[] number = { 1, 1,1,1,1,1 };
            ////List<int> n = new List<int>();
            //int result = Sum(1,1);
            //Console.WriteLine(result);

            //string.Format("the sum of {0} and {1} is {2}", 1, 1, result,6,5,5,6,8,9,"f") ;

            #endregion
            //Employee e = new Employee();
            int  x ;
            Person person = new Person();
            Convert.ToInt16("10");
            bool f = int.TryParse(Console.ReadLine(), out  x);

            Console.WriteLine(f);
            Console.WriteLine(x);



        }
        public static int Sum(int x, int y)
        {
            return x + y;
        }
        public static float Sum(float x, float y)
        {
            return x + y;
        }
        #region params
        public static int Sum(int x, int y, params int[] arr)
        {
            int sum = x + y;
            foreach (var item in arr)
                sum += item;


            return sum;

        }
        #endregion

        public static int SumSub(int x, int y, out int sum, out int sub)
        {
            sum = x + y;
            sub = x - y;
            return 0;
        }


        //public static int[] SumSub(int x,int y)
        //{
        //}

        #region Function
        #region pass by value
        //public static void swap(int x, int y)
        //{
        //    int temp = x;
        //    x = y;
        //    y = temp;
        //} 
        #endregion
        public static void swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;
        }
        //AccessModifier ReturnType FunctionName([parameters]){

        //
        //body
        //}
        public static int PrintHello()
        {
            return 5;
        }

        public static int sum(int x, int y)
        {
            return x + y;

        }


        #endregion
        //Generics


        
        #region Object
        public static void sumint(object x, object y)
        {


            Console.WriteLine(x);
            Console.WriteLine(y);

        }

        //public static double sumdouble(double x, double y)
        //{
        //    return x + y;

        //}
        //public static float sumdouble(float x, float y)
        //{
        //    return x + y;

        //}

        class Point2D
        {
            public int X { get; set; }
            public int Y { get; set; }
            public int v { get; set; }

            public override string ToString()
            {
                return $"x= {X} ,y ={Y}";
            }
            //public override bool Equals(object? obj)
            //{
            //    if (obj is Point2D p)
            //    {
            //        return X == p.X && Y == p.Y;
            //    }
            //    return false;
            //}



        }

        class Point3D : Point2D
        {

            public int z { get; set; }
        }

        #endregion
     }
}
