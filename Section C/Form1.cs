using System.Formats.Nrbf;

namespace Section_C
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            string r1 = txtCode.Text + " " +
                txtMake.Text + " " +
                txtQuantity.Text;
            string records = r1;
            // Code to insert new record into the database

            lblOutput.Text = "Record added successfully: " + records;
            if (txtCode.Text == "" || txtMake.Text == "" || txtQuantity.Text == "")
            {
                lblOutput.Text = "Please fill in all fields.";
            }
            else { 
            }
            if (txtCode.Text.Length > 10)
            {
                lblOutput.Text = "Code must be less than 10 characters.";
            }
            if (txtMake.Text.Length > 3)
            {
                lblOutput.Text = "Make must be less than 3 characters.";
            }
            if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity < 0)
            {
                lblOutput.Text = "Quantity cant be a negative number.";
            }
            if (txtQuantity.Text.Contains("!") || txtQuantity.Text.Contains("@") || txtQuantity.Text.Contains("#"))
            {
                lblOutput.Text = "Quantity cannot contain special characters.";
            }
        }   

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Code to delete record from the database
            Console.WriteLine("Record deleted clicked.");
            lblOutput.Text = "Record deleted successfully.";
        
            txtCode.Text = "";
            txtMake.Text = "";
            txtQuantity.Text = "";
        }



        private void btnFind_Click(object sender, EventArgs e)
        {
            //display the previous inputs if not the same as the current input or not deleted before
            lblOutput.Text = "Record found: " + txtCode.Text + " " + txtMake.Text + " " + txtQuantity.Text;
            if (txtCode.Text == "" || txtMake.Text == "" || txtQuantity.Text == "")
            {
                lblOutput.Text = "Record not found.";
            }
        }

        private void lblOutput_TextChanged(object sender, EventArgs e)
        {
          
            
        }
    }
}
