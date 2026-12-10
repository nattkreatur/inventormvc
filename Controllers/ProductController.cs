using System;
using Microsoft.AspNetCore.Mvc;
using mvc.Models;

namespace mvc.Controllers;

public class ProductController : Controller
{
    //ge tillgång till dependency injection i program.cs
    private readonly IProductRepository _productRepository;
    public ProductController(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }


    public IActionResult Index()
    {
        //ViewBag.hej = "Hej från ProductController";
        return View(_productRepository.AllProducts);
    }

    public IActionResult Info(int id)
    {
        var product = _productRepository.GetProductById(id);
        return View(product);
    }
}
