<%@ Page Title="" Language="C#" MasterPageFile="~/userFormat.Master" AutoEventWireup="true" CodeBehind="booking.aspx.cs" Inherits="BusTicket.booking" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            height: 52px;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="position:absolute;top:18%;width: 100%;padding: 0 20px;">
     <div style="width:70%;margin:auto;padding:30px 30px;border:1px solid transparent;border-radius:30px;box-shadow:3px 3px 10px black;">
        <table class="auto-style1" style="margin:auto;text-align:left; width: auto;">
            <tr>
                <td colspan="2"><h1>Booking</h1></td>
            </tr>
            <tr>
                <td>
                    <asp:DropDownList ID="startDrl" runat="server" AutoPostBack="True" DataSourceID="SqlDataSource1" DataTextField="TripStart" DataValueField="TripStart" Height="40px" OnSelectedIndexChanged="startDrl_SelectedIndexChanged" Width="100px">
                        <asp:ListItem>Choose</asp:ListItem>
                    </asp:DropDownList>
                    <asp:Label ID="Label1" runat="server" Text="--------&gt;"></asp:Label>
                    <asp:DropDownList ID="endDrl" runat="server" AutoPostBack="True" Height="40px" OnSelectedIndexChanged="endDrl_SelectedIndexChanged" Enabled="False" Width="250px">
                    </asp:DropDownList>
                    <br />
                    <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:BusTicketBookingConnectionString %>" SelectCommand="SELECT DISTINCT [TripStart] FROM [TimeTable]"></asp:SqlDataSource>
                </td>
                <td rowspan="5">
                    <table class="auto-style2" style="width:400px;height:250px;margin-left:5%;margin-bottom:5%;">
                        <tr>
                            <td>
                                <h3>Presonal Information</h3>
                            </td>
                        </tr>
                        <tr>
                            <td>
                    <asp:Image ID="Image4" runat="server" Height="30px" ImageUrl="~/images/user.png" Width="30px" style="float:left;"/>
                    <asp:TextBox ID="nameTxt" runat="server" Height="30px" Width="200px" style="margin-left: 30px" placeholder="Enter Your Name"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td class="auto-style3">
                    <asp:Image ID="Image5" runat="server" Height="30px" ImageUrl="~/images/male-and-female.png" Width="30px"  Style="float:left;"/>
                    <asp:RadioButtonList ID="genderRdo" runat="server" style="margin-left: 60px" RepeatDirection="Horizontal">
                        <asp:ListItem>Male</asp:ListItem>
                        <asp:ListItem>Female</asp:ListItem>
                    </asp:RadioButtonList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                    <asp:Image ID="Image6" runat="server" Height="30px" ImageUrl="~/images/age-group.png" Width="30px" style="float:left;"/>
                    <asp:TextBox ID="ageTxt" runat="server" Height="30px" style="margin-left: 30px" Width="200px" placeholder="Enter Your Age"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                    <asp:Image ID="Image7" runat="server" Height="30px" Width="30px" ImageUrl="~/images/smartphone.png" style="float:left;"/>
                    <asp:TextBox ID="phnoTxt" runat="server" Height="30px" style="margin-left: 30px" Width="200px" placeholder="Enter Your Phone Number" MaxLength="6"></asp:TextBox>
                            </td>
                        </tr>
                        <tr>
                            <td>
                    <asp:Image ID="Image8" runat="server" Height="30px" Width="30px" ImageUrl="~/images/card.png" style="float:left;"/>
                    <asp:DropDownList ID="numDdl" runat="server" Height="30px" style="margin-left: 30px">
                        <asp:ListItem>1</asp:ListItem>
                        <asp:ListItem>2</asp:ListItem>
                        <asp:ListItem>3</asp:ListItem>
                        <asp:ListItem>4</asp:ListItem>
                        <asp:ListItem>5</asp:ListItem>
                        <asp:ListItem>6</asp:ListItem>
                        <asp:ListItem>7</asp:ListItem>
                        <asp:ListItem>8</asp:ListItem>
                        <asp:ListItem>9</asp:ListItem>
                        <asp:ListItem>10</asp:ListItem>
                        <asp:ListItem>11</asp:ListItem>
                        <asp:ListItem>12</asp:ListItem>
                        <asp:ListItem>13</asp:ListItem>
                        <asp:ListItem>14</asp:ListItem>
                    </asp:DropDownList>
                                /<asp:TextBox ID="bTxt" runat="server" Height="30px" Width="50px"></asp:TextBox>
                                (N)<asp:TextBox ID="numTxt" runat="server" Height="30px" placeholder="Enter Your NRC Number" MaxLength="6"></asp:TextBox>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Image ID="Image1" runat="server" Height="30px" ImageUrl="~/images/bus-stop.png" Width="30px" style="float:left;"/>
                    <asp:RadioButtonList ID="busRdo" runat="server" OnSelectedIndexChanged="busRdo_SelectedIndexChanged" AutoPostBack="True" Height="30px" RepeatDirection="Horizontal" Enabled="False">
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Image ID="Image2" runat="server" Height="30px" ImageUrl="~/images/back-in-time.png" Width="30px" style="float:left;"/>
                    <asp:RadioButtonList ID="timeRdo" runat="server" Height="30px" RepeatDirection="Horizontal" OnSelectedIndexChanged="timeRdo_SelectedIndexChanged" AutoPostBack="True" Enabled="False">
                    </asp:RadioButtonList>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:TextBox ID="dateTxt" runat="server" Height="30px" TextMode="Date" Width="240px" OnTextChanged="dateTxt_TextChanged" AutoPostBack="True"></asp:TextBox>
                    <asp:Label ID="notiLable" runat="server" ForeColor="#FF3300"></asp:Label>
                </td>
            </tr>
            <tr>
                <td>
                    <asp:Image ID="Image3" runat="server" Height="30px" ImageUrl="~/images/money-bag.png" Width="30px" style="float:left;"/>
                    <asp:Label ID="priceLable" runat="server" Font-Size="X-Large" Height="30px" style="margin-left: 19px"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <table class="auto-style1" style="width: 100%;margin:auto;">
                        <tr>
                        <td>
                            <asp:RadioButton ID="B2" runat="server" Height="50px" Text="B 2" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B4" runat="server" Height="50px" Text="B 4" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B6" runat="server" Height="50px" Text="B 6" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B8" runat="server" Height="50px" Text="B 8" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B10" runat="server" Height="50px" Text="B10" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B12" runat="server" Height="50px" Text="B12" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B14" runat="server" Height="50px" Text="B14" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B16" runat="server" Height="50px" Text="B16" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B18" runat="server" Height="50px" Text="B18" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                        <td>
                            <asp:RadioButton ID="B20" runat="server" Height="50px" Text="B20" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                        </td>
                    </tr>
                        <tr>
                <td>
                    <asp:RadioButton ID="B1" runat="server" Height="50px" Text="B 1" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B3" runat="server" Height="50px" Text="B 3" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B5" runat="server" Height="50px" Text="B 5" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B7" runat="server" Height="50px" Text="B 7" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B9" runat="server" Height="50px" Text="B 9" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B11" runat="server" Height="50px" Text="B11" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B13" runat="server" Height="50px" Text="B13" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B15" runat="server" Height="50px" Text="B15" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B17" runat="server" Height="50px" Text="B17" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="B19" runat="server" Height="50px" Text="B19" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
            </tr>
                        <tr>
                <td class="auto-style1">
                    <asp:RadioButton ID="A2" runat="server" Height="50px" Text="A 2" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A4" runat="server" Height="50px" Text="A 4" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A6" runat="server" Height="50px" Text="A 6" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A8" runat="server" Height="50px" Text="A 8" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A10" runat="server" Height="50px" Text="A10" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A12" runat="server" Height="50px" Text="A12" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A14" runat="server" Height="50px" Text="A14" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A16" runat="server" Height="50px" Text="A16" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A18" runat="server" Height="50px" Text="A18" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td class="auto-style1">
                    <asp:RadioButton ID="A20" runat="server" Height="50px" Text="A20" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
            </tr>
                        <tr>
                <td>
                    <asp:RadioButton ID="A1" runat="server" Height="50px" Text="A 1" Width="55px" BorderStyle="Groove" GroupName="SeatNumber" BorderColor="White"/>
                </td>
                <td>
                    <asp:RadioButton ID="A3" runat="server" Height="50px" Text="A 3" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A5" runat="server" Height="50px" Text="A 5" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A7" runat="server" Height="50px" Text="A 7" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A9" runat="server" Height="50px" Text="A 9" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A11" runat="server" Height="50px" Text="A11" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A13" runat="server" Height="50px" Text="A13" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A15" runat="server" Height="50px" Text="A15" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A17" runat="server" Height="50px" Text="A17" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
                <td>
                    <asp:RadioButton ID="A19" runat="server" Height="50px" Text="A19" Width="55px" BorderStyle="Groove" GroupName="SeatNumber"/>
                </td>
            </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="2">
                    <center><asp:Button ID="bookingBtn" runat="server" Text="Booking" style="margin-top:10px;" OnClick="bookingBtn_Click" Height="40px"/></center>
                </td>
            </tr>
        </table>
      </div>
    </div>
</asp:Content>
