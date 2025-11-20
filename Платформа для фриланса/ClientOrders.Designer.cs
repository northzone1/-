namespace Платформа_для_фриланса
{
    partial class ClientOrders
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
            this.DGVZ = new System.Windows.Forms.DataGridView();
            this.logz = new System.Windows.Forms.Label();
            this.Who = new System.Windows.Forms.Label();
            this.Rait = new System.Windows.Forms.Label();
            this.TakeInfo = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.Back = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.DGVZ)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // DGVZ
            // 
            this.DGVZ.BackgroundColor = System.Drawing.SystemColors.ControlLightLight;
            this.DGVZ.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DGVZ.Location = new System.Drawing.Point(323, 54);
            this.DGVZ.Margin = new System.Windows.Forms.Padding(6);
            this.DGVZ.Name = "DGVZ";
            this.DGVZ.RowHeadersWidth = 51;
            this.DGVZ.Size = new System.Drawing.Size(1058, 433);
            this.DGVZ.TabIndex = 0;
            // 
            // logz
            // 
            this.logz.AutoSize = true;
            this.logz.BackColor = System.Drawing.Color.Transparent;
            this.logz.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.logz.Location = new System.Drawing.Point(249, 64);
            this.logz.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.logz.Name = "logz";
            this.logz.Size = new System.Drawing.Size(77, 25);
            this.logz.TabIndex = 1;
            this.logz.Text = "Логин:";
            this.logz.Click += new System.EventHandler(this.logz_Click);
            // 
            // Who
            // 
            this.Who.AutoSize = true;
            this.Who.BackColor = System.Drawing.Color.Transparent;
            this.Who.Font = new System.Drawing.Font("Microsoft YaHei", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Who.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Who.Location = new System.Drawing.Point(554, 510);
            this.Who.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Who.Name = "Who";
            this.Who.Size = new System.Drawing.Size(203, 36);
            this.Who.TabIndex = 2;
            this.Who.Text = "Исполнитель";
            this.Who.Click += new System.EventHandler(this.Who_Click);
            // 
            // Rait
            // 
            this.Rait.AutoSize = true;
            this.Rait.BackColor = System.Drawing.Color.Transparent;
            this.Rait.Font = new System.Drawing.Font("Microsoft YaHei", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.Rait.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.Rait.Location = new System.Drawing.Point(1142, 510);
            this.Rait.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.Rait.Name = "Rait";
            this.Rait.Size = new System.Drawing.Size(319, 36);
            this.Rait.TabIndex = 3;
            this.Rait.Text = "Рейтинг исполнителя";
            this.Rait.Click += new System.EventHandler(this.Rait_Click);
            // 
            // TakeInfo
            // 
            this.TakeInfo.BackColor = System.Drawing.SystemColors.ButtonHighlight;
            this.TakeInfo.Font = new System.Drawing.Font("Microsoft YaHei", 16.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.TakeInfo.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.TakeInfo.Location = new System.Drawing.Point(544, 611);
            this.TakeInfo.Margin = new System.Windows.Forms.Padding(6);
            this.TakeInfo.Name = "TakeInfo";
            this.TakeInfo.Size = new System.Drawing.Size(620, 166);
            this.TakeInfo.TabIndex = 4;
            this.TakeInfo.Text = "Посмотреть";
            this.TakeInfo.UseVisualStyleBackColor = false;
            this.TakeInfo.Click += new System.EventHandler(this.TakeInfo_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(257, 510);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(267, 36);
            this.label1.TabIndex = 5;
            this.label1.Text = "Имя исполнителя";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(781, 510);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(319, 36);
            this.label2.TabIndex = 6;
            this.label2.Text = "Рейтинг исполнителя";
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.Back});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(1600, 44);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // Back
            // 
            this.Back.Name = "Back";
            this.Back.Size = new System.Drawing.Size(215, 36);
            this.Back.Text = "Вернуться назад";
            this.Back.Click += new System.EventHandler(this.Back_Click);
            // 
            // ClientOrders
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.BackgroundImage = global::Платформа_для_фриланса.Properties.Resources._00c67e7bb0f085a29f4afe07a91f5fd4;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1600, 865);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TakeInfo);
            this.Controls.Add(this.Rait);
            this.Controls.Add(this.Who);
            this.Controls.Add(this.logz);
            this.Controls.Add(this.DGVZ);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "ClientOrders";
            this.Text = "ЗаказыКлиентов";
            this.Load += new System.EventHandler(this.ЗаказыКлиентов_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DGVZ)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView DGVZ;
        private System.Windows.Forms.Label logz;
        private System.Windows.Forms.Label Who;
        private System.Windows.Forms.Label Rait;
        private System.Windows.Forms.Button TakeInfo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem Back;
    }
}