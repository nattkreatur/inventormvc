using System;

namespace mvc.Models;

public class Product
{
    public int ProductId {get; set;}
    public string Name {get; set;} = string.Empty; //Sträng får vara tom men inte null
    public string Description {get; set;} = string.Empty;
    public int Price {get; set;}
    
}
