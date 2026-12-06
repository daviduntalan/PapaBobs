using PapaBobs.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// also known as: PapaBobs.Domain (Business Logic Layer) or PapaBobs.BLL

// We will add references to the other layers in this project so that we can use their functionality
// and this will refer to the other layers in the solution, which are: PapaBobs.Persistence and PapaBobs.DTO
namespace PapaBobs.Domain
{
    public class OrderManager
    {
        public static void CreateOrder(DTO.OrderDTO orderDTO) {
            orderDTO.OrderId = Guid.NewGuid();
            // call the repository to save the orderDTO to the database
            Persistence.OrderRepository.CreateOrder(orderDTO);
        }
    }
}
