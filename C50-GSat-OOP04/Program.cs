using System.Diagnostics.Contracts;

namespace C50_GSat_OOP04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region P01 Q1
            //   Q1 Abstraction
            //a)  What is Abstraction in Object - Oriented Programming?
            // Abstraction is an OOP concept that hides implementation details and shows only the essential features of an object.
            //b)  Why is abstraction considered one of the four pillars of OOP ?
            // Because it reduces complexity, hides unnecessary details, and makes code easier to maintain and extend.
            #endregion

            #region P01 Q2
            //  Q2 Abstract Classes vs. Interfaces
            //a)  What is the difference between an Abstract Class and an Interface?
            // -An Abstract Class can contain fields, constructors, implemented methods, and abstract methods.
            // - An Interface defines a contract that classes must implement.
            //b)  When would you choose an Interface instead of an Abstract Class?
            // When different classes need to share the same behavior contract but do not necessarily share the same parent class.
            //c)  Can a class inherit from multiple abstract classes? Can it implement multiple interfaces?
            //- A class can inherit from only one class, including an abstract class.
           // -A class can implement multiple interfaces.
            #endregion
        }
    }
}
