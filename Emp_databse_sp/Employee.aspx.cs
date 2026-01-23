using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Emp_databse_sp
{
    public partial class Employee : System.Web.UI.Page
    {
        SqlConnection con = new SqlConnection();
        protected void Page_Load(object sender, EventArgs e)
        {
            con.ConnectionString = ConfigurationManager.ConnectionStrings["Constr"].ConnectionString;
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
            if (Page.IsPostBack==false)
            {
                Disprec();
            }



        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = "insamp";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            cmd.Parameters.AddWithValue("@eno", TextBox1.Text);
            cmd.Parameters.AddWithValue("@ename", TextBox2.Text);
            cmd.Parameters.AddWithValue("@ea", TextBox3.Text);
            cmd.Parameters.AddWithValue("@esal", TextBox4.Text);
            cmd.Parameters.AddWithValue("@ephone", TextBox5.Text);
            cmd.ExecuteNonQuery();
            cmd.Dispose();

            Clear_rec();
            Disprec();

        }

        private void Clear_rec()
        {
            TextBox1.Text = string.Empty;
            TextBox2.Text = string.Empty;
            TextBox3.Text = string.Empty;
            TextBox4.Text = string.Empty;
            TextBox5.Text = string.Empty;
            TextBox1.Focus();
        }

        protected void Button4_Click(object sender, EventArgs e)
        {
            Disprec();
        }

        private void Disprec()
        {
            SqlCommand cmd = new SqlCommand("dispemp", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Connection = con;
            SqlDataReader dr;
            dr = cmd.ExecuteReader();
            ListBox1.DataTextField = "emp_name";
            ListBox1.DataValueField = "emp_no";
            ListBox1.DataSource = dr;
            ListBox1.DataBind();
            dr.Close();
            cmd.Dispose();
        }

        protected void ListBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("Findemp", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eno", ListBox1.SelectedItem.Value);   
            SqlDataReader dr = cmd.ExecuteReader();
            if(dr.HasRows)
            {
                dr.Read();
                TextBox1.Text = dr["emp_no"].ToString();
                TextBox2.Text = dr["emp_name"].ToString();
                TextBox3.Text = dr["emp_address"].ToString();
                TextBox4.Text = dr["emp_salary"].ToString();

            }
            dr.Close();
            cmd.Dispose();
        }

        protected void Button2_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("updemp", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eno", TextBox1.Text);
            cmd.Parameters.AddWithValue("@ename", TextBox2.Text);
            cmd.Parameters.AddWithValue("@ea", TextBox3.Text);
            cmd.Parameters.AddWithValue("@esal", TextBox4.Text);
            cmd.Parameters.AddWithValue("@ephone", TextBox5.Text);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            Disprec();
            Clear_rec();
        }

        protected void Button3_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("delemp", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@eno", TextBox1.Text);
            cmd.ExecuteNonQuery();
            cmd.Dispose();
            Disprec();
            Clear_rec();
        }
    }
}