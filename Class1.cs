using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Repository<T> where T : class
    {
        public T Item { get; set; }

        public Repository(T item)
        {
            Item = item;
        }
    }
    class person
    {
        public string Name { get; set; }

    }
}

