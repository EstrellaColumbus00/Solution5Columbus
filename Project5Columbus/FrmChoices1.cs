/*
 * Estrella Columbus 
 * C# Windows Forms - Range Checker Application 
 * Due Date: October 7, 2025
 */

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project5Columbus
{
    public partial class FrmChoices1 : Form
    {
        public FrmChoices1()
        {
            InitializeComponent();

            this.AcceptButton = btnCheck; //Enter key trigger "Check"
            this.CancelButton = btnExit; //Escape key trigger "Exit"
        }

        private void lblInstructions_Click(object sender, EventArgs e)
        {
            Label lblInstructions = new Label();
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Text = "Enter a number in each text box. Click the button to show if the number in the middle text box is between the numbers in the left and right text boxes. " +
                "The right number should be larger than the left number.";
            lblInstructions.Font = new Font("Times New Roman", 14);
            lblInstructions.TextAlign = ContentAlignment.TopLeft;
            lblInstructions.AutoSize = false;
            lblInstructions.Size = new Size(this.Width - 40, 80); // adjust width/height as needed
            lblInstructions.Location = new Point(20, 20);
            lblInstructions.BackColor = this.BackColor;
            lblInstructions.Name = "lblInstructions";
            this.Controls.Add(lblInstructions);
        }
        
        private void lblRightDescription_Click(object sender, EventArgs e)
        {
            Label lblRightDescription = new Label();
            lblRightDescription.Name = "lblRightDescription";
            lblRightDescription.Text = "Right Number";
            lblRightDescription.Font = new Font("Times New Roman", 14);
            lblRightDescription.TextAlign = ContentAlignment.MiddleCenter;
            lblRightDescription.AutoSize = false;
            lblRightDescription.Size = new Size(150, 40);
            lblRightDescription.Location = new Point(this.Width - 200, 120); // adjust for spacing
            lblRightDescription.BackColor = this.BackColor;
        }

        private void lblLeftDescription_Click(object sender, EventArgs e)
        {
            Label lblLeftDescription = new Label();
            lblLeftDescription.Name = "lblLeftDescription";
            lblLeftDescription.Text = "Left Number";
            lblLeftDescription.Font = new Font("Times New Roman", 14);
            lblLeftDescription.TextAlign = ContentAlignment.MiddleCenter;
            lblLeftDescription.AutoSize = false;
            lblLeftDescription.Size = new Size(150, 40);
            lblLeftDescription.Location = new Point(50, 120);
            lblLeftDescription.BackColor = this.BackColor;
        }

        private void lblMiddleDescription_Click(object sender, EventArgs e)
        {
            Label lblMiddleDescription = new Label();
            lblMiddleDescription.Name = "lblMiddleDescription";
            lblMiddleDescription.Text = "Left Number";
            lblMiddleDescription.Font = new Font("Times New Roman", 14);
            lblMiddleDescription.TextAlign = ContentAlignment.MiddleCenter;
            lblMiddleDescription.AutoSize = false;
            lblMiddleDescription.Size = new Size(150, 40);
            lblMiddleDescription.Location = new Point(50, 120);
            lblMiddleDescription.BackColor = this.BackColor;
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void FrmChoices1_Load(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            // Clearing out all textboxes and message label
            txtLeftEndpoint.Text = "";
            txtRightEndpoint.Text = "";
            txtMiddleValue.Text = "";
            lblMessage.Text = "";
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnCheck_Click(object sender, EventArgs e)
        {
            lblMessage.Text = ""; // Clear previous message

            // Try parsing all three numbers
            bool leftValid = int.TryParse(txtLeftEndpoint.Text, out int left);
            bool rightValid = int.TryParse(txtRightEndpoint.Text, out int right);
            bool middleValid = int.TryParse(txtMiddleValue.Text, out int middle);

            if (!leftValid || !rightValid || !middleValid)
            {
                lblMessage.Text = "Please enter valid whole numbers in all three boxes.";
                return;
            }

            // Check logic
            if (middle == left)
            {
                lblMessage.Text = "The number is equal to the lower end of the range.";
            }
            else if (middle == right)
            {
                lblMessage.Text = "The number is equal to the upper end of the range.";
            }
            else if (middle < left)
            {
                lblMessage.Text = "The number is lower than the low end of the range.";
            }
            else if (middle > right)
            {
                lblMessage.Text = "The number is higher than the high end of the range.";
            }
            else
            {
                lblMessage.Text = $"The number is in the range of {left} and {right}.";
            }

            // Clear middle textbox for next entry
            txtMiddleValue.Text = "";
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close(); //closes the form 
        }
    }
}
