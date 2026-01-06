<%@ Page Title="" Language="C#" MasterPageFile="~/adminFormat.Master" AutoEventWireup="true" CodeBehind="routeInfo.aspx.cs" Inherits="BusTicket.routeInfo" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div class="title">
        <i class="uil uil-tachometer-fast-alt"></i>
        <span class="text">Route Information</span>
        
        <asp:Button ID="addButton" runat="server" Height="30px" OnClick="addButton_Click" Text="+Add" Width="70px" style="margin-left:60%;"/>
        
    </div>

    <div>

        <asp:SqlDataSource ID="SqlDataSource1" runat="server" ConnectionString="<%$ ConnectionStrings:BusTicketBookingConnectionString %>" SelectCommand="SELECT * FROM [TimeTable]"></asp:SqlDataSource>

        <asp:GridView ID="GridView1" runat="server" Width="80%" Style="margin:auto;" AutoGenerateColumns="False" DataKeyNames="TId" DataSourceID="SqlDataSource1" OnRowCommand="GridView1_RowCommand" CellPadding="3" BackColor="White" BorderColor="#CCCCCC" BorderStyle="None" BorderWidth="1px">
            <Columns>
                <asp:BoundField DataField="TId" HeaderText="TId" SortExpression="TId" InsertVisible="False" ReadOnly="True" />
                <asp:BoundField DataField="Trip" HeaderText="Trip" SortExpression="Trip" />
                <asp:BoundField DataField="TripStart" HeaderText="TripStart" SortExpression="TripStart" />
                <asp:BoundField DataField="TripEnd" HeaderText="TripEnd" SortExpression="TripEnd" />
                <asp:BoundField DataField="Price" HeaderText="Price" SortExpression="Price" />
                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <center>
                            <asp:Button ID="editBtn" runat="server" Text="Edit" height="30px" width="80px" CommandName="Edit" CommandArgument='<%# Eval("TId") %>' />
                        </center>
                    </ItemTemplate>
               </asp:TemplateField>
            </Columns>
            <FooterStyle BackColor="White" ForeColor="#000066" />
            <HeaderStyle BackColor="#006699" Font-Bold="True" ForeColor="White" />
            <PagerStyle BackColor="White" ForeColor="#000066" HorizontalAlign="Left" />
            <RowStyle ForeColor="#000066" />
            <SelectedRowStyle BackColor="#669999" Font-Bold="True" ForeColor="White" />
            <SortedAscendingCellStyle BackColor="#F1F1F1" />
            <SortedAscendingHeaderStyle BackColor="#007DBB" />
            <SortedDescendingCellStyle BackColor="#CAC9C9" />
            <SortedDescendingHeaderStyle BackColor="#00547E" />
        </asp:GridView>
        
        <br />

        <div id="" style="position:absolute;left:20%;Top:200px;width:70%;">
            <asp:Panel ID="editPanel" runat="server" Width="60%" Style="box-shadow:3px 4px 12px black;border-radius:20px;padding:30px;" BackColor="White" Visible="False">
                <table class="auto-style1" style="width:100%;margin:auto;">
                    <tr>
                        <td colspan="2">
                            <asp:Button ID="cancelBtn" runat="server" Text="X" OnClick="cancelBtn_Click" Height="30px" Width="50px" style="float:right;"/>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"><h3 style="height: 50px">Edit Route Information</h3></td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="Label1" runat="server" Text="TimeTableId"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="eidTxt" runat="server" Height="25px" Width="180px" ReadOnly="True"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="Label2" runat="server" Text="Route"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="etripTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="Label3" runat="server" Text="Start"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="estartTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="Label4" runat="server" Text="End"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="eendTxt" runat="server" Height="25px" TextMode="MultiLine" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="Label5" runat="server" Text="Price"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="epriceTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="text-align:center;height:50px;">
                        <td>
                            <asp:Button ID="editBusBtn" runat="server" Text="Edit" Height="30px" Width="70px" style="margin-left:30px;" OnClick="editBusBtn_Click"/>
                        </td>
                        <td>
                            <asp:Button ID="deleteBusBtn" runat="server" Height="30px" Text="Delete" Width="70px" style="margin-right:50px;" OnClick="deleteBusBtn_Click"/>
                        </td>
                    </tr>
                </table>

            </asp:Panel></center>
        </div>

        <div id="Div2" style="position:absolute;left:20%;Top:200px;width:70%;">
            
            <asp:Panel ID="addPanel" runat="server" Width="60%" Style="margin:auto;box-shadow:3px 4px 12px black;border-radius:20px;padding:30px;" BackColor="White" Visible="False">
                <table class="auto-style1" style="width:100%;">
                    <tr>
                        <td colspan="2">
                            <asp:Button ID="aCancelBtn" runat="server" Text="X" OnClick="aCancelBtn_Click" Height="30px" Width="50px" style="float:right;"/>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"><h3 style="height: 50px">Add New Route</h3></td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="aLabel2" runat="server" Text="Trip"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="atripTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="aLabel3" runat="server" Text="Start"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="astartTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="aLabel4" runat="server" Text="End"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="aendTxt" runat="server" Height="25px" TextMode="MultiLine" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="text-align:center">
                            <asp:Label ID="aLabel5" runat="server" Text="Price"></asp:Label>
                        </td>
                        <td>
                            <asp:TextBox ID="apriceTxt" runat="server" Height="25px" Width="180px"></asp:TextBox>
                        </td>
                    </tr>
                    <tr style="text-align:center;height:50px;">
                        <td colspan="2">
                            <asp:Button ID="addBusBtn" runat="server" Text="Add" Height="30px" Width="70px"  OnClick="addBusBtn_Click"/>
                        </td>
                    </tr>
                </table>
            </asp:Panel>
            
        </div>
    </div>
</asp:Content>
