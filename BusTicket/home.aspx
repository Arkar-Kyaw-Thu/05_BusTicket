<%@ Page Title="" Language="C#" MasterPageFile="~/userFormat.Master" AutoEventWireup="true" CodeBehind="home.aspx.cs" Inherits="BusTicket.home" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
<style>
.img {
    background-image:url('images/bus.jfif');
    background-repeat:no-repeat;
    background-size:cover;
    background-position:center;
    width: 100%;
    height: 100vh;
    
}

.img::before {
    content: '';
    position: absolute;
    height: 100%;
    width: 100%;
    background: rgba(0, 0, 0, 0.4);
}
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div class="img">

    </div>
    <div class="center">
        <div class="title">Bus Tickets</div>
        <div class="sub_title">You Can Buy Easily</div>
        <div class="btns">
            <a href="timetable.aspx" class="a">Learn More</a>
            <a href="booking.aspx" class="a">Booking</a>
        </div>
    </div>
</asp:Content>
