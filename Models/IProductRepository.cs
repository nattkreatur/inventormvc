using System;

namespace mvc.Models;

public interface IProductRepository
{
    IEnumerable<Product> AllProducts {get;} 

    Product? GetProductById(int productId);

}
