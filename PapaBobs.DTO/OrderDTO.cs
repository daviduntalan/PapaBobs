using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// also known as: PapaBobs.DTO (Data Transfer Object Layer)

// We will add references to the other layers in this project so that we can use their functionality
// and this will refer to the other layers in the solution, which are: PapaBobs.DTO and 
namespace PapaBobs.DTO
{
    public class OrderDTO
    {
        public Guid                 OrderId         { get; set; }
        public Enums.SizeType       Size            { get; set; }
        public Enums.CrustType      Crust           { get; set; }
        public bool                 Sausage         { get; set; }
        public bool                 Pepperoni       { get; set; }
        public bool                 Onions          { get; set; }
        public bool                 GreenPeppers    { get; set; }
        public decimal              TotalCost       { get; set; }
        public string               Name            { get; set; }
        public string               Address         { get; set; }
        public string               ZipCode         { get; set; }
        public string               PhoneNumber     { get; set; }
        public bool                 IsCompleted     { get; set; }
        public Enums.PaymentType    PaymentType     { get; set; }
    }
}
