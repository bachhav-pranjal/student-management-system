using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using FireSharp.Config;
using FireSharp.Response;
using FireSharp.Interfaces;

namespace StudentManagementSystem
{
    public partial class StudentInfo : Form
    {
        public StudentInfo()
        {
            InitializeComponent();
        }


        IFirebaseConfig ifc = new FirebaseConfig()
        {
            AuthSecret = "QDWDWKqMJo8EmYUZDz8eOtbbbJ4ny3bgNhK5epi7",
            BasePath = "https://studentinfo-aae99-default-rtdb.firebaseio.com/"
        };
         
        
        


        


        IFirebaseClient client;

        private void StudentInfo_Load(object sender, EventArgs e)
        {
            try
            {
                client = new FireSharp.FirebaseClient(ifc);

            }

            catch
            {
                MessageBox.Show("There was some internet error");
            }
        }

        private void storeBtn_Click(object sender, EventArgs e)
        {
            Student std = new Student()
            {
                FullName =nameTbox.Text,
                RollNo = rollTbox.Text,
                Address = addressTbox.Text,
                Class = classTbox.Text
            };

            var set = client.Set(@"Students/"+ rollTbox.Text,std);

            MessageBox.Show("Data stored sucessfully!");
        }

        private void retriveBtn_Click(object sender, EventArgs e)
        {
            var res = client.Get(@"Students/" + rollTbox.Text);
            Student std = res.ResultAs<Student>();

            nameTbox.Text = std.FullName;
            addressTbox.Text = std.Address;
            classTbox.Text = std.Class;

            MessageBox.Show("Data retrived sucessfully!");


        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            Student std = new Student()
            {
                FullName = nameTbox.Text,
                RollNo = rollTbox.Text,
                Address = addressTbox.Text,
                Class = classTbox.Text
            };

            var set = client.Update(@"Students/" + rollTbox.Text, std);

            MessageBox.Show("Data update sucessfully!");
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {

            var set = client.Delete(@"Students/" + rollTbox.Text);

            MessageBox.Show("Data delete sucessfully!");
        }
    }
}



       

    

