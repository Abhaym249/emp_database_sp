<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Employee.aspx.cs" Inherits="Emp_databse_sp.Employee" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body style="height: 454px">
    <form id="form1" runat="server">
        <div>
            emp_no:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox1" runat="server"></asp:TextBox>
            <br />
            emp_name:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="TextBox2" runat="server"></asp:TextBox>
            <br />
            emp_address:&nbsp;&nbsp;&nbsp;&nbsp; <asp:TextBox ID="TextBox3" runat="server"></asp:TextBox>
            <br />
            emp_salary:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox4" runat="server"></asp:TextBox>
            <br />
            emp_phone:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:TextBox ID="TextBox5" runat="server"></asp:TextBox>
            <br />
&nbsp;<br />
            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
            <asp:ListBox ID="ListBox1" runat="server" Height="142px" Width="217px" OnSelectedIndexChanged="ListBox1_SelectedIndexChanged" AutoPostBack="True"></asp:ListBox>
            <br />
            <br />
        </div>
        <asp:Button ID="Button1" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="13pt" ForeColor="#0066FF" OnClick="Button1_Click" Text="Save" />
        <asp:Button ID="Button2" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="13pt" ForeColor="Red" Text="Update" OnClick="Button2_Click" />
        <asp:Button ID="Button3" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="13pt" ForeColor="#00CC66" Text="Delete" OnClick="Button3_Click" />
        <asp:Button ID="Button4" runat="server" Font-Bold="True" Font-Italic="True" Font-Size="13pt" ForeColor="#9900CC" OnClick="Button4_Click" Text="Display" />
    </form>
</body>
</html>
