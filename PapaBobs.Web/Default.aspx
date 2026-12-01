<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PapaBobs.Web.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Place an Order</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h1>Place an Order</h1>

            <fieldset>
                <legend>Pizza</legend>
                <p>
                    <asp:Label ID="SizeLabel" runat="server" AssociatedControlID="SizeTextBox" Text="Size" />
                    <asp:TextBox ID="SizeTextBox" runat="server" TextMode="Number" />
                </p>
                <p>
                    <asp:Label ID="CrustLabel" runat="server" AssociatedControlID="CrustTextBox" Text="Crust" />
                    <asp:TextBox ID="CrustTextBox" runat="server" TextMode="Number" />
                </p>
                <p>Toppings</p>
                <p>
                    <asp:CheckBox ID="SausageCheckBox" runat="server" Text="Sausage" />
                    <asp:CheckBox ID="PepperoniCheckBox" runat="server" Text="Pepperoni" />
                    <asp:CheckBox ID="OnionsCheckBox" runat="server" Text="Onions" />
                    <asp:CheckBox ID="GreenPeppersCheckBox" runat="server" Text="Green peppers" />
                </p>
            </fieldset>

            <fieldset>
                <legend>Contact and Payment</legend>
                <p>
                    <asp:Label ID="NameLabel" runat="server" AssociatedControlID="NameTextBox" Text="Name" />
                    <asp:TextBox ID="NameTextBox" runat="server" MaxLength="100" required="required" />
                </p>
                <p>
                    <asp:Label ID="AddressLabel" runat="server" AssociatedControlID="AddressTextBox" Text="Address" />
                    <asp:TextBox ID="AddressTextBox" runat="server" MaxLength="200" required="required" />
                </p>
                <p>
                    <asp:Label ID="ZipCodeLabel" runat="server" AssociatedControlID="ZipCodeTextBox" Text="ZIP code" />
                    <asp:TextBox ID="ZipCodeTextBox" runat="server" MaxLength="20" required="required" />
                </p>
                <p>
                    <asp:Label ID="PhoneNumberLabel" runat="server" AssociatedControlID="PhoneNumberTextBox" Text="Phone number" />
                    <asp:TextBox ID="PhoneNumberTextBox" runat="server" TextMode="Phone" MaxLength="30" required="required" />
                </p>
                <p>
                    <asp:Label ID="PaymentTypeLabel" runat="server" AssociatedControlID="PaymentTypeTextBox" Text="Payment type" />
                    <asp:TextBox ID="PaymentTypeTextBox" runat="server" TextMode="Number" />
                </p>
            </fieldset>
            <br />
            <br />

            <asp:Button ID="btnPlaceOrder" runat="server" Text="Place Order" OnClick="btnPlaceOrder_Click" />
        </div>
    </form>
</body>
</html>
