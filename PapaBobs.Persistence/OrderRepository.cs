using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// also known as: PapaBobs.Data (Data Access Layer) or PapaBobs.DAL

// We will add references to the other layers in this project so that we can use their functionality
// and this will refer to the other layers in the solution, which are: PapaBobs.DTO and
namespace PapaBobs.Persistence
{
    public class OrderRepository
    {
        public static void CreateOrder(DTO.Order order) {

            // test data 
            
            order.Size = DTO.Enums.SizeType.Large;
            order.Crust = DTO.Enums.CrustType.Thick;
            order.Pepperoni = true;
            order.Name = "John Doe";
            order.Address = "123 Main St";
            order.ZipCode = "12345";
            order.PhoneNumber = "555-1234";
            order.PaymentType = DTO.Enums.PaymentType.CreditCard;
            order.TotalCost = 16.50m;
            

            var db = new Persistence.PapaBobsDbEntities();
            var newOrder = new Persistence.Order
            {
                OrderId      = Guid.NewGuid(),
                Size         = order.Size,
                Crust        = order.Crust,
                Sausage      = order.Sausage,
                Pepperoni    = order.Pepperoni,
                Onions       = order.Onions,
                GreenPeppers = order.GreenPeppers,
                PaymentType  = order.PaymentType,
                TotalCost    = order.TotalCost,
                Name         = order.Name,
                Address      = order.Address,
                Zip          = order.ZipCode,
                Phone        = order.PhoneNumber,
                Completed    = order.IsCompleted
            };

            db.Orders.Add(newOrder);
            db.SaveChanges();
        }
    }
}
