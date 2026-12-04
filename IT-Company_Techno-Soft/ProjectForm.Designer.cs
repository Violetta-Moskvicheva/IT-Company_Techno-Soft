namespace IT_Company_Techno_Soft
{
    partial class ProjectForm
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
            plTop = new Panel();
            label1 = new Label();
            flpProjects = new FlowLayoutPanel();
            plTop.SuspendLayout();
            SuspendLayout();
            // 
            // plTop
            // 
            plTop.BackColor = Color.FromArgb(244, 238, 255);
            plTop.Controls.Add(label1);
            plTop.Dock = DockStyle.Top;
            plTop.Location = new Point(0, 0);
            plTop.Name = "plTop";
            plTop.Size = new Size(800, 61);
            plTop.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(337, 26);
            label1.Name = "label1";
            label1.Size = new Size(38, 15);
            label1.TabIndex = 0;
            label1.Text = "label1";
            // 
            // flpProjects
            // 
            flpProjects.BackColor = Color.White;
            flpProjects.Dock = DockStyle.Fill;
            flpProjects.Location = new Point(0, 61);
            flpProjects.Name = "flpProjects";
            flpProjects.Size = new Size(800, 389);
            flpProjects.TabIndex = 1;
            // 
            // ProjectForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(flpProjects);
            Controls.Add(plTop);
            Name = "ProjectForm";
            Text = "ProjectForm";
            plTop.ResumeLayout(false);
            plTop.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel plTop;
        private Label label1;
        private FlowLayoutPanel flpProjects;
    }
}