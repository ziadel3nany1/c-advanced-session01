namespace c_advanced_session01
{
    class Program
    {
        static void Swap<T> (ref T a , ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
        static void Main(string[] args)
        {

            #region Question 1
            // 1. What is a generic class? Why use generics?
            // It allows you to write class with type parameters, we use it because it type save, code reusability, better performance,
            // and cleaner code 
            #endregion

            #region Question 2
            // 2.Q2: Write a generic class Container<T> with Add and Get methods.
            Container<int> container = new Container<int>();
            container.Add(1);
            Console.WriteLine(container.Get());
            #endregion

            #region Question 3
            // 3.What are multiple type parameters? Write Pair<TKey, TValue>.
            // We use more than one generic type in the same class
            Pair<int, double> pair = new Pair<int, double>(0, 1.5);
            #endregion

            #region Question 4
            // 4.What is a generic method? Write Swap<T> method
            // It works with different data types using type parameter
            int a = 5;
            int b = 8;
            Swap(ref a,ref b);
            Console.WriteLine(a);
            Console.WriteLine(b);
            #endregion

        }
    }

}