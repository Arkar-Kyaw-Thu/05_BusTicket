<%@ Page Title="" Language="C#" MasterPageFile="~/adminFormat.Master" AutoEventWireup="true" CodeBehind="passengerInfo.aspx.cs" Inherits="BusTicket.passengerInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">

    <div style="position:absolute;top:15%;width: 95%;padding: 0 20px;">
        
      <div style="width:100%;margin:auto;">
          <table style="width:100%;">
              <tr>
                  <td>
                      <h1>Booking</h1>
                  </td>
                  <td>
                      <h1>
                          Check Payment Date For <asp:Label ID="cDateLbl" runat="server" Text="Label"></asp:Label>
                      </h1>
                  </td>
              </tr>
              <tr>
                  <td>
                      <br />
                      <asp:Panel ID="Panel1" runat="server" Height="420px" Style="overflow-x:auto;"></asp:Panel>
                  </td>
                  <td>
                      <asp:Panel ID="Panel3" runat="server" Height="420px" Style="overflow-x:auto;"></asp:Panel>
                  </td>
              </tr>
          </table>
      </div>

         <asp:Panel ID="Panel2" runat="server" Width="730px" Height="650px" Style="position:absolute;top:-1%;left:15%;padding:20px;border:1px solid transparent;border-radius:30px;box-shadow:3px 3px 10px black;" Visible="False" BackColor="White">
            <table style="margin:auto;">
                <tr>
                    <td colspan="2" style="text-align:right;">
                        <asp:Button ID="xxBtn" runat="server" Text=" X " Height="40px" OnClick="xxBtn_Click" Width="50px" />
                    </td>
                </tr>
              <tr>
                <td colspan="2" style="text-align:center;">
                    <asp:TextBox ID="cidTxt" runat="server" Visible="false"></asp:TextBox>
                    <asp:Image ID="paidImage" runat="server" Height="60px" Width="60px" />
                    <br />
                    <asp:Label ID="paidLbl" runat="server" Font-Size="XX-Large" ForeColor="Lime" Text="Booking Successfully!"></asp:Label>
                    <hr />
                    <br />
                </td>
            </tr>
            <tr>
                <td class="auto-style2">
                    <asp:Label ID="Label2" runat="server" Font-Size="Large" Height="30px" Text="Name"></asp:Label>
                </td>
                <td class="auto-style2" style="text-align:right;">
                    <asp:Label ID="nameLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Font-Size="Large" Height="30px" Text="Gender"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="genderLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Font-Size="Large" Height="30px" Text="Age"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="ageLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Font-Size="Large" Height="30px" Text="Phone Number"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="phnoLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Font-Size="Large" Height="30px" Text="NRC"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="nrcLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label7" runat="server" Font-Size="Large" Height="30px" Text="Trip"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="startLbl" runat="server" Font-Size="Large" Height="30px" ></asp:Label>
                &nbsp;<asp:Label ID="toLbl" runat="server" Font-Size="Large" Height="30px" Text=" To "></asp:Label>
&nbsp;<asp:Label ID="endLbl" runat="server" Font-Size="Large" Height="30px" ></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label8" runat="server" Font-Size="Large" Height="30px" Text="BusName"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="busnameLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label9" runat="server" Font-Size="Large" Height="30px" Text="Date"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="dateLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                    ,
                    <asp:Label ID="timelbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label11" runat="server" Font-Size="Large" Height="30px" Text="Seat Number"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="seatLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label12" runat="server" Font-Size="Large" Height="30px" Text="Price"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="priceLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr style="text-align:center;">
                <td colspan="2">
                    <br />
                    <asp:Label ID="noticeLbl" runat="server" Text="" Font-Size="Large" ForeColor="Red"></asp:Label>
                    
                    <hr />
                </td>
            </tr>
            <tr style="text-align:center;">
                <td colspan="2">
                    <asp:Button ID="Cancel" runat="server" Text="Cancel" Height="40px" Width="100px" OnClick="cancel_Click" />
                </td>
            </tr>
                          </table>
                      </asp:Panel>
    </div>
</asp:Content>
