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
            
            DTO.Enums.SizeType pizzaSize;
            DTO.Enums.CrustType pizzaCrust;
            DTO.Enums.PaymentType paymentType;

            // guard clauses to ensure that the user has selected valid options for pizza size, crust, and payment type.
            // If any of these checks fail, the method will return early and not proceed with creating the order.
            if (!determinePizzaSize(out pizzaSize)) return;
            if (!determinePizzaCrust(out pizzaCrust)) return;
            if (!determinePaymentType(out paymentType)) return;

            // Create a new order object and populate it with the values from the form
            DTO.OrderDTO orderDTO = new DTO.OrderDTO()
            {                
                Size = pizzaSize,
                Crust = pizzaCrust,
                Sausage = sausageCheckBox.Checked,
                Pepperoni = pepperoniCheckBox.Checked,
                Onions = onionsCheckBox.Checked,
                GreenPeppers = greenPeppersCheckBox.Checked,
                Name = nameTextBox.Text,
                Address = addressTextBox.Text,
                ZipCode = zipCodeTextBox.Text,
                PhoneNumber = phoneNumberTextBox.Text,
                PaymentType = paymentType
            };

            // Call the CreateOrder method from the Domain layer to process the order
            Domain.OrderManager.CreateOrder(orderDTO);
        }

        private bool determinePaymentType(out DTO.Enums.PaymentType paymentType) {
            // Valid payment type selected.
            errorPaymentTypeLabel.Text = "";
            if (cashRadioButton.Checked) { paymentType = DTO.Enums.PaymentType.Cash; return true; }
            if (creditCardRadioButton.Checked) { paymentType = DTO.Enums.PaymentType.CreditCard; return true; }
            if (debitCardRadioButton.Checked) { paymentType = DTO.Enums.PaymentType.DebitCard; return true; }
            // No payment type selected. Kapag naka rating dito, ibig sabihin walang napili na payment type.
            // Kaya mag throw tayo ng exception at mag set ng error message sa errorPaymentTypeLabel.
            throw new Exception(errorPaymentTypeLabel.Text = "No payment type is selected.");
        }

        private bool determinePizzaCrust(out DTO.Enums.CrustType pizzaCrust) {
            if (!Enum.TryParse(pizzaCrustDropDownList.SelectedValue, out pizzaCrust) ||
                !Enum.IsDefined(typeof(DTO.Enums.CrustType), pizzaCrust)) {
                errorCrustLabel.Text = "Please select a valid crust type.";
                return false;
            }
            // Valid crust type selected.
            errorCrustLabel.Text = "";
            return true;
        }

        private bool determinePizzaSize(out DTO.Enums.SizeType pizzaSize) {
            if (!Enum.TryParse(pizzaSizeDropDownList.SelectedValue, out pizzaSize) ||
                !Enum.IsDefined(typeof(DTO.Enums.SizeType), pizzaSize)) {
                errorPizzaSizeLabel.Text = "Please select a valid pizza size.";
                return false;
            }
            // Valid pizza size selected.
            errorPizzaSizeLabel.Text = "";
            return true;
        }
    }
}