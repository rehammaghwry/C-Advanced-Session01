using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Factory<T> where T : new()
    {
        public T Create()
        {
            return new T();
        }
    }

    class Productt
    {
        public int Id { get; set; }
        public Productt()
        {
            Id = 0;
        }
    }
}
