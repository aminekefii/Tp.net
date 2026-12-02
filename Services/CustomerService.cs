using Microsoft.EntityFrameworkCore;
using MovieApplication.Data;
using MovieApplication.Models;

namespace MovieApplication.Services
{
    public class CustomerService
    {
        private readonly ApplicationDbContext _context;

        public CustomerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public List<Customer> GetSubscribedCustomersWithDiscount()
        {
            return _context.Customers
                .Include(c => c.Membershiptype)
                .Where(c => c.IsSubscribed == true
                && c.Membershiptype != null
                && c.Membershiptype.DiscountRate > 10)
                .ToList();
        }
    }
}
