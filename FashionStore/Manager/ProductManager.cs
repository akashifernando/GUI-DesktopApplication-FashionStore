using FashionStore.Models;
using FashionStore.Way;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FashionStore.Manager
{
    public class ProductManager
    {
        ProductWay _productWay = new ProductWay();

        public bool Add(Product product)
        {
            return _productWay.Add(product);
        }

        public List<Product> GetAll()
        {
            return _productWay.GetAll();
        }
        public bool Update(Product product)
        {
            return _productWay.Update(product);
        }
        //public bool Update(Product product)
        //{
        //    return _productWay.Update(product);
        //}

        public bool Delete(int productID)
        {
            return _productWay.Delete(productID);
        }
    }
}
