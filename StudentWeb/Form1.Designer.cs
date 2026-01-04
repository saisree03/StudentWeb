namespace StudentWeb
{
    partial class Form1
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
            this.LblName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.LblEmail = new System.Windows.Forms.Label();
            this.LblPhone = new System.Windows.Forms.Label();
            this.TxtName = new System.Windows.Forms.TextBox();
            this.TxtEmail = new System.Windows.Forms.TextBox();
            this.TxtPhn = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.Crtbtn = new System.Windows.Forms.Button();
            this.Update_btn = new System.Windows.Forms.Button();
            this.button7 = new System.Windows.Forms.Button();
            this.LblId = new System.Windows.Forms.Label();
            this.NId = new System.Windows.Forms.NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)(this.NId)).BeginInit();
            this.SuspendLayout();
            // 
            // LblName
            // 
            this.LblName.AutoSize = true;
            this.LblName.Font = new System.Drawing.Font("Sitka Small", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblName.Location = new System.Drawing.Point(138, 133);
            this.LblName.MinimumSize = new System.Drawing.Size(50, 20);
            this.LblName.Name = "LblName";
            this.LblName.Size = new System.Drawing.Size(88, 20);
            this.LblName.TabIndex = 0;
            this.LblName.Text = "Student Name";
            this.LblName.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Sitka Small", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.InfoText;
            this.label2.Location = new System.Drawing.Point(217, 30);
            this.label2.MinimumSize = new System.Drawing.Size(50, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(229, 28);
            this.label2.TabIndex = 1;
            this.label2.Text = "Student Management";
            // 
            // LblEmail
            // 
            this.LblEmail.AutoSize = true;
            this.LblEmail.Font = new System.Drawing.Font("Sitka Small", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblEmail.Location = new System.Drawing.Point(138, 190);
            this.LblEmail.MinimumSize = new System.Drawing.Size(50, 20);
            this.LblEmail.Name = "LblEmail";
            this.LblEmail.Size = new System.Drawing.Size(101, 20);
            this.LblEmail.TabIndex = 2;
            this.LblEmail.Text = "Student EmailId";
            // 
            // LblPhone
            // 
            this.LblPhone.AutoSize = true;
            this.LblPhone.Font = new System.Drawing.Font("Sitka Small", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblPhone.Location = new System.Drawing.Point(138, 253);
            this.LblPhone.MinimumSize = new System.Drawing.Size(50, 20);
            this.LblPhone.Name = "LblPhone";
            this.LblPhone.Size = new System.Drawing.Size(107, 20);
            this.LblPhone.TabIndex = 3;
            this.LblPhone.Text = "Student PhoneNo";
            // 
            // TxtName
            // 
            this.TxtName.Location = new System.Drawing.Point(281, 133);
            this.TxtName.Name = "TxtName";
            this.TxtName.Size = new System.Drawing.Size(224, 20);
            this.TxtName.TabIndex = 4;
            // 
            // TxtEmail
            // 
            this.TxtEmail.Location = new System.Drawing.Point(281, 190);
            this.TxtEmail.Name = "TxtEmail";
            this.TxtEmail.Size = new System.Drawing.Size(224, 20);
            this.TxtEmail.TabIndex = 5;
            // 
            // TxtPhn
            // 
            this.TxtPhn.Location = new System.Drawing.Point(281, 253);
            this.TxtPhn.Name = "TxtPhn";
            this.TxtPhn.Size = new System.Drawing.Size(224, 20);
            this.TxtPhn.TabIndex = 6;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Blue;
            this.button1.Location = new System.Drawing.Point(1, 93);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(95, 52);
            this.button1.TabIndex = 7;
            this.button1.Text = "Home";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Red;
            this.button2.Location = new System.Drawing.Point(1, 142);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(95, 58);
            this.button2.TabIndex = 8;
            this.button2.Text = "Student Details";
            this.button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.button3.Location = new System.Drawing.Point(1, 196);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(95, 60);
            this.button3.TabIndex = 9;
            this.button3.Text = "courses";
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Yellow;
            this.button4.Location = new System.Drawing.Point(1, 253);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(95, 59);
            this.button4.TabIndex = 10;
            this.button4.Text = "Enrolled Students";
            this.button4.UseVisualStyleBackColor = false;
            // 
            // Crtbtn
            // 
            this.Crtbtn.BackColor = System.Drawing.Color.Green;
            this.Crtbtn.Location = new System.Drawing.Point(114, 329);
            this.Crtbtn.Name = "Crtbtn";
            this.Crtbtn.Size = new System.Drawing.Size(99, 37);
            this.Crtbtn.TabIndex = 11;
            this.Crtbtn.Text = "Create";
            this.Crtbtn.UseVisualStyleBackColor = false;
            this.Crtbtn.Click += new System.EventHandler(this.Crtbtn_Click);
            // 
            // Update_btn
            // 
            this.Update_btn.BackColor = System.Drawing.Color.Cyan;
            this.Update_btn.Location = new System.Drawing.Point(264, 329);
            this.Update_btn.Name = "Update_btn";
            this.Update_btn.Size = new System.Drawing.Size(90, 37);
            this.Update_btn.TabIndex = 12;
            this.Update_btn.Text = "Update";
            this.Update_btn.UseVisualStyleBackColor = false;
            this.Update_btn.Click += new System.EventHandler(this.Update_btn_Click);
            // 
            // button7
            // 
            this.button7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.button7.Location = new System.Drawing.Point(419, 329);
            this.button7.Name = "button7";
            this.button7.Size = new System.Drawing.Size(86, 37);
            this.button7.TabIndex = 13;
            this.button7.Text = "Delete";
            this.button7.UseVisualStyleBackColor = false;
            // 
            // LblId
            // 
            this.LblId.AutoSize = true;
            this.LblId.Font = new System.Drawing.Font("Sitka Small", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LblId.Location = new System.Drawing.Point(138, 84);
            this.LblId.MinimumSize = new System.Drawing.Size(50, 20);
            this.LblId.Name = "LblId";
            this.LblId.Size = new System.Drawing.Size(67, 20);
            this.LblId.TabIndex = 14;
            this.LblId.Text = "Student Id";
            // 
            // NId
            // 
            this.NId.Location = new System.Drawing.Point(281, 84);
            this.NId.Name = "NId";
            this.NId.Size = new System.Drawing.Size(224, 20);
            this.NId.TabIndex = 15;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.NId);
            this.Controls.Add(this.LblId);
            this.Controls.Add(this.button7);
            this.Controls.Add(this.Update_btn);
            this.Controls.Add(this.Crtbtn);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.TxtPhn);
            this.Controls.Add(this.TxtEmail);
            this.Controls.Add(this.TxtName);
            this.Controls.Add(this.LblPhone);
            this.Controls.Add(this.LblEmail);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.LblName);
            this.MinimumSize = new System.Drawing.Size(50, 39);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.NId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LblName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label LblEmail;
        private System.Windows.Forms.Label LblPhone;
        private System.Windows.Forms.TextBox TxtName;
        private System.Windows.Forms.TextBox TxtEmail;
        private System.Windows.Forms.TextBox TxtPhn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button Crtbtn;
        private System.Windows.Forms.Button Update_btn;
        private System.Windows.Forms.Button button7;
        private System.Windows.Forms.Label LblId;
        private System.Windows.Forms.NumericUpDown NId;
    }
}

