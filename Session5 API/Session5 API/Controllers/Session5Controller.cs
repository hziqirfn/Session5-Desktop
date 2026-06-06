using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Session5_API.models;

namespace Session5_API.Controllers
{
    [ApiController]
    [Route("api/")]
    public class Session5Controller : ControllerBase
    {
        BelleCroissantLyonnaisContext db = new BelleCroissantLyonnaisContext();

        //Promotions
        [HttpGet("promotions")]
        public IEnumerable<Promotion> promotions()
        {
            return db.Promotions;
        }

        [HttpPost("newPromotion")]
        public IActionResult newPromotions(Promotion addPromotion)
        {
            db.Promotions.Add(addPromotion);
            db.SaveChanges();
            return Ok(addPromotion);
        }

        [HttpPut("editPromotion")]
        public IActionResult editPromotions(Promotion editPromotion)
        {
            db.Entry(editPromotion).State = Microsoft.EntityFrameworkCore.EntityState.Modified; 
            db.SaveChanges();
            return Ok(editPromotion);
        }

        [HttpDelete("deletePromotion/{id}")]
        public IActionResult deletePromotions(int id)
        {
            var find = db.Promotions.Find(id);

            if (find == null)
            {
                return BadRequest();
            }
            db.Promotions.Remove(find);
            db.SaveChanges();
            return Ok();
        }

        //Products
        [HttpGet("products")]
        public IEnumerable<Product> products()
        {
            return db.Products;
        }

        //Customers
        [HttpGet("customers")]
        public IEnumerable<Customer> customers()
        {
            return db.Customers;
        }

        //Orders
        [HttpGet("orders")]
        public IEnumerable<Order> orders()
        {
            return db.Orders;
        }

        //Loyalty
        [HttpGet("loyalty")]
        public IEnumerable<LoyaltyProgram> loyalty()
        {
            return db.LoyaltyPrograms;
        }

        [HttpPut("editLoyal")]
        public IActionResult editLoyal(LoyaltyProgram editLoyal)
        {
            var loyal = db.LoyaltyPrograms.FirstOrDefault(x => x.CustomerId == editLoyal.CustomerId);
            var customer = db.Customers.FirstOrDefault(x => x.CustomerId == editLoyal.CustomerId);

            if (loyal == null || customer == null)
            {
                return NotFound();
            }

            loyal.Points = editLoyal.Points;
            loyal.MembershipTier = editLoyal.MembershipTier;
            customer.MembershipStatus = editLoyal.MembershipTier;
            db.SaveChanges();
            return Ok(loyal);
        }

        public class LoyaltyCustomer
        {
            public int CustomerId { get; set; }

            public string FirstName { get; set; } = null!;

            public string LastName { get; set; } = null!;

            public string? Email { get; set; }

            public string MembershipStatus { get; set; } = null!;

            public int Points { get; set; }

            public decimal TotalSpending { get; set; }
        }

        [HttpGet("loyalCustomer")]
        public IActionResult loyalCustomer()
        {
            var find = from c in db.Customers
                       join l in db.LoyaltyPrograms
                       on c.CustomerId equals l.CustomerId
                       select new LoyaltyCustomer   
                       {
                           CustomerId = c.CustomerId,
                           FirstName = c.FirstName,
                           LastName = c.LastName,
                           Email = c.Email,
                           MembershipStatus = c.MembershipStatus,
                           Points = l.Points,
                           TotalSpending = c.TotalSpending
                       };

            return Ok(find.ToList());
        }
    }
}
