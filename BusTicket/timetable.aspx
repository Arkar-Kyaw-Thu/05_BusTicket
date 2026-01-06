<%@ Page Title="" Language="C#" MasterPageFile="~/userFormat.Master" AutoEventWireup="true" CodeBehind="timetable.aspx.cs" Inherits="BusTicket.timetable" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style type="text/css">
        .auto-style1 {
            width: 100%;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <div style="position:absolute;top:18%;width: 100%;padding: 0 20px;">
      <div style="width:80%;margin:auto;padding:30px 30px;border:1px solid transparent;border-radius:30px;box-shadow:3px 3px 10px black;">
          <asp:Panel ID="Panel1" runat="server">
            <h1>Time Table</h1>
              <br />
            <hr />
          </asp:Panel>
      </div>
    </div>
</asp:Content>
