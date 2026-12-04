namespace IT_Company_Techno_Soft
{
    partial class ProjectCard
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
            lbName = new Label();
            lbStatus = new Label();
            lbManager = new Label();
            lbStartDate = new Label();
            pbProject = new PictureBox();
            plProject = new Panel();
            lbDeadline = new Label();
            lbTasks = new Label();
            ((System.ComponentModel.ISupportInitialize)pbProject).BeginInit();
            plProject.SuspendLayout();
            SuspendLayout();
            // 
            // lbName
            // 
            lbName.AutoSize = true;
            lbName.Location = new Point(161, 39);
            lbName.Name = "lbName";
            lbName.Size = new Size(136, 14);
            lbName.TabIndex = 0;
            lbName.Text = "Наименование проекта";
            // 
            // lbStatus
            // 
            lbStatus.AutoSize = true;
            lbStatus.Location = new Point(161, 62);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(46, 14);
            lbStatus.TabIndex = 1;
            lbStatus.Text = "Статус: ";
            // 
            // lbManager
            // 
            lbManager.AutoSize = true;
            lbManager.Location = new Point(161, 85);
            lbManager.Name = "lbManager";
            lbManager.Size = new Size(66, 14);
            lbManager.TabIndex = 2;
            lbManager.Text = "Менеджер";
            // 
            // lbStartDate
            // 
            lbStartDate.AutoSize = true;
            lbStartDate.Location = new Point(161, 108);
            lbStartDate.Name = "lbStartDate";
            lbStartDate.Size = new Size(82, 14);
            lbStartDate.TabIndex = 3;
            lbStartDate.Text = "Дата начала: ";
            // 
            // pbProject
            // 
            pbProject.Dock = DockStyle.Left;
            pbProject.Location = new Point(0, 0);
            pbProject.Name = "pbProject";
            pbProject.Size = new Size(144, 150);
            pbProject.TabIndex = 4;
            pbProject.TabStop = false;
            // 
            // plProject
            // 
            plProject.Controls.Add(lbTasks);
            plProject.Controls.Add(lbDeadline);
            plProject.Dock = DockStyle.Right;
            plProject.Location = new Point(546, 0);
            plProject.Name = "plProject";
            plProject.Size = new Size(144, 150);
            plProject.TabIndex = 5;
            // 
            // lbDeadline
            // 
            lbDeadline.AutoSize = true;
            lbDeadline.Location = new Point(11, 39);
            lbDeadline.Name = "lbDeadline";
            lbDeadline.Size = new Size(76, 42);
            lbDeadline.TabIndex = 0;
            lbDeadline.Text = "Дней до \r\nближайшего \r\nдедлайна: \r\n";
            // 
            // lbTasks
            // 
            lbTasks.AutoSize = true;
            lbTasks.Location = new Point(11, 108);
            lbTasks.Name = "lbTasks";
            lbTasks.Size = new Size(43, 14);
            lbTasks.TabIndex = 1;
            lbTasks.Text = "Задач:";
            // 
            // ProjectCard
            // 
            BackColor = Color.White;
            Controls.Add(plProject);
            Controls.Add(pbProject);
            Controls.Add(lbStartDate);
            Controls.Add(lbManager);
            Controls.Add(lbStatus);
            Controls.Add(lbName);
            Font = new Font("Calibri", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Name = "ProjectCard";
            Size = new Size(690, 150);
            ((System.ComponentModel.ISupportInitialize)pbProject).EndInit();
            plProject.ResumeLayout(false);
            plProject.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label lbName;
        private Label lbStatus;
        private Label lbManager;
        private Label lbStartDate;
        private PictureBox pbProject;
        private Panel plProject;
        private Label lbDeadline;
        private Label lbTasks;
    }
}
