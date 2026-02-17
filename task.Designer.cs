namespace RealTaskManager
{
    partial class task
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Finished = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // Finished
            // 
            this.Finished.BackColor = System.Drawing.Color.ForestGreen;
            this.Finished.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.Finished.FlatAppearance.BorderSize = 5;
            this.Finished.Location = new System.Drawing.Point(247, 6);
            this.Finished.Name = "Finished";
            this.Finished.Size = new System.Drawing.Size(54, 44);
            this.Finished.TabIndex = 0;
            this.Finished.Text = "Finished";
            this.Finished.UseVisualStyleBackColor = false;
            this.Finished.Click += new System.EventHandler(this.Finished_Click);
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(24, 2);
            this.label1.MaximumSize = new System.Drawing.Size(200, 50);
            this.label1.MinimumSize = new System.Drawing.Size(200, 50);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(200, 50);
            this.label1.TabIndex = 2;
            this.label1.Text = "Label";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // task
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ButtonShadow;
            this.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Controls.Add(this.label1);
            this.Controls.Add(this.Finished);
            this.Name = "task";
            this.Size = new System.Drawing.Size(304, 58);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button Finished;
        private System.Windows.Forms.Label label1;
    }
}
