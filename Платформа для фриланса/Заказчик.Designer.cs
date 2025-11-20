namespace Платформа_для_фриланса
{
    partial class Заказчик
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
            this.btnAddProject = new System.Windows.Forms.Button();
            this.btnMyOrders = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnAddProject
            // 
            this.btnAddProject.Font = new System.Drawing.Font("Microsoft YaHei", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnAddProject.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnAddProject.Location = new System.Drawing.Point(516, 410);
            this.btnAddProject.Margin = new System.Windows.Forms.Padding(6);
            this.btnAddProject.Name = "btnAddProject";
            this.btnAddProject.Size = new System.Drawing.Size(589, 245);
            this.btnAddProject.TabIndex = 1;
            this.btnAddProject.Text = "Разместить заказ";
            this.btnAddProject.UseVisualStyleBackColor = true;
            this.btnAddProject.Click += new System.EventHandler(this.btnAddProject_Click);
            // 
            // btnMyOrders
            // 
            this.btnMyOrders.BackColor = System.Drawing.Color.Transparent;
            this.btnMyOrders.Font = new System.Drawing.Font("Microsoft YaHei", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.btnMyOrders.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.btnMyOrders.Location = new System.Drawing.Point(516, 144);
            this.btnMyOrders.Margin = new System.Windows.Forms.Padding(6);
            this.btnMyOrders.Name = "btnMyOrders";
            this.btnMyOrders.Size = new System.Drawing.Size(589, 236);
            this.btnMyOrders.TabIndex = 2;
            this.btnMyOrders.Text = "Посмотреть ваши заказы";
            this.btnMyOrders.UseVisualStyleBackColor = false;
            this.btnMyOrders.Click += new System.EventHandler(this.btnMyOrders_Click);
            // 
            // Заказчик
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Платформа_для_фриланса.Properties.Resources._00c67e7bb0f085a29f4afe07a91f5fd4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1600, 866);
            this.Controls.Add(this.btnMyOrders);
            this.Controls.Add(this.btnAddProject);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "Заказчик";
            this.Text = "Заказчик";
            this.Load += new System.EventHandler(this.Заказчик_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnAddProject;
        private System.Windows.Forms.Button btnMyOrders;
    }
}