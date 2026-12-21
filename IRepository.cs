using System;
using System.Collections.Generic;
using System.Text;


namespace C__Advanced_Session01
{
    public interface IRepository<T>
    {
        void Add(T item);
        T Get(int id);
        List<T> GetAll();
    }

    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }

   
    public class ProductRepository : IRepository<Product>
    {
        private List<Product> _products = new List<Product>();

        public void Add(Product item) => _products.Add(item);
        public Product Get(int id) => _products.Find(p => p.Id == id);
        public List<Product> GetAll() => _products;
    }
}