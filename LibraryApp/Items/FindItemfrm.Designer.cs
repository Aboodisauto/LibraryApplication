namespace LibraryApp.Items
{
    partial class FindItemfrm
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
            this.crtlFindItem1 = new LibraryApp.Items.crtlFindItem();
            this.SuspendLayout();
            // 
            // crtlFindItem1
            // 
            this.crtlFindItem1.Location = new System.Drawing.Point(12, 12);
            this.crtlFindItem1.Name = "crtlFindItem1";
            this.crtlFindItem1.Size = new System.Drawing.Size(558, 389);
            this.crtlFindItem1.TabIndex = 0;
            // 
            // FindItemfrm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(596, 420);
            this.Controls.Add(this.crtlFindItem1);
            this.Name = "FindItemfrm";
            this.Text = "FindItemfrm";
            this.ResumeLayout(false);

        }

        #endregion

        private crtlFindItem crtlFindItem1;
    }
}