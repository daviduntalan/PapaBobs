using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace PapaBobs.Web {
    public partial class Default : System.Web.UI.Page {
        protected void Page_Load(object sender, EventArgs e) {

        }

        protected void btnPlaceOrder_Click(object sender, EventArgs e) {

            // Create a new order object and populate it with the values from the form
            DTO.OrderDTO orderDTO = new DTO.OrderDTO()
            {
                OrderId      = Guid.NewGuid(),
                Size         = (DTO.Enums.SizeType)Convert.ToInt32(SizeTextBox.Text),
                Crust        = (DTO.Enums.CrustType)Convert.ToInt32(CrustTextBox.Text),
                Sausage      = SausageCheckBox.Checked,
                Pepperoni    = PepperoniCheckBox.Checked,
                Onions       = OnionsCheckBox.Checked,
                GreenPeppers = GreenPeppersCheckBox.Checked,
                Name         = NameTextBox.Text,
                Address      = AddressTextBox.Text,
                ZipCode      = ZipCodeTextBox.Text,
                PhoneNumber  = PhoneNumberTextBox.Text,
                PaymentType  = (DTO.Enums.PaymentType)Convert.ToInt32(PaymentTypeTextBox.Text)
            };

            Domain.OrderManager.CreateOrder(orderDTO);
        }
    }
}