<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="PapaBobs.Web.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">

<head runat="server">
    <title>Papa Dave's Pizza</title>
    <link href="Content/bootstrap.min.css" rel="stylesheet" />
</head>

<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>Papa Dave's Pizza</h1>
            <p class="lead">Copyright © 2026 by David C. Untalan Jr.</p>
            <fieldset>
                <legend>Pizza</legend>
                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="sizeLabel" runat="server" CssClass="col-form-label sm:col-10"
                            AssociatedControlID="pizzaSizeDropDownList" Text="Size: " />
                    </div>
                    <div class="col-8">
                        <asp:DropDownList ID="pizzaSizeDropDownList" runat="server" CssClass="form-control">
                            <asp:ListItem Selected="True">Choose one...</asp:ListItem>
                            <asp:ListItem Value="Small">Small  (12 inch - $12)</asp:ListItem>
                            <asp:ListItem Value="Medium">Medium (14 inch - $14)</asp:ListItem>
                            <asp:ListItem Value="Large">Large  (16 inch - $16)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-2">
                        <asp:Label ID="errorPizzaSizeLabel" runat="server" CssClass="text-danger" />
                    </div>
                </div>
                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="crustLabel" runat="server" CssClass="col-form-label"
                            AssociatedControlID="pizzaCrustDropDownList" Text="Crust: " />
                    </div>
                    <div class="col-8">
                        <asp:DropDownList ID="pizzaCrustDropDownList" runat="server" CssClass="form-control">
                            <asp:ListItem Selected="True">Choose one...</asp:ListItem>
                            <asp:ListItem Value="Regular">Regular</asp:ListItem>
                            <asp:ListItem Value="Thin">Thin</asp:ListItem>
                            <asp:ListItem Value="Thick">Thick (+ $2)</asp:ListItem>
                        </asp:DropDownList>
                    </div>
                    <div class="col-2">
                        <asp:Label ID="errorCrustLabel" runat="server" CssClass="text-danger" />
                    </div>
                </div>
            </fieldset>

            <fieldset>
                <legend>Toppings</legend>
                <div class="form-field">
                    <asp:CheckBox ID="sausageCheckBox" runat="server" CssClass="check" />
                    <label for="sausageCheckBox">Sausage (+ $2)</label>
                </div>
                <div class="form-field">
                    <asp:CheckBox ID="pepperoniCheckBox" runat="server" CssClass="check" />
                    <label for="pepperoniCheckBox">Pepperoni (+ $1.50)</label>
                </div>
                <div class="form-field">
                    <asp:CheckBox ID="onionsCheckBox" runat="server" CssClass="check" />
                    <label for="onionsCheckBox">Onions (+ $1)</label>
                </div>
                <div class="form-field">
                    <asp:CheckBox ID="greenPeppersCheckBox" runat="server" CssClass="check" />
                    <label for="greenPeppersCheckBox">Green peppers (+ $1)</label>
                </div>
            </fieldset>
            <br>

            <fieldset>
                <legend>Deliver To:</legend>
                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="nameLabel" runat="server" AssociatedControlID="nameTextBox" Text="Name"
                            CssClass="col-form-label" />
                    </div>
                    <div class="col-10">
                        <asp:TextBox ID="nameTextBox" runat="server" MaxLength="100" required="required"
                            CssClass="form-control" />
                    </div>
                </div>

                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="addressLabel" runat="server" AssociatedControlID="addressTextBox"
                            Text="Address" CssClass="col-form-label" />
                    </div>
                    <div class="col-10">
                        <asp:TextBox ID="addressTextBox" runat="server" MaxLength="200" required="required"
                            CssClass="form-control" />
                    </div>
                </div>

                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="zipCodeLabel" runat="server" AssociatedControlID="zipCodeTextBox" Text="ZIP"
                            CssClass="col-form-label" />
                    </div>
                    <div class="col-10">
                        <asp:TextBox ID="zipCodeTextBox" runat="server" MaxLength="20" required="required"
                            CssClass="form-control" />
                    </div>
                </div>

                <div class="row mb-2 align-items-center">
                    <div class="col-2">
                        <asp:Label ID="phoneNumberLabel" runat="server" AssociatedControlID="phoneNumberTextBox"
                            Text="Phone" CssClass="col-form-label" />
                    </div>
                    <div class="col-10">
                        <asp:TextBox ID="phoneNumberTextBox" runat="server" TextMode="Phone" MaxLength="30"
                            required="required" CssClass="form-control" />
                    </div>
                </div>
            </fieldset>
            <br>

            <fieldset>
                <legend>Payment</legend>
                <div class="form-field">
                    <asp:RadioButton ID="cashRadioButton" runat="server" GroupName="paymentTypeGroup"
                        CssClass="radio" />
                    <label for="cashRadioButton">Cash Payment</label>
                </div>
                <div class="form-field">
                    <asp:RadioButton ID="creditCardRadioButton" runat="server" GroupName="paymentTypeGroup"
                        CssClass="radio" />
                    <label for="creditCardRadioButton">Credit Card</label>
                </div>
                <div class="form-field">
                    <asp:RadioButton ID="debitCardRadioButton" runat="server" GroupName="paymentTypeGroup"
                        CssClass="radio" />
                    <label for="debitCardRadioButton">Debit Card</label>
                </div>
                <div>
                    <asp:Label ID="errorPaymentTypeLabel" runat="server" CssClass="text-danger" />
                </div>
            </fieldset>
            <br>

            <fieldset>
                <legend>Total Cost:
                    <asp:Label ID="totalCostLabel" runat="server" Text="$ 0.00"></asp:Label></legend>
            </fieldset>
            <br>

            <div style="font-size: 24px;">
                <asp:Button ID="btnPlaceOrder" runat="server" CssClass="btn btn-primary btn-lg theme-primary btn-outline"
                    Text="Place Order" OnClick="btnPlaceOrder_Click" />
            </div>
        </div>
    </form>

    <script src="Scripts/bootstrap.min.js"></script>
</body>

</html>
