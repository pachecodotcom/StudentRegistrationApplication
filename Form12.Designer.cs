namespace WindowsFormsApp1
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
            this.lastname1 = new System.Windows.Forms.TextBox();
            this.Studentres = new System.Windows.Forms.Label();
            this.Lastname = new System.Windows.Forms.Label();
            this.Firstname = new System.Windows.Forms.Label();
            this.firstname1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.middlename1 = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.buttomale = new System.Windows.Forms.RadioButton();
            this.buttonfemale = new System.Windows.Forms.RadioButton();
            this.Dateofbirth = new System.Windows.Forms.Label();
            this.days = new System.Windows.Forms.ComboBox();
            this.months = new System.Windows.Forms.ComboBox();
            this.years = new System.Windows.Forms.ComboBox();
            this.register = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.program = new System.Windows.Forms.ComboBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // lastname1
            // 
            this.lastname1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lastname1.Location = new System.Drawing.Point(122, 121);
            this.lastname1.Multiline = true;
            this.lastname1.Name = "lastname1";
            this.lastname1.Size = new System.Drawing.Size(337, 28);
            this.lastname1.TabIndex = 1;
            // 
            // Studentres
            // 
            this.Studentres.AutoSize = true;
            this.Studentres.BackColor = System.Drawing.Color.MintCream;
            this.Studentres.Font = new System.Drawing.Font("MS PGothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Studentres.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Studentres.Location = new System.Drawing.Point(124, 42);
            this.Studentres.Name = "Studentres";
            this.Studentres.Size = new System.Drawing.Size(335, 27);
            this.Studentres.TabIndex = 2;
            this.Studentres.Text = "Student Registration Form";
            // 
            // Lastname
            // 
            this.Lastname.AutoSize = true;
            this.Lastname.BackColor = System.Drawing.Color.Transparent;
            this.Lastname.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.Lastname.ForeColor = System.Drawing.Color.Black;
            this.Lastname.Location = new System.Drawing.Point(93, 93);
            this.Lastname.Name = "Lastname";
            this.Lastname.Size = new System.Drawing.Size(115, 16);
            this.Lastname.TabIndex = 3;
            this.Lastname.Text = "LAST NAME *";
            // 
            // Firstname
            // 
            this.Firstname.AutoSize = true;
            this.Firstname.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.Firstname.Location = new System.Drawing.Point(88, 163);
            this.Firstname.Name = "Firstname";
            this.Firstname.Size = new System.Drawing.Size(120, 16);
            this.Firstname.TabIndex = 4;
            this.Firstname.Text = "FIRST NAME *";
            // 
            // firstname1
            // 
            this.firstname1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.firstname1.Location = new System.Drawing.Point(122, 192);
            this.firstname1.Multiline = true;
            this.firstname1.Name = "firstname1";
            this.firstname1.Size = new System.Drawing.Size(337, 28);
            this.firstname1.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(75, 232);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(133, 16);
            this.label1.TabIndex = 6;
            this.label1.Text = "MIDDLE NAME *";
            // 
            // middlename1
            // 
            this.middlename1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.middlename1.Location = new System.Drawing.Point(122, 263);
            this.middlename1.Multiline = true;
            this.middlename1.Name = "middlename1";
            this.middlename1.Size = new System.Drawing.Size(337, 28);
            this.middlename1.TabIndex = 7;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(93, 305);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(87, 16);
            this.label2.TabIndex = 8;
            this.label2.Text = "GENDER *";
            // 
            // buttomale
            // 
            this.buttomale.AutoSize = true;
            this.buttomale.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.buttomale.Location = new System.Drawing.Point(206, 305);
            this.buttomale.Name = "buttomale";
            this.buttomale.Size = new System.Drawing.Size(69, 20);
            this.buttomale.TabIndex = 9;
            this.buttomale.TabStop = true;
            this.buttomale.Text = "MALE";
            this.buttomale.UseVisualStyleBackColor = true;
            // 
            // buttonfemale
            // 
            this.buttonfemale.AutoSize = true;
            this.buttonfemale.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.buttonfemale.Location = new System.Drawing.Point(302, 305);
            this.buttonfemale.Name = "buttonfemale";
            this.buttonfemale.Size = new System.Drawing.Size(89, 20);
            this.buttonfemale.TabIndex = 10;
            this.buttonfemale.TabStop = true;
            this.buttonfemale.Text = "FEMALE";
            this.buttonfemale.UseVisualStyleBackColor = true;
            // 
            // Dateofbirth
            // 
            this.Dateofbirth.AutoSize = true;
            this.Dateofbirth.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.Dateofbirth.Location = new System.Drawing.Point(75, 339);
            this.Dateofbirth.Name = "Dateofbirth";
            this.Dateofbirth.Size = new System.Drawing.Size(146, 16);
            this.Dateofbirth.TabIndex = 11;
            this.Dateofbirth.Text = "DATE OF BIRTH *";
            // 
            // days
            // 
            this.days.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.days.FormattingEnabled = true;
            this.days.Location = new System.Drawing.Point(122, 375);
            this.days.Name = "days";
            this.days.Size = new System.Drawing.Size(100, 24);
            this.days.TabIndex = 12;
            this.days.Text = "-DAY-";
            // 
            // months
            // 
            this.months.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.months.FormattingEnabled = true;
            this.months.Location = new System.Drawing.Point(241, 375);
            this.months.Name = "months";
            this.months.Size = new System.Drawing.Size(100, 24);
            this.months.TabIndex = 13;
            this.months.Text = "-MONTH-";
            // 
            // years
            // 
            this.years.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold);
            this.years.FormattingEnabled = true;
            this.years.Location = new System.Drawing.Point(359, 375);
            this.years.Name = "years";
            this.years.Size = new System.Drawing.Size(100, 24);
            this.years.TabIndex = 14;
            this.years.Text = "-YEAR-";
            // 
            // register
            // 
            this.register.BackColor = System.Drawing.Color.Crimson;
            this.register.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.register.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.register.Location = new System.Drawing.Point(206, 481);
            this.register.Name = "register";
            this.register.Size = new System.Drawing.Size(170, 34);
            this.register.TabIndex = 15;
            this.register.Text = "REGISTER";
            this.register.UseVisualStyleBackColor = false;
            this.register.Enter += new System.EventHandler(this.SubmitButton_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::WindowsFormsApp1.Properties.Resources._9088e234_1e0c_411d_b0d7_dd1a2c1f3f76;
            this.pictureBox2.Location = new System.Drawing.Point(-6, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(604, 535);
            this.pictureBox2.TabIndex = 16;
            this.pictureBox2.TabStop = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("MS PGothic", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(75, 414);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(190, 16);
            this.label3.TabIndex = 17;
            this.label3.Text = "PROGRAM TO APPLY *";
            // 
            // program
            // 
            this.program.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.program.FormattingEnabled = true;
            this.program.ItemHeight = 15;
            this.program.Location = new System.Drawing.Point(122, 443);
            this.program.Name = "program";
            this.program.Size = new System.Drawing.Size(334, 23);
            this.program.TabIndex = 18;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(598, 530);
            this.Controls.Add(this.program);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.register);
            this.Controls.Add(this.years);
            this.Controls.Add(this.months);
            this.Controls.Add(this.days);
            this.Controls.Add(this.Dateofbirth);
            this.Controls.Add(this.buttonfemale);
            this.Controls.Add(this.buttomale);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.middlename1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.firstname1);
            this.Controls.Add(this.Firstname);
            this.Controls.Add(this.Lastname);
            this.Controls.Add(this.Studentres);
            this.Controls.Add(this.lastname1);
            this.Controls.Add(this.pictureBox2);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox lastname1;
        private System.Windows.Forms.Label Studentres;
        private System.Windows.Forms.Label Lastname;
        private System.Windows.Forms.Label Firstname;
        private System.Windows.Forms.TextBox firstname1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox middlename1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RadioButton buttomale;
        private System.Windows.Forms.RadioButton buttonfemale;
        private System.Windows.Forms.Label Dateofbirth;
        private System.Windows.Forms.ComboBox days;
        private System.Windows.Forms.ComboBox months;
        private System.Windows.Forms.ComboBox years;
        private System.Windows.Forms.Button register;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox program;
    }
}


