namespace Project5Columbus
{
    partial class FrmChoices1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmChoices1));
            this.lblInstructions = new System.Windows.Forms.Label();
            this.lblLeftDescription = new System.Windows.Forms.Label();
            this.lblRightDescription = new System.Windows.Forms.Label();
            this.txtLeftEndpoint = new System.Windows.Forms.TextBox();
            this.txtRightEndpoint = new System.Windows.Forms.TextBox();
            this.lblMiddleDescription = new System.Windows.Forms.Label();
            this.txtMiddleValue = new System.Windows.Forms.TextBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnCheck = new System.Windows.Forms.Button();
            this.lblMessage = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblInstructions.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(0, 0);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(800, 59);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = resources.GetString("lblInstructions.Text");
            this.lblInstructions.Click += new System.EventHandler(this.lblInstructions_Click);
            // 
            // lblLeftDescription
            // 
            this.lblLeftDescription.AutoSize = true;
            this.lblLeftDescription.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLeftDescription.Location = new System.Drawing.Point(231, 59);
            this.lblLeftDescription.Name = "lblLeftDescription";
            this.lblLeftDescription.Size = new System.Drawing.Size(105, 21);
            this.lblLeftDescription.TabIndex = 1;
            this.lblLeftDescription.Text = "Left Number";
            this.lblLeftDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblLeftDescription.Click += new System.EventHandler(this.lblLeftDescription_Click);
            // 
            // lblRightDescription
            // 
            this.lblRightDescription.AutoSize = true;
            this.lblRightDescription.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRightDescription.Location = new System.Drawing.Point(416, 59);
            this.lblRightDescription.Name = "lblRightDescription";
            this.lblRightDescription.Size = new System.Drawing.Size(115, 21);
            this.lblRightDescription.TabIndex = 2;
            this.lblRightDescription.Text = "Right Number";
            this.lblRightDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblRightDescription.Click += new System.EventHandler(this.lblRightDescription_Click);
            // 
            // txtLeftEndpoint
            // 
            this.txtLeftEndpoint.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtLeftEndpoint.Location = new System.Drawing.Point(215, 83);
            this.txtLeftEndpoint.Name = "txtLeftEndpoint";
            this.txtLeftEndpoint.Size = new System.Drawing.Size(150, 29);
            this.txtLeftEndpoint.TabIndex = 3;
            this.txtLeftEndpoint.TextChanged += new System.EventHandler(this.textBox1_TextChanged);
            // 
            // txtRightEndpoint
            // 
            this.txtRightEndpoint.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRightEndpoint.Location = new System.Drawing.Point(399, 83);
            this.txtRightEndpoint.Name = "txtRightEndpoint";
            this.txtRightEndpoint.Size = new System.Drawing.Size(150, 29);
            this.txtRightEndpoint.TabIndex = 4;
            // 
            // lblMiddleDescription
            // 
            this.lblMiddleDescription.AutoSize = true;
            this.lblMiddleDescription.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMiddleDescription.Location = new System.Drawing.Point(292, 128);
            this.lblMiddleDescription.Name = "lblMiddleDescription";
            this.lblMiddleDescription.Size = new System.Drawing.Size(184, 21);
            this.lblMiddleDescription.TabIndex = 5;
            this.lblMiddleDescription.Text = "Number to be Checked";
            this.lblMiddleDescription.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblMiddleDescription.Click += new System.EventHandler(this.lblMiddleDescription_Click);
            // 
            // txtMiddleValue
            // 
            this.txtMiddleValue.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMiddleValue.Location = new System.Drawing.Point(307, 152);
            this.txtMiddleValue.Name = "txtMiddleValue";
            this.txtMiddleValue.Size = new System.Drawing.Size(150, 29);
            this.txtMiddleValue.TabIndex = 6;
            this.txtMiddleValue.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtMiddleValue.TextChanged += new System.EventHandler(this.textBox3_TextChanged);
            // 
            // btnClear
            // 
            this.btnClear.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClear.Location = new System.Drawing.Point(215, 203);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 40);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "Clea&r";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // btnExit
            // 
            this.btnExit.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(449, 203);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 40);
            this.btnExit.TabIndex = 2;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // btnCheck
            // 
            this.btnCheck.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCheck.Location = new System.Drawing.Point(332, 203);
            this.btnCheck.Name = "btnCheck";
            this.btnCheck.Size = new System.Drawing.Size(100, 40);
            this.btnCheck.TabIndex = 1;
            this.btnCheck.Text = "&Check";
            this.btnCheck.UseVisualStyleBackColor = true;
            this.btnCheck.Click += new System.EventHandler(this.btnCheck_Click);
            // 
            // lblMessage
            // 
            this.lblMessage.BackColor = System.Drawing.Color.MistyRose;
            this.lblMessage.Font = new System.Drawing.Font("Times New Roman", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMessage.Location = new System.Drawing.Point(25, 301);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(750, 60);
            this.lblMessage.TabIndex = 10;
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // FrmChoices1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Lavender;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblMessage);
            this.Controls.Add(this.btnCheck);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.txtMiddleValue);
            this.Controls.Add(this.lblMiddleDescription);
            this.Controls.Add(this.txtRightEndpoint);
            this.Controls.Add(this.txtLeftEndpoint);
            this.Controls.Add(this.lblRightDescription);
            this.Controls.Add(this.lblLeftDescription);
            this.Controls.Add(this.lblInstructions);
            this.Name = "FrmChoices1";
            this.Text = "Columbus Choices";
            this.Load += new System.EventHandler(this.FrmChoices1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Label lblLeftDescription;
        private System.Windows.Forms.Label lblRightDescription;
        private System.Windows.Forms.TextBox txtLeftEndpoint;
        private System.Windows.Forms.TextBox txtRightEndpoint;
        private System.Windows.Forms.Label lblMiddleDescription;
        private System.Windows.Forms.TextBox txtMiddleValue;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnCheck;
        private System.Windows.Forms.Label lblMessage;
    }
}

