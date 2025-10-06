using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Threading;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace update_delete
{
    public partial class update : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void Button1_Click(object sender, EventArgs e)
        {
            string name = TextBox1.Text;
            string phoneno = TextBox2.Text;

            //radio button (logic )
            string gender = " ";
            if (RadioButton1.Checked == true)
            {
                gender = RadioButton1.Text;
            }
            else if (RadioButton2.Checked == true)
            {
                gender = RadioButton2.Text;
            }
            else if (RadioButton3.Checked == true)
            {
                gender = RadioButton3.Text;
            }

            //checkbox logic 
            string education = " ";
            if (CheckBox1.Checked == true)
            {
                education =CheckBox1.Text;
            }
            if (CheckBox2.Checked == true)
            {
                education = education + "," + CheckBox2.Text;
            }
            if(CheckBox3.Checked == true)
            {
                education = education + "," + CheckBox3.Text;
            }
            if (CheckBox4.Checked == true)
            {
                education = education + "," + CheckBox4.Text;
            }
            string course = DropDownList1.SelectedItem.ToString();

             //                      insert operation using ado .net
            //create  sql connection 

            SqlConnection connection = new SqlConnection("Data Source=DESKTOP-6CJ6VUL\\SQLEXPRESS;Initial Catalog=asp;Integrated Security=True;TrustServerCertificate=True");
            connection.Open();

            /// .............. ExecuteNonQuary....................

            string quary = "insert into up_date(name, phoneno, gender, education, course) values('" + name + "','" + phoneno + "','" + gender + "','" + education + "','" + course + "')";

            SqlCommand cmd = new SqlCommand(quary, connection);

            int i = cmd.ExecuteNonQuery();
            connection.Close();

            if (i > 0)
            {
                Response.Write("<script>alert('sucessfully inserted !');</script>");
            }
            else
            {
                Response.Write("<script>alter(' failed to insert !');</script>");
            }

            //    ///............. executescalar .............

            //string quary= "select gender,course from up_date where name='"+name+"'";
            // SqlCommand cm= new SqlCommand(quary,connection);
            // Object obj = cm.ExecuteScalar();
            //if (obj != null)
            //{
            //    string dell = obj.ToString();
            //    Label1.Text = dell;
            //}
            //else
            //{
            //    Label1.Text = "no data found";
            //}
            //connection.Close();
        }

        protected void Button8_Click(object sender, EventArgs e)
        {
            // logic to display the grid view table 

            SqlConnection con= new SqlConnection("Data Source=DESKTOP-6CJ6VUL\\SQLEXPRESS;Initial Catalog=asp;Integrated Security=True;TrustServerCertificate=True");
            con.Open();

            string quary = "select * from up_date";
            SqlCommand cmd = new SqlCommand(quary, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            //gridview 

            GridView1.DataSource = dt;
            GridView1 .DataBind();
            con.Close();
        }

        protected void Button6_Click(object sender, EventArgs e)
        {
            SqlConnection cond = new SqlConnection("Data Source=DESKTOP-6CJ6VUL\\SQLEXPRESS;Initial Catalog=asp;Integrated Security=True;TrustServerCertificate=True");
            cond.Open();

            string quary = "update up_date set phoneno='"+TextBox2.Text+"', course='"+DropDownList1.Text+"' where name='"+TextBox1.Text+"'";
            SqlCommand cmd = new SqlCommand(quary, cond);
            int i = cmd.ExecuteNonQuery();
            cond .Close();
            if (i > 0)
            {
                Response.Write("<script>alert('sucessfully updated !');</script>");
            }
            else
            {
                Response.Write("<script>alter(' failed to update !');</script>");
            }


        }

        protected void Button7_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection("Data Source=DESKTOP-6CJ6VUL\\SQLEXPRESS;Initial Catalog=asp;Integrated Security=True;TrustServerCertificate=True");
            con.Open();

            string quary = "delete from up_date where name='" + TextBox1.Text + "'";
            SqlCommand cmd = new SqlCommand(quary, con);
            int i = cmd.ExecuteNonQuery();
            con .Close();
            if (i > 0)
            {
                Response.Write("<script>alert('sucessfully deleted !');</script>");
            }
            else
            {
                Response.Write("<script>alter(' failed to delete !');</script>");
            }
        }
    }
}