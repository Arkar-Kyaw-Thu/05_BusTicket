<%@ Page Title="" Language="C#" MasterPageFile="~/adminFormat.Master" AutoEventWireup="true" CodeBehind="bookingFormDetail.aspx.cs" Inherits="BusTicket.bookingFormDetail" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <asp:TextBox ID="cidTxt" runat="server" Visible="false"></asp:TextBox>
    <div style="position:absolute;top:18%;width: 95%;padding: 0 20px;">
      <div style="width:70%;margin:auto;padding:30px 30px;border:1px solid transparent;border-radius:30px;box-shadow:3px 3px 10px black;">
        <table class="auto-style1" style="margin:auto;">
            <tr>
                <td colspan="2" style="text-align:center;">
                    <asp:Image ID="Image1" runat="server" Height="60px" Width="60px" ImageUrl="~/images/check.png" />
                    <br />
                    <asp:Label ID="Label27" runat="server" Font-Size="XX-Large" ForeColor="Lime" Text="Booking Successfully!"></asp:Label>
                    <hr />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label1" runat="server" Font-Size="Large" Height="30px" Text="Name"></asp:Label>
                </td>
                <td class="auto-style2" style="text-align:right;">
                    <asp:Label ID="nameLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Font-Size="Large" Height="30px" Text="Gender"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="genderLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Font-Size="Large" Height="30px" Text="Age"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="ageLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Font-Size="Large" Height="30px" Text="Phone Number"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="phnoLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Font-Size="Large" Height="30px" Text="NRC"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="nrcLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Font-Size="Large" Height="30px" Text="Trip"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="startLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                &nbsp;<asp:Label ID="toLbl" runat="server" Font-Size="Large" Height="30px" Text=" To "></asp:Label>
&nbsp;<asp:Label ID="endLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label8" runat="server" Font-Size="Large" Height="30px" Text="BusName"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="busnameLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label9" runat="server" Font-Size="Large" Height="30px" Text="Date"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="dateLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                    ,
                    <asp:Label ID="timelbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label11" runat="server" Font-Size="Large" Height="30px" Text="Seat Number"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="seatLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label12" runat="server" Font-Size="Large" Height="30px" Text="Price"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="priceLbl" runat="server" Font-Size="Large" Height="30px" Text="Label"></asp:Label>
                </td>
            </tr>
            <tr style="text-align:center;">
                <td colspan="2">
                    <br />
                    <asp:Label ID="Label26" runat="server" Font-Size="Large" ForeColor="Red" Visible="False"></asp:Label>
                    
                    <hr />
                </td>
            </tr>
            <tr style="text-align:center;">
                <td colspan="2">
                    <br />
                    <asp:Button ID="Later" runat="server" Text="Later" Height="40px" Width="100px" OnClick="Later_Click" />
                </td>
            </tr>
        </table>
      </div>
    </div>
</asp:Content>
