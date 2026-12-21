using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public interface IPrintable
    {
        void Print();
    }

    public class Document : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Document printed");
        }
    }

    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Report printed");
        }
    }

    public class Printer<T> where T : IPrintable
    {
        public void PrintItem(T item)
        {
            item.Print();    
        }
    }
}