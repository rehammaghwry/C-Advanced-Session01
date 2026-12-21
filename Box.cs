using System;
using System.Collections.Generic;
using System.Text;

namespace C__Advanced_Session01
{
    public class Box<T> where T : struct
    {
        public T Value { get; set; }

        public Box(T value)
        {
            Value = value;
        }
    }
}