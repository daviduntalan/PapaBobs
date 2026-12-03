using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using PapaBobs.DTO;

// also known as: PapaBobs.Data (Data Access Layer) or PapaBobs.DAL

// We will add references to the other layers in this project so that we can use their functionality
// and this will refer to the other layers in the solution, which are: PapaBobs.DTO and
namespace PapaBobs.Persistence
{
    public class OrderRepository
    {
        public static void CreateOrder(OrderDTO orderDTO) {

            // test data 

            /* orderDTO.Size = DTO.Enums.SizeType.Large;
            orderDTO.Crust = DTO.Enums.CrustType.Thick;
            orderDTO.Pepperoni = true;
            orderDTO.Name = "John Doe";
            orderDTO.Address = "123 Main St";
            orderDTO.ZipCode = "12345";
            orderDTO.PhoneNumber = "555-1234";
            orderDTO.PaymentType = DTO.Enums.PaymentType.CreditCard;
            orderDTO.TotalCost = 16.50m; */


            var db = new Persistence.PapaBobsDbEntities();
            Order order = convertToEntity(orderDTO);
            db.Orders.Add(order);
            db.SaveChanges();
        }

        private static Order convertToEntity(OrderDTO orderDTO) {
            
            return new Persistence.Order {
                OrderId = orderDTO.OrderId,
                Size = orderDTO.Size,
                Crust = orderDTO.Crust,
                Sausage = orderDTO.Sausage,
                Pepperoni = orderDTO.Pepperoni,
                Onions = orderDTO.Onions,
                GreenPeppers = orderDTO.GreenPeppers,
                PaymentType = orderDTO.PaymentType,
                TotalCost = orderDTO.TotalCost,
                Name = orderDTO.Name,
                Address = orderDTO.Address,
                Zip = orderDTO.ZipCode,
                Phone = orderDTO.PhoneNumber,
                Completed = orderDTO.IsCompleted
            };
        }
    }
}
