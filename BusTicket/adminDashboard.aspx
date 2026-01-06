<%@ Page Title="" Language="C#" MasterPageFile="~/adminFormat.Master" AutoEventWireup="true" CodeBehind="adminDashboard.aspx.cs" Inherits="BusTicket.adminDashboard" %>
<%@ Register assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35" namespace="System.Web.UI.DataVisualization.Charting" tagprefix="asp" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder2" runat="server">
    <div class="overview">
                <div class="title">
                    <i class="uil uil-tachometer-fast-alt"></i>
                    <span class="text">Dashboard</span>
                </div>

                <div class="boxes">
                    <div class="box box1">
                        <i class="uil uil-thumbs-up"></i>
                        <span class="text">Incoming</span>
                        <span class="number">
                            <asp:Label ID="incomeLbl" runat="server"></asp:Label></span>
                    </div>
                    <div class="box box2">
                        <i class="uil uil-comments"></i>
                        <span class="text">Bus</span>
                        <span class="number">
                            <asp:Label ID="busNum" runat="server"></asp:Label></span>
                    </div>
                    <div class="box box3">
                        <i class="uil uil-share"></i>
                        <span class="text">Booking</span>
                        <span class="number">
                            <asp:Label ID="bookingNum" runat="server"></asp:Label>
                        </span>
                    </div>
                </div>
            </div>

            <div class="activity">
                <div class="title">
                    <i class="uil uil-clock-three"></i>
                    <span class="text">Recent Activity</span>
                </div>
                
                <div class="activity-data">
                    
                    <asp:Chart ID="Chart1" runat="server" Width="500px" Height="500px">
                        <series>
                            <asp:Series Name="Series1">
                            </asp:Series>
                        </series>
                        <chartareas>
                            <asp:ChartArea Name="ChartArea1">
                            </asp:ChartArea>
                        </chartareas>
                    </asp:Chart>

                    <asp:Chart ID="Chart2" runat="server" Width="500px" Height="500px">
                        <series>
                            <asp:Series Name="Series1">
                            </asp:Series>
                        </series>
                        <chartareas>
                            <asp:ChartArea Name="ChartArea1">
                            </asp:ChartArea>
                        </chartareas>
                    </asp:Chart>
                    <br />
                    
                </div>
            </div>
</asp:Content>
