using System;
using System.Security.Cryptography.X509Certificates;

namespace mvc.Models;

public class MockProductRepository : IProductRepository
{
    
    //Måste ha metoderna jag har skapat i mitt interface
    public IEnumerable<Product> AllProducts =>
    new List<Product>
    {
        new Product { 
            ProductId= ProductIdCounter(), 
            Name="Trätomte", 
            Description="En handsnidad tomte i trä.",
            Price=299},
        
        new Product { 
            ProductId=ProductIdCounter(), 
            Name="Skohorn", 
            Description="Skohorn i gjutjärn.",
            Price=399},
        
        new Product { 
            ProductId=ProductIdCounter(), 
            Name="Dryckeskylare", 
            Description="Eldriven dryckeskylare. En platta med kylelement och stickkontakt.",
            Price=1999},
    };

    public Product? GetProductById(int productId) => AllProducts.FirstOrDefault(p => p.ProductId == productId);

    private int _productCounter = 0;
    private int ProductIdCounter()
    {
        _productCounter += 1;
        return _productCounter;
    }

}
