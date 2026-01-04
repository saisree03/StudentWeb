namespace StudentWeb
{
    partial class Alignment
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
            this.label1 = new System.Windows.Forms.Label();
            this.Txt_text = new System.Windows.Forms.TextBox();
            this.Gb_Color = new System.Windows.Forms.GroupBox();
            this.Gb_Align = new System.Windows.Forms.GroupBox();
            this.Rb_Red = new System.Windows.Forms.RadioButton();
            this.Rb_Blue = new System.Windows.Forms.RadioButton();
            this.Rb_green = new System.Windows.Forms.RadioButton();
            this.Rb_left = new System.Windows.Forms.RadioButton();
            this.Rb_right = new System.Windows.Forms.RadioButton();
            this.Rb_Center = new System.Windows.Forms.RadioButton();
            this.Btn_home = new System.Windows.Forms.Button();
            this.Btn_logout = new System.Windows.Forms.Button();
            this.Gb_Color.SuspendLayout();
            this.Gb_Align.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(113, 114);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(45, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Text";
            // 
            // Txt_text
            // 
            this.Txt_text.Font = new System.Drawing.Font("Microsoft YaHei", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Txt_text.Location = new System.Drawing.Point(177, 114);
            this.Txt_text.Name = "Txt_text";
            this.Txt_text.Size = new System.Drawing.Size(284, 27);
            this.Txt_text.TabIndex = 1;
            // 
            // Gb_Color
            // 
            this.Gb_Color.Controls.Add(this.Rb_green);
            this.Gb_Color.Controls.Add(this.Rb_Blue);
            this.Gb_Color.Controls.Add(this.Rb_Red);
            this.Gb_Color.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gb_Color.Location = new System.Drawing.Point(104, 201);
            this.Gb_Color.Name = "Gb_Color";
            this.Gb_Color.Size = new System.Drawing.Size(167, 108);
            this.Gb_Color.TabIndex = 2;
            this.Gb_Color.TabStop = false;
            this.Gb_Color.Text = "Color";
            // 
            // Gb_Align
            // 
            this.Gb_Align.Controls.Add(this.Rb_Center);
            this.Gb_Align.Controls.Add(this.Rb_right);
            this.Gb_Align.Controls.Add(this.Rb_left);
            this.Gb_Align.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Gb_Align.Location = new System.Drawing.Point(361, 201);
            this.Gb_Align.Name = "Gb_Align";
            this.Gb_Align.Size = new System.Drawing.Size(167, 108);
            this.Gb_Align.TabIndex = 3;
            this.Gb_Align.TabStop = false;
            this.Gb_Align.Text = "Align";
            // 
            // Rb_Red
            // 
            this.Rb_Red.AutoSize = true;
            this.Rb_Red.Location = new System.Drawing.Point(11, 33);
            this.Rb_Red.Name = "Rb_Red";
            this.Rb_Red.Size = new System.Drawing.Size(51, 19);
            this.Rb_Red.TabIndex = 0;
            this.Rb_Red.TabStop = true;
            this.Rb_Red.Text = "Red";
            this.Rb_Red.UseVisualStyleBackColor = true;
            this.Rb_Red.CheckedChanged += new System.EventHandler(this.Rb_Red_CheckedChanged);
            // 
            // Rb_Blue
            // 
            this.Rb_Blue.AutoSize = true;
            this.Rb_Blue.Location = new System.Drawing.Point(11, 58);
            this.Rb_Blue.Name = "Rb_Blue";
            this.Rb_Blue.Size = new System.Drawing.Size(54, 19);
            this.Rb_Blue.TabIndex = 1;
            this.Rb_Blue.TabStop = true;
            this.Rb_Blue.Text = "Blue";
            this.Rb_Blue.UseVisualStyleBackColor = true;
            this.Rb_Blue.CheckedChanged += new System.EventHandler(this.Rb_Blue_CheckedChanged);
            // 
            // Rb_green
            // 
            this.Rb_green.AutoSize = true;
            this.Rb_green.Location = new System.Drawing.Point(11, 83);
            this.Rb_green.Name = "Rb_green";
            this.Rb_green.Size = new System.Drawing.Size(64, 19);
            this.Rb_green.TabIndex = 2;
            this.Rb_green.TabStop = true;
            this.Rb_green.Text = "Green";
            this.Rb_green.UseVisualStyleBackColor = true;
            this.Rb_green.CheckedChanged += new System.EventHandler(this.Rb_green_CheckedChanged);
            // 
            // Rb_left
            // 
            this.Rb_left.AutoSize = true;
            this.Rb_left.Location = new System.Drawing.Point(0, 30);
            this.Rb_left.Name = "Rb_left";
            this.Rb_left.Size = new System.Drawing.Size(50, 20);
            this.Rb_left.TabIndex = 0;
            this.Rb_left.TabStop = true;
            this.Rb_left.Text = "Left";
            this.Rb_left.UseVisualStyleBackColor = true;
            this.Rb_left.CheckedChanged += new System.EventHandler(this.Rb_left_CheckedChanged);
            // 
            // Rb_right
            // 
            this.Rb_right.AutoSize = true;
            this.Rb_right.Location = new System.Drawing.Point(0, 56);
            this.Rb_right.Name = "Rb_right";
            this.Rb_right.Size = new System.Drawing.Size(61, 20);
            this.Rb_right.TabIndex = 1;
            this.Rb_right.TabStop = true;
            this.Rb_right.Text = "Right";
            this.Rb_right.UseVisualStyleBackColor = true;
            this.Rb_right.CheckedChanged += new System.EventHandler(this.Rb_right_CheckedChanged);
            // 
            // Rb_Center
            // 
            this.Rb_Center.AutoSize = true;
            this.Rb_Center.Location = new System.Drawing.Point(0, 82);
            this.Rb_Center.Name = "Rb_Center";
            this.Rb_Center.Size = new System.Drawing.Size(70, 20);
            this.Rb_Center.TabIndex = 2;
            this.Rb_Center.TabStop = true;
            this.Rb_Center.Text = "Center";
            this.Rb_Center.UseVisualStyleBackColor = true;
            this.Rb_Center.CheckedChanged += new System.EventHandler(this.Rb_Center_CheckedChanged);
            // 
            // Btn_home
            // 
            this.Btn_home.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.Btn_home.Font = new System.Drawing.Font("Microsoft YaHei", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Btn_home.ForeColor = System.Drawing.SystemColors.ButtonHighlight;
            this.Btn_home.Location = new System.Drawing.Point(642, 0);
            this.Btn_home.Name = "Btn_home";
            this.Btn_home.Size = new System.Drawing.Size(75, 49);
            this.Btn_home.TabIndex = 4;
            this.Btn_home.Text = "Home";
            this.Btn_home.UseVisualStyleBackColor = false;
            this.Btn_home.Click += new System.EventHandler(this.Btn_home_Click);
            // 
            // Btn_logout
            // 
            this.Btn_logout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(192)))));
            this.Btn_logout.ForeColor = System.Drawing.Color.White;
            this.Btn_logout.Location = new System.Drawing.Point(713, 0);
            this.Btn_logout.Name = "Btn_logout";
            this.Btn_logout.Size = new System.Drawing.Size(75, 49);
            this.Btn_logout.TabIndex = 5;
            this.Btn_logout.Text = "Logout";
            this.Btn_logout.UseVisualStyleBackColor = false;
            this.Btn_logout.Click += new System.EventHandler(this.Btn_logout_Click);
            // 
            // Alignment
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Btn_logout);
            this.Controls.Add(this.Btn_home);
            this.Controls.Add(this.Gb_Align);
            this.Controls.Add(this.Gb_Color);
            this.Controls.Add(this.Txt_text);
            this.Controls.Add(this.label1);
            this.Name = "Alignment";
            this.Text = "Alignment";
            this.Gb_Color.ResumeLayout(false);
            this.Gb_Color.PerformLayout();
            this.Gb_Align.ResumeLayout(false);
            this.Gb_Align.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox Txt_text;
        private System.Windows.Forms.GroupBox Gb_Color;
        private System.Windows.Forms.RadioButton Rb_green;
        private System.Windows.Forms.RadioButton Rb_Blue;
        private System.Windows.Forms.RadioButton Rb_Red;
        private System.Windows.Forms.GroupBox Gb_Align;
        private System.Windows.Forms.RadioButton Rb_Center;
        private System.Windows.Forms.RadioButton Rb_right;
        private System.Windows.Forms.RadioButton Rb_left;
        private System.Windows.Forms.Button Btn_home;
        private System.Windows.Forms.Button Btn_logout;
    }
}