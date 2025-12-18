namespace Football_System
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Button btnManageReservations;
        private System.Windows.Forms.Button btnViewFields;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnManageReservations = new System.Windows.Forms.Button();
            this.btnViewFields = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblWelcome
            // 
            this.lblWelcome.AutoSize = true;
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 16F);
            this.lblWelcome.Location = new System.Drawing.Point(152, 152);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.Size = new System.Drawing.Size(577, 37);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "Football Field Reservation System - Football DB";
            // 
            // btnManageReservations
            // 
            this.btnManageReservations.Location = new System.Drawing.Point(207, 287);
            this.btnManageReservations.Name = "btnManageReservations";
            this.btnManageReservations.Size = new System.Drawing.Size(180, 48);
            this.btnManageReservations.TabIndex = 1;
            this.btnManageReservations.Text = "Manage Reservations";
            this.btnManageReservations.UseVisualStyleBackColor = true;
            this.btnManageReservations.Click += new System.EventHandler(this.btnManageReservations_Click);
            // 
            // btnViewFields
            // 
            this.btnViewFields.Location = new System.Drawing.Point(486, 287);
            this.btnViewFields.Name = "btnViewFields";
            this.btnViewFields.Size = new System.Drawing.Size(180, 48);
            this.btnViewFields.TabIndex = 2;
            this.btnViewFields.Text = "View Fields & Schedule";
            this.btnViewFields.UseVisualStyleBackColor = true;
            this.btnViewFields.Click += new System.EventHandler(this.btnViewFields_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Football_System.Properties.Resources.img1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(914, 520);
            this.Controls.Add(this.btnViewFields);
            this.Controls.Add(this.btnManageReservations);
            this.Controls.Add(this.lblWelcome);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "Form1";
            this.Text = "Football Field Reservation System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}

