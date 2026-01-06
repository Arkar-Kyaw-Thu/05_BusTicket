<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="login.aspx.cs" Inherits="BusTicket.login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>

    <link rel="stylesheet" href="login.css" />
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/5.15.3/css/all.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div class="content">
            <div class="text">
            Login Form
            </div>
            <div class="field">
                <asp:TextBox ID="phnoTxt" runat="server" placeholder="Enter Your Phone Number"></asp:TextBox>
                <span class="fas fa-user"></span>
                <label><asp:RequiredFieldValidator ID="RequiredFieldValidator1" runat="server" ControlToValidate="phnoTxt" ErrorMessage="Phone number is required" ForeColor="#CC0000"></asp:RequiredFieldValidator></label>
            </div>
            <br />
            <div class="field">
                <asp:TextBox ID="passwordTxt" runat="server" placeholder="Enter Password" TextMode="Password"></asp:TextBox>
                <span class="fas fa-lock"></span>
                <label>Password</label>
            </div>
            
            <asp:Button ID="loginBtn" CssClass="lbutton" runat="server" Text="Login" OnClick="loginBtn_Click" />
            <div class="sign-up">
                Don't have account?
                <a href="register.aspx">signup now</a>
            </div>
        </div>
    </form>
</body>
</html>
