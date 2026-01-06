<%@ Page Title="" Language="C#" MasterPageFile="~/userFormat.Master" AutoEventWireup="true" CodeBehind="history.aspx.cs" Inherits="BusTicket.history" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="position:absolute;top:8%;width: 100%;padding: 0 20px;">
      <div style="width:95%;margin:auto;padding:30px 30px;">
          <h1>History</h1>
          <table>
              <tr>
                  <td>
                      <asp:Panel ID="Panel1" runat="server" Height="600px" Width="600px" Style="overflow-x:auto;">
                          
                      </asp:Panel>
                  </td>
                  <td>
                      <asp:Panel ID="Panel2" runat="server" Width="730px" Height="600px" Style="padding:20px;border:1px solid transparent;border-radius:30px;box-shadow:3px 3px 10px black;margin-top:-100px;" Visible="False">
                          <table style="margin:auto;">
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
                    <asp:Label ID="Label1" runat="server" Font-Size="Large" Height="30px" Text="Name"></asp:Label>
                </td>
                <td class="auto-style2" style="text-align:right;">
                    <asp:Label ID="nameLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label2" runat="server" Font-Size="Large" Height="30px" Text="Gender"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="genderLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label3" runat="server" Font-Size="Large" Height="30px" Text="Age"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="ageLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label4" runat="server" Font-Size="Large" Height="30px" Text="Phone Number"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="phnoLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label5" runat="server" Font-Size="Large" Height="30px" Text="NRC"></asp:Label>
                </td>
                <td style="text-align:right;">
                    <asp:Label ID="nrcLbl" runat="server" Font-Size="Large" Height="30px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Label ID="Label6" runat="server" Font-Size="Large" Height="30px" Text="Trip"></asp:Label>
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
                    <asp:Button ID="Payment" runat="server" Text="Payment" Height="40px" Width="100px" OnClick="Payment_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="Cancel" runat="server" Text="Cancel" Height="40px" Width="100px" OnClick="cancel_Click" />
                </td>
            </tr>
                          </table>
                      </asp:Panel>
                  </td>
              </tr>
          </table>
      </div>

        <div style="position:absolute;top:20%;left:20%;width:60%;">
          <asp:Panel ID="paymentForm" runat="server" Style="width:50%;padding:30px;margin:auto;box-shadow:3px 4px 12px black;border-radius:10px;" Visible="false" BackColor="White">
            <table class="auto-style1" style="margin:auto;">
              <tr style="text-align:right;">
                  <td colspan="2">
                     <asp:Button ID="xBtn" runat="server" Font-Size="Large" OnClick="xBtn_Click" Text=" X " />
                  </td>
              </tr>
                <tr style="background-color:#3b4c91;">
                    <td colspan="2">
                        <asp:Label ID="Label13" runat="server" Text="Choose Payment" Font-Size="X-Large" ForeColor="White"></asp:Label>
                    </td>
                </tr>
              <tr>
                  <td style="text-align:center;">
                      <asp:ImageButton ID="ImageButton1" runat="server" Height="60px" Width="60px" OnClick="ImageButton1_Click" ImageUrl="~/images/kpay.png" />
                  </td>
                  <td rowspan="3">
                     <asp:Panel ID="paymentPanel" runat="server" Visible="False">
                      <table class="auto-style1">
                          <tr>
                              <td colspan="2">
                                  <asp:Label ID="titleLbl" runat="server" Font-Size="X-Large" Text="Label"></asp:Label>
                                  <br />
                              </td>
                          </tr>
                          <tr>
                              <td>
                                  <asp:Label ID="Label28" runat="server" Text="AccNo."></asp:Label>
                              </td>
                              <td>
                                  <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
                              </td>
                          </tr>
                          <tr>
                              <td>
                                  <asp:Label ID="Label29" runat="server" Text="PinNo."></asp:Label>
                              </td>
                              <td>
                                  <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
                              </td>
                          </tr>
                          <tr>
                              <td>
                                  <asp:Label ID="Label30" runat="server" Text="Amount"></asp:Label>
                              </td>
                              <td>
                                  <asp:TextBox ID="pTxt" runat="server"></asp:TextBox>
                              </td>
                          </tr>
                          <tr>
                              <td colspan="2" style="text-align:center;">
                                  <br />
                                  <asp:Button ID="payBtn" runat="server" Height="40px" Text="Pay Now" OnClick="payBtn_Click" />
                              </td>
                          </tr>
                      </table>
                     </asp:Panel>
                  </td>
              </tr>
              <tr>
                  <td style="text-align:center;">
                      <asp:ImageButton ID="ImageButton2" runat="server" Height="60px" Width="60px" OnClick="ImageButton2_Click" ImageUrl="~/images/payment1.png" />
                  </td>
              </tr>
              <tr>
                  <td>&nbsp;</td>
              </tr>
            </table>
          </asp:Panel>
      </div>
        <asp:Panel ID="sPanel" runat="server" Style="position:absolute;top:20%;left:25%;width:50%;padding:50px;background:white;border:1px solid black;" Visible="false">
            <table class="auto-style1" style="text-align:center;margin:auto;">
            <tr>
                <td>
                    <asp:Label ID="Label31" runat="server" Text="Payment Successfully!" Font-Size="XX-Large" ForeColor="Lime"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="okBtn" runat="server" Text="Ok" Font-Size="Large" Height="40px" Width="60px" OnClick="okBtn_Click" />
                </td>
            </tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="cPanel" runat="server" Style="position:absolute;top:20%;left:25%;width:50%;padding:50px;background:white;border:1px solid black;" Visible="false">
            <table class="auto-style1" style="text-align:center;margin:auto;">
            <tr>
                <td>
                    <asp:Label ID="cLabel31" runat="server" Text="Are you sure to cancel!" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="yesBtn" runat="server" Text="Yes" Font-Size="Large" Height="40px" Width="60px" OnClick="yesBtn_Click" />
                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                    <asp:Button ID="noBtn" runat="server" Text="No" Font-Size="Large" Height="40px" Width="60px" OnClick="noBtn_Click" />
                </td>
            </tr>
            </table>
        </asp:Panel>

        <asp:Panel ID="ccPanel" runat="server" Style="position:absolute;top:20%;left:25%;width:50%;padding:50px;background:white;border:1px solid black;" Visible="false">
            <table class="auto-style1" style="text-align:center;margin:auto;">
            <tr>
                <td>
                    <asp:Label ID="cLabel7" runat="server" Text="Cancel Successfully!" Font-Size="XX-Large" ForeColor="Red"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Button ID="okcBtn" runat="server" Text="Ok" Font-Size="Large" Height="40px" Width="60px" OnClick="okcBtn_Click" />
                </td>
            </tr>
            </table>
        </asp:Panel>
    </div>
</asp:Content>
