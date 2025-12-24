using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace HOME_task_SQL
{
    public partial class Form1 : Form
    {
        List<Department> dp;
        Dictionary<string, List<Course>> course;
        List<City> cty;

        string sqlcon = @"Data Source=DESKTOP-EI5T4BE\SQLEXPRESS;
                       Initial Catalog=master;
                       Integrated Security=True";
        public Form1()
        {
           
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cty = new List<City>
            {
                new City
                {
                    Name="ISB",

                },
                new City
                {
                    Name="RWP",
                }
            };

            dp = new List<Department>
            {
                new Department
                {
                    Code="001",
                    Name="BSCS"
                },
                new Department
                {
                    Code="002",
                    Name="BSAI"
                }

            };
            course = new Dictionary<string, List<Course>>
            {

                {
                   "001", new List<Course> {
                       new Course {Name ="AP",Code="02" },
                       new Course {Name = "La",Code="03" }
                   }

                },
                {
                    "002",new List<Course>
                    {
                        new Course {Name="Physisc",Code="04" },
                        new Course {Name="Math" , Code="05"}

                    }

                },
            };

            comboDP.DataSource = dp;
            comboDP.DisplayMember = "Name";
            comboDP.ValueMember = "Code";

            comboCIty.DataSource = cty;
            comboCIty.DisplayMember = "Name";

        }

        private void comboDP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboDP.SelectedItem!=null) {
                string select = comboDP.SelectedValue.ToString();

                
                if (course.ContainsKey(select))
                {
                    
                    comboCourse.DataSource = course[select];
                    comboCourse.DisplayMember = "Name";
                    comboCourse.ValueMember = "Code";   
                }

            }

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(sqlcon))
            {
                try
                {
                    con.Open();
                    string radio = radioM.Checked ? "Male" : "Female";
                    string check = checkBox1.Checked ? "Maried" : "Not Maried";

                    string query = "INSERT INTO STUDENTS (ARIDNO, NAMES, DATES, GENDER, STATUS, CITY, DEPARTMENT, COURSE) " +
               "VALUES (@ARIDNO, @NAMES, @DATES, @GENDER, @STATUS, @CITY, @DEPARTMENT, @COURSE)";

                    SqlCommand cmd = new SqlCommand(query, con);
                    
                    cmd.Parameters.AddWithValue("@ARIDNO", txtAridNO.Text);

                    cmd.Parameters.AddWithValue("@NAMES", txtName.Text);
                    cmd.Parameters.AddWithValue("@DATES", dateTimePicker1.Value); 
                    cmd.Parameters.AddWithValue("@GENDER", radio);                  
                    cmd.Parameters.AddWithValue("@STATUS", check);                 
                    cmd.Parameters.AddWithValue("@CITY", comboCIty.Text);
                    cmd.Parameters.AddWithValue("@DEPARTMENT", comboDP.Text);
                    cmd.Parameters.AddWithValue("@COURSE", comboCourse.Text);


                    cmd.ExecuteNonQuery();

                    MessageBox.Show("data enter ");
                    
                }
                catch (Exception ex)
                {
                    MessageBox.Show(" Connection Failed: " + ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                string gender = radioM.Checked ? "Male" : "Female";
                string check = checkBox1.Checked ? "Maried" : "Not Maried";

                using (SqlConnection con = new SqlConnection(sqlcon)) {
                    string query = "UPDATE STUDENTS SET " +
                            "NAMES = @NAMES, " +
                            "DATES = @DATES, " +
                            "GENDER = @GENDER, " +
                            "STATUS = @STATUS, " +
                            "CITY = @CITY, " +
                            "DEPARTMENT = @DEPARTMENT, " +
                            "COURSE = @COURSE " +   
                            "WHERE ARIDNO = @ARIDNO";

                    SqlCommand cmd = new SqlCommand(query,con);
                    cmd.Parameters.AddWithValue("@ARIDNO", txtAridNO.Text);
                    cmd.Parameters.AddWithValue("@NAMES", txtName.Text);
                    cmd.Parameters.AddWithValue("@DATES", dateTimePicker1.Value); 
                    cmd.Parameters.AddWithValue("@GENDER", gender);                  
                    cmd.Parameters.AddWithValue("@STATUS", check);                  
                    cmd.Parameters.AddWithValue("@CITY", comboCIty.Text);
                    cmd.Parameters.AddWithValue("@DEPARTMENT", comboDP.Text);
                    cmd.Parameters.AddWithValue("@COURSE", comboCourse.Text);
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Record updated successfully!");
                    else
                        MessageBox.Show("ARIDNO not found!");

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {

                using (SqlConnection con = new SqlConnection(sqlcon))
                {
                    string query = "DELETE FROM STUDENTS WHERE ARIDNO=@ARIDNO";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ARIDNO", txtAridNO.Text);
                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                        MessageBox.Show("Record deleted successfully!");
                    else
                        MessageBox.Show("ARIDNO not found!");


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnGet_Click(object sender, EventArgs e)
        {
            MessageBox.Show("CAmera ma hath hila ");
        }
    }
}
