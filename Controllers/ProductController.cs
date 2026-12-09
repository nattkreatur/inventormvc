using System;
using Microsoft.AspNetCore.Mvc;

namespace mvc.Controllers;

public class ProductController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
