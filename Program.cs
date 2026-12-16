namespace c_advanced_session01
{
    class Program
    {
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
        }
    }

}