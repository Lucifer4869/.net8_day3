using Microsoft.AspNetCore.Mvc;
using StoreAPI.Models;

namespace StoreAPI.Controller
{
    [ApiController]
[Route("api/[controller]")]
public class ProductController : ControllerBase
{
    private readonly Data.ApplicationDbContext _context;

    public ProductController(Data.ApplicationDbContext context)
    {
        _context = context;
    }
    //ทดสอบการเชื่อมต่อฐานข้อมูล
    //get api/product/testconnectdb
    [HttpGet("testconnectdb")]
    
    public void TestConnectDb()
        {
            if(_context.Database.CanConnect())
            {
            Response.WriteAsync("connect database successfully");
            }
            else
            {
            Response.WriteAsync("cannot connect to database");
            }
        }

    [HttpGet]
    public ActionResult<product> GetProducts()
    {
        //เขียนแบบมีเงือนไข
        //var products = _context.products.Where(p => p.unit_price > 45000).ToList();
        
        var products = _context.products
        .Join(
            _context.categories,
            p => p.category_id,
            c => c.category_id,
            (p, c) => new 
            {
                p.product_id,
                p.product_name,
                p.unit_price,
                p.unit_in_stock,   
                c.category_name
            }
        ).ToList();
        return Ok(products);
    
    }
    
    [HttpGet("{id}")]
    public ActionResult<product> GetProduct(int id)
    {
        var product = _context.products.FirstOrDefault(p => p.product_id == id);
        if (product == null)
        {
            return NotFound();
        }

        return Ok(product);
    }
  
   [HttpPost]
    public ActionResult<product> CreateProduct(product product)
    {
         _context.products.Add(product);
         _context.SaveChanges();
    
         return Ok(product);
    }
  
   [HttpPut("{id}")]
    public ActionResult<product> UpdateProduct(int id, product updatedProduct)
    {
        var product = _context.products.FirstOrDefault(p => p.product_id == id);
        if (product == null)
        {
            return NotFound();
        }

        product.product_name = updatedProduct.product_name;
        product.unit_price = updatedProduct.unit_price;
        product.unit_in_stock = updatedProduct.unit_in_stock;
        product.category_id = updatedProduct.category_id;

        _context.SaveChanges();

        return Ok(product);
    }

    [HttpDelete("{id}")]    
    public ActionResult DeleteProduct(int id)
    {
        var product = _context.products.FirstOrDefault(p => p.product_id == id);
        if (product == null)
        {
            return NotFound();
        }

        _context.products.Remove(product);
        _context.SaveChanges();

        return NoContent();
    }
  }

}
