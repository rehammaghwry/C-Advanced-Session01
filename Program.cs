using System.ComponentModel;
using System.Data.Common;
using System.Reflection.Metadata;
using System.Xml.Linq;

namespace C__Advanced_Session01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            {
                #region Q1
                //Q1: What is a generic class? Why use generics? 

                /*Generic class: a class declared with a type parameter ( class Box<T>)  the actual type is chosen when you create the object letting one class work with any type. can have more than one type parameter

                generics give compile-time type safety, remove casting and boxing/unboxing, and let you reuse one class instead of duplicating code for each type.*/
                #endregion
                #region q2

                //Q2: Write a generic class Container<T> with Add and Get methods.
                Containerr<int> i1 = new Containerr<int>();
                i1.Value = 10;

                Console.WriteLine(i1.Value);
                #endregion
                #region q3

                //Q3:What are multiple type parameters? Write Pair<TKey,TValue >.
                /*generic class can declare more than one type parameter, separated by commas ( <TKey, TValue>),
                 each part of the class can use a different type chosen by the caller.*/
                 Pair<string, int> p1 = new Pair<string, int>();
                 p1.Key = "age";
                 Console.WriteLine($"Key: {p1.Key}, Value: {p1.Value}");
                #endregion
                #region q4

                //Q4: What is a generic method? Write Swap<T> method. 
                /*method declared with its own type parameter  it works with any type. */
                int a = 10;
                            int b = 20;
                            Console.WriteLine($"before swap : a: {a}, b: {b}");
                            utility.Swap(ref a, ref b);
                            Console.WriteLine($"after swap : a: {a}, b: {b}");

                #endregion
                #region q5
                //Q5: Write a generic method FindMax<T> that finds maximum value
                int[] numbers = { 5, 12, 3, 9 };
                Console.WriteLine(utility.FindMax(numbers)); 
                #endregion
                #region q6

                //Q6: What is a generic interface? Write IRepository<T>. 
                //interface declared with a type parameter 
                //the same contract can be implemented for any type while keeping type safety.

                IRepository<Product> repo = new ProductRepository();
                 repo.Add(new Product { Id = 1, Name = "Laptop" });
                 var p = repo.Get(1);
                 Console.WriteLine(p.Name);
                #endregion
                #region q7

                //Q7: What is the 'struct' constraint? Write an example.
                //The struct constraint allows only value types (including nullable value types).
                // Reference types(class, string, array, etc.) are not allowed

                var b1 = new Box<int>(10);                // OK
                var b2 = new Box<double>(5.5);            // OK
                var b3 = new Box<DateTime>(DateTime.Now);  //ok
                // var b4 = new Box<string>("Hi");        // Error
                #endregion
                #region q8

                //Q8: What is the 'class' constraint? Write an example
                /*The class constraint allows only reference types.
                Value types(structs, enums) are not allowed.
                The type argument can also be null*/

                 var r1 = new Repository<string>("Hello"); // OK
                  var r2 = new Repository<person>(new person { Name = "Ali"}); // OK
                #endregion

                #region q9
                //Q9: What is the 'new()' constraint? Write an example
                /*The new() constraint requires that the type has a public parameterless (default) constructor.
                 It allows you to create new instances of T using new T().*/
                 var factory = new Factory<Productt>();
                 Productt p5 = factory.Create();      
                 Console.WriteLine(p5.Id);
                #endregion

                #region q10
                //Q10:  What is the interface constraint? Write an example.
                /*The interface constraint requires that the type implements the specified interface. 
                 * The type argument must implement that interface (directly or indirectly).*/

                 var p6 = new Printer<Document>();
                 p6.PrintItem(new Document());      

                 var p2 = new Printer<Report>();
                 p2.PrintItem(new Report());

                #endregion
                #region 11
                //Q11: What is the base class constraint? Write an example. 
                /*The base class constraint requires that the type argument is, or inherits from, the specified base class
                 . It lets you access the members of that base class inside the generic code*/

                 var z1 = new Zoo<Dog>();
                  z1.Feed(new Dog { Name = "Rex" });       

                  var z2 = new Zoo<Cat>();
                  z2.Feed(new Cat { Name = "Luna" });    

                  var z3 = new Zoo<Animal>();
                  z3.Feed(new Animal { Name = "Generic" }); 
                #endregion
                #region 12
                //Q12: How do you apply multiple constraints? Write an example.
                /* You can combine several constraints on the same type parameter,
                    separated by commas, to restrict the type further.The order matters:*/

                 var m = new Manager<Bird>();
                 m.CreateAndPrint();
                #endregion
                #region 13
                //Q13: What does the 'default' keyword do in generics?
                /*nside a generic class or method, you don't know what T is
                  you can't write null or 0 as its initial value. The default keyword returns the default value of type T*/


                 var numbers1 = new SafeList<int>();
                 numbers1.Add(10);
                 numbers1.Add(20);

                 Console.WriteLine(numbers1.Get(1));     
                 Console.WriteLine(numbers1.Get(5));    
                 Console.WriteLine(numbers1 .Get(-1));   
                #endregion
                #region  14
                //Q14: Write a SafeList<T> that returns default when the index is invalid.
                var names = new SafeList<string>();
                names.Add("Ahmed");

                Console.WriteLine(names.Get(0));               
                Console.WriteLine(names.Get(9) == null);
                #endregion
                #region 15
                //Q15: What is covariance? Explain the 'out' keyword.
                //it lets you use a more derived type (child) where a less derived type (parent) is expected. 
                //out keyword: used to specify that the type parameter is used only as output (return type). It is what enables covariance.


                   IProducer<Dog> dogs = new DogProducer();

                   IProducer<Animal> animals = dogs;    

                   Animal a9 = animals.Get();
                   Console.WriteLine(a9.Name);
                #endregion
                #region 16
                //Q16: What is contravariance? Explain the 'in' keyword. 
                //Contravariance: it lets you use a less derived type (parent) where a more derived type (child) is expected
                //It is the opposite of covariance.
                //in keyword: used to specify that the type parameter is used only as input (method parameter).It is what enables contravariance.
                #endregion
                #region 17
                //Q17: What is the difference between covariance and  contravariance 
                //Covariance (out): T is output only, so a more derived type can be used where a less derived one is expected.
                // Contravariance(in): T is input only, so a less derived type can be used where a more derived one is expected.
                #endregion
                #region 18
                //Q18: How do static members work in generic types? 
                //Each closed generic type (a generic type with a specific T) gets its own separate copy of the static members.
                //So Counter<int> and Counter<string> do not share static fields.'
                #endregion
                #region 19
                //Q19: How can you inherit from a generic class?
                //There are three ways:
                // 1.Close the type parameter(specify the actual type)
                //2. Keep it generic (pass the type parameter along)
                //3. Add extra type parameters:
                #endregion
                #region Q20
                //Q20: Complete Exercise - Create a generic Cache<TKey, TValue > with Add, Get, Remove, Contains, and expiration support.


                 var cache = new Cache<string, int>();

                 cache.Add("a", 100, TimeSpan.FromSeconds(2));
                 cache.Add("b", 200, TimeSpan.FromSeconds(10));

                 Console.WriteLine(cache.Contains("a"));   
                 Console.WriteLine(cache.Get("b"));       

                 System.Threading.Thread.Sleep(3000);      
                 Console.WriteLine(cache.Contains("a"));   
                 Console.WriteLine(cache.Get("a"));       
                 Console.WriteLine(cache.Get("b"));       

                 Console.WriteLine(cache.Remove("b"));     
                 Console.WriteLine(cache.Contains("b"));
                #endregion
            }
        }
    }
}
