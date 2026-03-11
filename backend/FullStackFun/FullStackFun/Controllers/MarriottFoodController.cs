using FullStackFun.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FullStackFun.Controllers;

[Route("api/[controller]")]
[ApiController]
public class MarriottFoodController
{
    private FoodDbContext _context;
    
    public MarriottFoodController(FoodDbContext context) {
        _context = context;
    }
    
    [HttpGet(Name = "GetMarriottFood")]
    public IEnumerable<MarriottFood> Get()
    {
        var foodList = _context.Food.ToList();
        
        return foodList;
    }
}