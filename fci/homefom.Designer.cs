namespace fci
{
    partial class homefom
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
            this.btnstdmanage = new System.Windows.Forms.Button();
            this.deptmange = new System.Windows.Forms.Button();
            this.courmange = new System.Windows.Forms.Button();
            this.courregister = new System.Windows.Forms.Button();
            this.btnlogout = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnstdmanage
            // 
            this.btnstdmanage.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnstdmanage.Location = new System.Drawing.Point(88, 93);
            this.btnstdmanage.Name = "btnstdmanage";
            this.btnstdmanage.Size = new System.Drawing.Size(170, 36);
            this.btnstdmanage.TabIndex = 0;
            this.btnstdmanage.Text = "إدارة الطلاب";
            this.btnstdmanage.UseVisualStyleBackColor = true;
            this.btnstdmanage.Click += new System.EventHandler(this.btnstdmanage_Click);
            // 
            // deptmange
            // 
            this.deptmange.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deptmange.Location = new System.Drawing.Point(88, 183);
            this.deptmange.Name = "deptmange";
            this.deptmange.Size = new System.Drawing.Size(170, 36);
            this.deptmange.TabIndex = 1;
            this.deptmange.Text = "إدارة الاقسام";
            this.deptmange.UseVisualStyleBackColor = true;
            this.deptmange.Click += new System.EventHandler(this.deptmange_Click);
            // 
            // courmange
            // 
            this.courmange.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.courmange.Location = new System.Drawing.Point(88, 274);
            this.courmange.Name = "courmange";
            this.courmange.Size = new System.Drawing.Size(170, 36);
            this.courmange.TabIndex = 2;
            this.courmange.Text = "إدارة المقررات";
            this.courmange.UseVisualStyleBackColor = true;
            // 
            // courregister
            // 
            this.courregister.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.courregister.Location = new System.Drawing.Point(88, 355);
            this.courregister.Name = "courregister";
            this.courregister.Size = new System.Drawing.Size(170, 36);
            this.courregister.TabIndex = 3;
            this.courregister.Text = "تسجيل المقررات";
            this.courregister.UseVisualStyleBackColor = true;
            // 
            // btnlogout
            // 
            this.btnlogout.Font = new System.Drawing.Font("Tahoma", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnlogout.Location = new System.Drawing.Point(88, 445);
            this.btnlogout.Name = "btnlogout";
            this.btnlogout.Size = new System.Drawing.Size(170, 36);
            this.btnlogout.TabIndex = 4;
            this.btnlogout.Text = "خروج";
            this.btnlogout.UseVisualStyleBackColor = true;
            this.btnlogout.Click += new System.EventHandler(this.btnlogout_Click);
            // 
            // homefom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(370, 517);
            this.Controls.Add(this.btnlogout);
            this.Controls.Add(this.courregister);
            this.Controls.Add(this.courmange);
            this.Controls.Add(this.deptmange);
            this.Controls.Add(this.btnstdmanage);
            this.Name = "homefom";
            this.Text = "الصفحة الرئيسية";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnstdmanage;
        private System.Windows.Forms.Button deptmange;
        private System.Windows.Forms.Button courmange;
        private System.Windows.Forms.Button courregister;
        private System.Windows.Forms.Button btnlogout;
    }
}