using System;
using System.Security.Cryptography.X509Certificates;

namespace mvc.Models;

public class MockProductRepository : IProductRepository
{
    //Räknar ihop webbshoppens totala antal artiklar
    public int totaltItems => AllProducts.Count();


    //Måste ha metoderna jag har skapat i mitt interface
    public IEnumerable<Product> AllProducts =>
    new List<Product>
    {
        new Product { 
            ProductId=1, 
            Name="Trätomte", 
            Description="En handsnidad tomte i trä.",
            Price=299},
        
        new Product { 
            ProductId=2, 
            Name="Skohorn", 
            Description="Skohorn i gjutjärn.",
            Price=399},
        
        new Product { 
            ProductId=3, 
            Name="Dryckeskylare", 
            Description="Eldriven dryckeskylare. En platta med kylelement och stickkontakt.",
            Price=1399},
    };

    //Tar emot en int för att plocka ut en specifik produkt baserat på dess Produkt-ID.
    public Product? GetProductById(int productId) => AllProducts.FirstOrDefault(p => p.ProductId == productId);



}
