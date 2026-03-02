namespace Pinca_IT201NS_Lesson4Activity
{
    partial class Activity5_PrintFrm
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
            this.priDisplayListbox = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // priDisplayListbox
            // 
            this.priDisplayListbox.Font = new System.Drawing.Font("Lucida Console", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.priDisplayListbox.FormattingEnabled = true;
            this.priDisplayListbox.ItemHeight = 15;
            this.priDisplayListbox.Location = new System.Drawing.Point(12, 9);
            this.priDisplayListbox.Name = "priDisplayListbox";
            this.priDisplayListbox.Size = new System.Drawing.Size(569, 589);
            this.priDisplayListbox.TabIndex = 0;
            // 
            // Activity5_PrintFrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(592, 609);
            this.Controls.Add(this.priDisplayListbox);
            this.Name = "Activity5_PrintFrm";
            this.Text = "Activity5_PrintFrm";
            this.ResumeLayout(false);

        }

        #endregion

        public System.Windows.Forms.ListBox priDisplayListbox;
    }
}