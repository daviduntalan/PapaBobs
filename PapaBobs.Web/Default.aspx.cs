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
                OrderId = Guid.NewGuid(),
                Size = (DTO.Enums.SizeType)Convert.ToInt32(pizzaSizeDropDownList.SelectedValue),
                Crust = (DTO.Enums.CrustType)Convert.ToInt32(pizzaCrustDropDownList.SelectedValue),
                Sausage = sausageCheckBox.Checked,
                Pepperoni = pepperoniCheckBox.Checked,
                Onions = onionsCheckBox.Checked,
                GreenPeppers = greenPeppersCheckBox.Checked,
                Name = nameTextBox.Text,
                Address = addressTextBox.Text,
                ZipCode = zipCodeTextBox.Text,
                PhoneNumber = phoneNumberTextBox.Text,
                PaymentType = (DTO.Enums.PaymentType)Convert.ToInt32(
                    creditCardRadioButton.Checked
                    ? 0
                    : 1)
            };

            Domain.OrderManager.CreateOrder(orderDTO);
        }
    }
}