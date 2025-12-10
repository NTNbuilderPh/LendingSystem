namespace Lending_System
{
    partial class frmLending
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmLending));
            this.lbluser = new System.Windows.Forms.Label();
            this.lblpass = new System.Windows.Forms.Label();
            this.txtuser = new System.Windows.Forms.TextBox();
            this.txtpass = new System.Windows.Forms.TextBox();
            this.lblforgot = new System.Windows.Forms.Label();
            this.btnlogin = new System.Windows.Forms.Button();
            this.cmbrole = new System.Windows.Forms.ComboBox();
            this.chkpass = new System.Windows.Forms.CheckBox();
            this.lblselectusertype = new System.Windows.Forms.Label();
            this.lbllogin = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lbluser
            // 
            this.lbluser.AutoSize = true;
            this.lbluser.BackColor = System.Drawing.Color.Transparent;
            this.lbluser.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbluser.ForeColor = System.Drawing.Color.Transparent;
            this.lbluser.Location = new System.Drawing.Point(100, 121);
            this.lbluser.Name = "lbluser";
            this.lbluser.Size = new System.Drawing.Size(87, 20);
            this.lbluser.TabIndex = 0;
            this.lbluser.Text = "User name";
            // 
            // lblpass
            // 
            this.lblpass.AutoSize = true;
            this.lblpass.BackColor = System.Drawing.Color.Transparent;
            this.lblpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblpass.ForeColor = System.Drawing.Color.Transparent;
            this.lblpass.Location = new System.Drawing.Point(100, 251);
            this.lblpass.Name = "lblpass";
            this.lblpass.Size = new System.Drawing.Size(78, 20);
            this.lblpass.TabIndex = 1;
            this.lblpass.Text = "Password";
            // 
            // txtuser
            // 
            this.txtuser.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtuser.Location = new System.Drawing.Point(104, 144);
            this.txtuser.Multiline = true;
            this.txtuser.Name = "txtuser";
            this.txtuser.Size = new System.Drawing.Size(395, 31);
            this.txtuser.TabIndex = 2;
            // 
            // txtpass
            // 
            this.txtpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtpass.Location = new System.Drawing.Point(104, 274);
            this.txtpass.Multiline = true;
            this.txtpass.Name = "txtpass";
            this.txtpass.PasswordChar = '*';
            this.txtpass.Size = new System.Drawing.Size(395, 31);
            this.txtpass.TabIndex = 3;
            // 
            // lblforgot
            // 
            this.lblforgot.AutoSize = true;
            this.lblforgot.BackColor = System.Drawing.Color.Transparent;
            this.lblforgot.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblforgot.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Underline, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblforgot.ForeColor = System.Drawing.Color.Transparent;
            this.lblforgot.Location = new System.Drawing.Point(102, 308);
            this.lblforgot.Name = "lblforgot";
            this.lblforgot.Size = new System.Drawing.Size(128, 20);
            this.lblforgot.TabIndex = 4;
            this.lblforgot.Text = "Forgot password";
            this.lblforgot.Click += new System.EventHandler(this.lblforgot_Click);
            // 
            // btnlogin
            // 
            this.btnlogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogin.Location = new System.Drawing.Point(104, 473);
            this.btnlogin.Name = "btnlogin";
            this.btnlogin.Size = new System.Drawing.Size(110, 30);
            this.btnlogin.TabIndex = 5;
            this.btnlogin.Text = "Login";
            this.btnlogin.UseVisualStyleBackColor = true;
            this.btnlogin.Click += new System.EventHandler(this.btnlogin_Click);
            // 
            // cmbrole
            // 
            this.cmbrole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbrole.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbrole.FormattingEnabled = true;
            this.cmbrole.Location = new System.Drawing.Point(104, 412);
            this.cmbrole.Name = "cmbrole";
            this.cmbrole.Size = new System.Drawing.Size(395, 28);
            this.cmbrole.TabIndex = 6;
            this.cmbrole.SelectedIndexChanged += new System.EventHandler(this.cmbrole_SelectedIndexChanged);
            // 
            // chkpass
            // 
            this.chkpass.AutoSize = true;
            this.chkpass.BackColor = System.Drawing.Color.Transparent;
            this.chkpass.Cursor = System.Windows.Forms.Cursors.Hand;
            this.chkpass.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkpass.ForeColor = System.Drawing.Color.Transparent;
            this.chkpass.Location = new System.Drawing.Point(358, 247);
            this.chkpass.Name = "chkpass";
            this.chkpass.Size = new System.Drawing.Size(141, 24);
            this.chkpass.TabIndex = 7;
            this.chkpass.Text = "Show Password";
            this.chkpass.UseVisualStyleBackColor = false;
            this.chkpass.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // lblselectusertype
            // 
            this.lblselectusertype.AutoSize = true;
            this.lblselectusertype.BackColor = System.Drawing.Color.Transparent;
            this.lblselectusertype.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblselectusertype.ForeColor = System.Drawing.Color.Transparent;
            this.lblselectusertype.Location = new System.Drawing.Point(100, 368);
            this.lblselectusertype.Name = "lblselectusertype";
            this.lblselectusertype.Size = new System.Drawing.Size(130, 20);
            this.lblselectusertype.TabIndex = 8;
            this.lblselectusertype.Text = "Select User Type";
            // 
            // lbllogin
            // 
            this.lbllogin.AutoSize = true;
            this.lbllogin.BackColor = System.Drawing.Color.Transparent;
            this.lbllogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbllogin.ForeColor = System.Drawing.Color.Transparent;
            this.lbllogin.Location = new System.Drawing.Point(98, 52);
            this.lbllogin.Name = "lbllogin";
            this.lbllogin.Size = new System.Drawing.Size(80, 31);
            this.lbllogin.TabIndex = 9;
            this.lbllogin.Text = "Login";
            // 
            // frmLending
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Highlight;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(611, 603);
            this.Controls.Add(this.lbllogin);
            this.Controls.Add(this.lblselectusertype);
            this.Controls.Add(this.chkpass);
            this.Controls.Add(this.cmbrole);
            this.Controls.Add(this.btnlogin);
            this.Controls.Add(this.lblforgot);
            this.Controls.Add(this.txtpass);
            this.Controls.Add(this.txtuser);
            this.Controls.Add(this.lblpass);
            this.Controls.Add(this.lbluser);
            this.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmLending";
            this.Text = "Lending System";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbluser;
        private System.Windows.Forms.Label lblpass;
        private System.Windows.Forms.TextBox txtuser;
        private System.Windows.Forms.TextBox txtpass;
        private System.Windows.Forms.Label lblforgot;
        private System.Windows.Forms.Button btnlogin;
        private System.Windows.Forms.ComboBox cmbrole;
        private System.Windows.Forms.CheckBox chkpass;
        private System.Windows.Forms.Label lblselectusertype;
        private System.Windows.Forms.Label lbllogin;
    }
}

