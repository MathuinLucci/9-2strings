using System.Linq.Expressions;

namespace StringHandling
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            
            
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Please enter a valid email address.");
            } 
                    
            else
            {
                //email is anne@murach.com
                string email = txtEmail.Text.Trim(); //gets the email input by the user and trims off whitespace
                string[] parts = email.Split('@'); //splits the email based on the character provided here, which is @ in this case
                string name = parts[0]; //takes the part of the string before the @ (index in arrays and lists start at 0)
                string domain = parts[1]; //takes the part of the string after the @
                MessageBox.Show("User's name is " + name + ".\n User's email domain is " + domain + ". \n"); //Prints the data in a little
            }                                                                                                //popup window, one line over
                                                                                                             //the other. Tested and works!
        }


        private void btnFormat_Click(object sender, EventArgs e)
        {
            string city = txtCity.Text.Trim();
            string state = txtState.Text.Substring(0).Trim().ToUpper();
            string zip = txtZipCode.Text.Trim();

            if (!string.IsNullOrWhiteSpace(txtCity.Text) && !string.IsNullOrWhiteSpace(txtState.Text) && !string.IsNullOrWhiteSpace(txtZipCode.Text))
            {
                MessageBox.Show("City: " + city + "\n State: " + state + "\n Zip Code: " + zip);
            }
        
            else
            {
                MessageBox.Show("Please fill out all fields.");
            }
        
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}