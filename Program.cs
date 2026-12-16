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
        static T FindMax<T>(T[] items) where T : IComparable<T>
        {
            T max = items[0];
            for(int i = 0; i < items.Length; i++)
            {
                if (items[i].CompareTo(max)> 0)
                {
                    max = items[i];
                }

            }
            return max;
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

            #region Question 5
            // 5.Write a generic method FindMax<T> that finds maximum value
            int[] arr = { 1, 9, 120 };
            Console.WriteLine($"The Maximum of The array is {FindMax<int>(arr)}");
            #endregion

            #region Question 6
            // 6.What is a generic interface? Write IRepository<T>.
            //Is an interface that uses a type parameter to work with different data types.
            #endregion

            #region Question 7
            // 7.What is the 'struct' constraint? Write an example
            //It's means that T must be a value type
            Shop<int> shop = new Shop<int>();
            shop.Value = 10;
            #endregion

            #region Question 8
            // 8.What is the 'class' constraint? Write an example.
            //It's means that T must be a reference type
            Store<string> store = new Store<string>();
            store.Name = "Mohamed";
            #endregion

            #region Question 9
            // 9.What is the 'new()' constraint? Write an example.
            //It's means that T must have constructor
            Factory<Product> factory = new Factory<Product>();
            factory.Create();
            #endregion

            #region Question 10
            // 10.What is the interface constraint? Write an example.
            //It's means that T must implement a specific interface.
            #endregion

            #region Question 11
            // 11.What is the base class constraint? Write an example.
            Animal animal = new Animal();
            AnimalShelter<Animal> shelter = new AnimalShelter<Animal>();
            shelter.Show(animal);
            #endregion

            #region Question 12
            // 12.How do you apply multiple constraints? Write an example.
            Cat cat = new Cat();
            Repository<Cat> repository = new Repository<Cat>();
            repository.Create();

            #endregion

            #region Question 13
            // 13.What does the 'default' keyword do in generics?
            //It returns the default value of a type
            #endregion

            #region Question 14
            // 14. Write a SafeList<T> that returns default when the index is invalid.
            SafeList<int> list = new SafeList<int>(4);
            list.Add(5);
            list.Get(10);
            #endregion

            #region Question 15
            // 15.What is covariance? Explain the 'out' keyword.
            IAnimal<Cat> cat01 = new CatShelter();
            IAnimal<Animal> animal01 = cat01;
            #endregion

            #region Question 16
            // 16.What is contravariance? Explain the 'in' keyword.
            IConsumer<Animal> animalConsumer = new AnimalConsumer();
            IConsumer<Cat> catConsumer = animalConsumer;
            #endregion

            #region Question 17
            // 17.What is the difference between covariance and contravariance?
            // Convariance : use out kayword , works with return types
            //contravariance : use in kayword , works with input parameter
            #endregion

            #region Question 18
            // 18.How do static members work in generic types?
            Counter<int> c1 = new Counter<int>();
            Counter<int> c2 = new Counter<int>();
            Counter<string> c3 = new Counter<string>();

            Console.WriteLine(Counter<int>.Count);    
            Console.WriteLine(Counter<string>.Count);
            #endregion

            #region Question 19
            // 19.How can you inherit from a generic class?
            IntBox box = new IntBox();
            box.Value = 50;
            Console.WriteLine(box.Value);
            #endregion

            #region Question 20
            // 20.Create a generic Cache<TKey, TValue> with Add, Get, Remove, Contains, and expiration support.
            Cache<int, string> cache = new Cache<int, string>(10, 10);
            cache.Add(10, "Mohamed");
            cache.Add(9, "Ali");
            Console.WriteLine(cache.Contains(9));
            cache.Remove(9);
            Console.WriteLine(cache.Contains(9));


            #endregion


        }
    }

}