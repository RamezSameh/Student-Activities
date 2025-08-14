namespace fci
{
    partial class mangestudents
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
            this.btnadd = new System.Windows.Forms.Button();
            this.search = new System.Windows.Forms.Button();
            this.btndelete = new System.Windows.Forms.Button();
            this.update = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnadd
            // 
            this.btnadd.Location = new System.Drawing.Point(114, 55);
            this.btnadd.Name = "btnadd";
            this.btnadd.Size = new System.Drawing.Size(119, 39);
            this.btnadd.TabIndex = 0;
            this.btnadd.Text = "اطافة طالب";
            this.btnadd.UseVisualStyleBackColor = true;
            this.btnadd.Click += new System.EventHandler(this.btnadd_Click);
            // 
            // search
            // 
            this.search.Location = new System.Drawing.Point(114, 182);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(119, 39);
            this.search.TabIndex = 1;
            this.search.Text = "بحث";
            this.search.UseVisualStyleBackColor = true;
            this.search.Click += new System.EventHandler(this.search_Click);
            // 
            // btndelete
            // 
            this.btndelete.Location = new System.Drawing.Point(114, 305);
            this.btndelete.Name = "btndelete";
            this.btndelete.Size = new System.Drawing.Size(119, 39);
            this.btndelete.TabIndex = 2;
            this.btndelete.Text = "حذف طالب";
            this.btndelete.UseVisualStyleBackColor = true;
            this.btndelete.Click += new System.EventHandler(this.btndelete_Click);
            // 
            // update
            // 
            this.update.Location = new System.Drawing.Point(114, 415);
            this.update.Name = "update";
            this.update.Size = new System.Drawing.Size(119, 39);
            this.update.TabIndex = 3;
            this.update.Text = "تحديث";
            this.update.UseVisualStyleBackColor = true;
            this.update.Click += new System.EventHandler(this.update_Click);
            // 
            // mangestudents
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(357, 499);
            this.Controls.Add(this.update);
            this.Controls.Add(this.btndelete);
            this.Controls.Add(this.search);
            this.Controls.Add(this.btnadd);
            this.Name = "mangestudents";
            this.Text = "إدارة الطلاب";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnadd;
        private System.Windows.Forms.Button search;
        private System.Windows.Forms.Button btndelete;
        private System.Windows.Forms.Button update;
    }
}

