namespace APPROJECT
{
    partial class NewCustomer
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
            panel1 = new Panel();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBoxFirstName = new TextBox();
            textBoxLastName = new TextBox();
            textBoxEmail = new TextBox();
            textBoxPassword = new TextBox();
            btnRegister = new Button();
            fileSystemWatcher1 = new FileSystemWatcher();
            lbAlreadyAcc = new Label();
            label6 = new Label();
            textBoxUsername = new TextBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(824, 80);
            panel1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Black", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(324, 26);
            label1.Name = "label1";
            label1.Size = new Size(149, 38);
            label1.TabIndex = 0;
            label1.Text = "REGISTER";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(95, 164);
            label2.Name = "label2";
            label2.Size = new Size(106, 28);
            label2.TabIndex = 2;
            label2.Text = "First Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(95, 256);
            label3.Name = "label3";
            label3.Size = new Size(103, 28);
            label3.TabIndex = 3;
            label3.Text = "Last Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(95, 351);
            label4.Name = "label4";
            label4.Size = new Size(59, 28);
            label4.TabIndex = 4;
            label4.Text = "Email";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(95, 516);
            label5.Name = "label5";
            label5.Size = new Size(93, 28);
            label5.TabIndex = 5;
            label5.Text = "Password";
            // 
            // textBoxFirstName
            // 
            textBoxFirstName.Location = new Point(244, 168);
            textBoxFirstName.Name = "textBoxFirstName";
            textBoxFirstName.Size = new Size(331, 27);
            textBoxFirstName.TabIndex = 6;
            // 
            // textBoxLastName
            // 
            textBoxLastName.Location = new Point(244, 256);
            textBoxLastName.Name = "textBoxLastName";
            textBoxLastName.Size = new Size(331, 27);
            textBoxLastName.TabIndex = 7;
            // 
            // textBoxEmail
            // 
            textBoxEmail.Location = new Point(244, 352);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(331, 27);
            textBoxEmail.TabIndex = 8;
            // 
            // textBoxPassword
            // 
            textBoxPassword.Location = new Point(244, 516);
            textBoxPassword.Name = "textBoxPassword";
            textBoxPassword.Size = new Size(331, 27);
            textBoxPassword.TabIndex = 9;
            // 
            // btnRegister
            // 
            btnRegister.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegister.Location = new Point(292, 604);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(169, 67);
            btnRegister.TabIndex = 10;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = true;
            btnRegister.Click += btnRegister_Click;
            // 
            // fileSystemWatcher1
            // 
            fileSystemWatcher1.EnableRaisingEvents = true;
            fileSystemWatcher1.SynchronizingObject = this;
            // 
            // lbAlreadyAcc
            // 
            lbAlreadyAcc.AutoSize = true;
            lbAlreadyAcc.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lbAlreadyAcc.Location = new Point(206, 704);
            lbAlreadyAcc.Name = "lbAlreadyAcc";
            lbAlreadyAcc.Size = new Size(331, 28);
            lbAlreadyAcc.TabIndex = 11;
            lbAlreadyAcc.Text = "Already have an account? Login here";
            lbAlreadyAcc.Click += label6_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(95, 422);
            label6.Name = "label6";
            label6.Size = new Size(99, 28);
            label6.TabIndex = 12;
            label6.Text = "Username";
            // 
            // textBoxUsername
            // 
            textBoxUsername.Location = new Point(244, 422);
            textBoxUsername.Name = "textBoxUsername";
            textBoxUsername.Size = new Size(331, 27);
            textBoxUsername.TabIndex = 13;
            // 
            // NewCustomer
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(824, 815);
            Controls.Add(textBoxUsername);
            Controls.Add(label6);
            Controls.Add(lbAlreadyAcc);
            Controls.Add(btnRegister);
            Controls.Add(textBoxPassword);
            Controls.Add(textBoxEmail);
            Controls.Add(textBoxLastName);
            Controls.Add(textBoxFirstName);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            Name = "NewCustomer";
            Text = "NewCustomer";
            Load += NewCustomer_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)fileSystemWatcher1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox textBoxFirstName;
        private TextBox textBoxLastName;
        private TextBox textBoxEmail;
        private TextBox textBoxPassword;
        private Button btnRegister;
        private FileSystemWatcher fileSystemWatcher1;
        private Label lbAlreadyAcc;
        private TextBox textBoxUsername;
        private Label label6;
    }
}