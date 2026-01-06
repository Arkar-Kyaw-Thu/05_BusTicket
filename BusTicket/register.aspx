<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="register.aspx.cs" Inherits="BusTicket.register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link rel="stylesheet" href="register.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="content">
            <div class="text">
                Register Form
            </div>
            <div class="field">
                <asp:TextBox ID="nameTxt" runat="server" placeholder="Enter Your Name"></asp:TextBox>
                <span class="fas fa-user"></span>
                <label><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="nameTxt" ErrorMessage="Name is required" ForeColor="#CC0000"></asp:RequiredFieldValidator></label>
            </div>
            <div class="field" style="margin-top: 20px;">
                <asp:TextBox ID="phnoTxt" runat="server"  placeholder="Enter Your Phone Number"></asp:TextBox>
                <span class="fas fa-user"></span>
                <label><asp:RequiredFieldValidator ID="RequiredFieldValidator2" runat="server" ControlToValidate="phnoTxt" ErrorMessage="Phone number is required" ForeColor="#CC0000"></asp:RequiredFieldValidator></label>
            </div>
            <div class="field" style="margin-top: 20px;">
                <asp:TextBox ID="addressTxt" runat="server" placeholder="Enter Your Address"></asp:TextBox>
                <span class="fas fa-user"></span>
                <label><asp:RequiredFieldValidator ID="RequiredFieldValidator3" runat="server" ControlToValidate="addressTxt" ErrorMessage="Address is required" ForeColor="#CC0000"></asp:RequiredFieldValidator></label>
            </div>
            <div class="field" style="margin-top: 20px;">
                <asp:TextBox ID="passwordTxt" runat="server" TextMode="Password" placeholder="Enter Password"></asp:TextBox>
                <span class="fas fa-user"></span>
                <label><asp:RequiredFieldValidator ID="RequiredFieldValidator4" runat="server" ControlToValidate="passwordTxt" ErrorMessage="Password is required" ForeColor="#CC0000"></asp:RequiredFieldValidator></label>
            </div>
            <div class="field" style="margin-top: 20px;">
                <asp:TextBox ID="confirmTxt" runat="server" TextMode="Password" placeholder="Confirm Password"></asp:TextBox>
                <span class="fas fa-lock"></span>
                <label><asp:CompareValidator ID="CompareValidator1" runat="server" ControlToCompare="passwordTxt" ControlToValidate="confirmTxt" ErrorMessage="Password must be same" ForeColor="#CC0000"></asp:CompareValidator></label>
            </div>
            <asp:Button ID="registerBtn" CssClass="rbutton" runat="server" Text="Register" OnClick="registerBtn_Click"/>
            <div class="sign-up">
                Already have a account?
                <a href="login.aspx">login now</a>
            </div>
        </div>
    </form>
</body>
</html>
