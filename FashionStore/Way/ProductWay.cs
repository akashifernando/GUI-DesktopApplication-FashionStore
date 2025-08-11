using FashionStore.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FashionStore.Way
{
    public class ProductWay
    {
         
        ProductDbContext _dbContext = new ProductDbContext();

        public bool Add(Product product)
        {
            _dbContext.Products.Add(product);
            return _dbContext.SaveChanges() > 0;
        }

        public List<Product> GetAll()
        {
            return _dbContext.Products.ToList();
        }

        public bool Update(Product product)
        {
            var data = _dbContext.Products.FirstOrDefault(c => c.ProductID == product.ProductID);
            if (data == null)
            {
                return false;
            }
            data.ProductID = product.ProductID;
            data.ProductName = product.ProductName;
            data.Category = product.Category;
            data.Price = product.Price;
            data.StockLevel = product.StockLevel;
            return _dbContext.SaveChanges() > 0;
        }

        public bool Delete(int productID)
        {
            var product = _dbContext.Products.FirstOrDefault(s => s.ProductID == productID);
            if (product == null)
            {
                return false;
            }
            _dbContext.Products.Remove(product);
            return _dbContext.SaveChanges() > 0;
        }
    }
}
