namespace DLL_Main
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            lstbxsequences = new ListBox();
            button1 = new Button();
            dagdsteps = new DataGridView();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            btnconvert = new Button();
            BtnBrowse = new Button();
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            browseDDLToolStripMenuItem = new ToolStripMenuItem();
            browseSequenceToolStripMenuItem = new ToolStripMenuItem();
            viewNamespaceToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            helpToolStripMenuItem = new ToolStripMenuItem();
            lstbxnamespace = new ListBox();
            Toppanel = new Panel();
            btnrestart = new Button();
            btndependency = new Button();
            btnpara = new Button();
            btnviewnamespace = new Button();
            splitContainer2 = new SplitContainer();
            txtpath = new TextBox();
            splitContainer1 = new SplitContainer();
            TxtLoadpath = new TextBox();
            lblnamespace = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            tableLayoutPanel4 = new TableLayoutPanel();
            lblsteps = new Label();
            lblstep = new Label();
            overallpanel = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            ckbxslctall = new CheckBox();
            tableLayoutPanel2 = new TableLayoutPanel();
            dagdvwmethods = new DataGridView();
            dagdparam = new DataGridView();
            Parameter = new DataGridViewTextBoxColumn();
            DataType = new DataGridViewTextBoxColumn();
            Value = new DataGridViewTextBoxColumn();
            Simplepanelclassnamespace = new Panel();
            ckdltclasses = new CheckedListBox();
            Simplepanellabelclsnamespace = new Panel();
            lblclasses = new Label();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripProgressBar1 = new ToolStripProgressBar();
            tableLayoutPanel5 = new TableLayoutPanel();
            tableLayoutPanel6 = new TableLayoutPanel();
            label1 = new Label();
            label2 = new Label();
            ((System.ComponentModel.ISupportInitialize)dagdsteps).BeginInit();
            menuStrip1.SuspendLayout();
            Toppanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            overallpanel.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dagdvwmethods).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dagdparam).BeginInit();
            Simplepanelclassnamespace.SuspendLayout();
            Simplepanellabelclsnamespace.SuspendLayout();
            statusStrip1.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            tableLayoutPanel6.SuspendLayout();
            SuspendLayout();
            // 
            // lstbxsequences
            // 
            resources.ApplyResources(lstbxsequences, "lstbxsequences");
            lstbxsequences.FormattingEnabled = true;
            lstbxsequences.Name = "lstbxsequences";
            lstbxsequences.SelectedIndexChanged += lstbxsequences_SelectedIndexChanged_1;
            // 
            // button1
            // 
            button1.BackColor = Color.Silver;
            resources.ApplyResources(button1, "button1");
            button1.Name = "button1";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click_1;
            // 
            // dagdsteps
            // 
            dagdsteps.BackgroundColor = SystemColors.ControlLightLight;
            dagdsteps.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            resources.ApplyResources(dagdsteps, "dagdsteps");
            dagdsteps.Name = "dagdsteps";
            // 
            // btnconvert
            // 
            resources.ApplyResources(btnconvert, "btnconvert");
            btnconvert.BackColor = Color.Silver;
            btnconvert.Image = Properties.Resources.icons8_export_26;
            btnconvert.Name = "btnconvert";
            btnconvert.UseVisualStyleBackColor = false;
            btnconvert.Click += btnconvert_Click_1;
            // 
            // BtnBrowse
            // 
            BtnBrowse.BackColor = Color.Silver;
            resources.ApplyResources(BtnBrowse, "BtnBrowse");
            BtnBrowse.Name = "BtnBrowse";
            BtnBrowse.UseVisualStyleBackColor = false;
            BtnBrowse.Click += BtnBrowse_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, helpToolStripMenuItem });
            resources.ApplyResources(menuStrip1, "menuStrip1");
            menuStrip1.Name = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { browseDDLToolStripMenuItem, browseSequenceToolStripMenuItem, viewNamespaceToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            resources.ApplyResources(fileToolStripMenuItem, "fileToolStripMenuItem");
            // 
            // browseDDLToolStripMenuItem
            // 
            browseDDLToolStripMenuItem.Name = "browseDDLToolStripMenuItem";
            resources.ApplyResources(browseDDLToolStripMenuItem, "browseDDLToolStripMenuItem");
            browseDDLToolStripMenuItem.Click += browseDDLToolStripMenuItem_Click;
            // 
            // browseSequenceToolStripMenuItem
            // 
            browseSequenceToolStripMenuItem.Name = "browseSequenceToolStripMenuItem";
            resources.ApplyResources(browseSequenceToolStripMenuItem, "browseSequenceToolStripMenuItem");
            browseSequenceToolStripMenuItem.Click += browseSequenceToolStripMenuItem_Click;
            // 
            // viewNamespaceToolStripMenuItem
            // 
            viewNamespaceToolStripMenuItem.Name = "viewNamespaceToolStripMenuItem";
            resources.ApplyResources(viewNamespaceToolStripMenuItem, "viewNamespaceToolStripMenuItem");
            viewNamespaceToolStripMenuItem.Click += viewNamespaceToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            resources.ApplyResources(exitToolStripMenuItem, "exitToolStripMenuItem");
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // helpToolStripMenuItem
            // 
            helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            resources.ApplyResources(helpToolStripMenuItem, "helpToolStripMenuItem");
            // 
            // lstbxnamespace
            // 
            resources.ApplyResources(lstbxnamespace, "lstbxnamespace");
            lstbxnamespace.FormattingEnabled = true;
            lstbxnamespace.Name = "lstbxnamespace";
            // 
            // Toppanel
            // 
            Toppanel.BackColor = Color.AliceBlue;
            Toppanel.Controls.Add(btnrestart);
            Toppanel.Controls.Add(btndependency);
            Toppanel.Controls.Add(btnpara);
            Toppanel.Controls.Add(btnviewnamespace);
            Toppanel.Controls.Add(splitContainer2);
            Toppanel.Controls.Add(splitContainer1);
            resources.ApplyResources(Toppanel, "Toppanel");
            Toppanel.ForeColor = SystemColors.Desktop;
            Toppanel.Name = "Toppanel";
            // 
            // btnrestart
            // 
            btnrestart.Image = Properties.Resources.icons8_restart_24;
            resources.ApplyResources(btnrestart, "btnrestart");
            btnrestart.Name = "btnrestart";
            btnrestart.UseVisualStyleBackColor = true;
            btnrestart.Click += btnrestart_Click;
            // 
            // btndependency
            // 
            resources.ApplyResources(btndependency, "btndependency");
            btndependency.Name = "btndependency";
            btndependency.UseVisualStyleBackColor = true;
            btndependency.Click += btndependency_Click;
            // 
            // btnpara
            // 
            resources.ApplyResources(btnpara, "btnpara");
            btnpara.Name = "btnpara";
            btnpara.UseVisualStyleBackColor = true;
            btnpara.Click += btnpara_Click_1;
            // 
            // btnviewnamespace
            // 
            resources.ApplyResources(btnviewnamespace, "btnviewnamespace");
            btnviewnamespace.Name = "btnviewnamespace";
            btnviewnamespace.UseVisualStyleBackColor = true;
            btnviewnamespace.Click += btnviewnamespace_Click;
            // 
            // splitContainer2
            // 
            resources.ApplyResources(splitContainer2, "splitContainer2");
            splitContainer2.Name = "splitContainer2";
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(txtpath);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(BtnBrowse);
            // 
            // txtpath
            // 
            resources.ApplyResources(txtpath, "txtpath");
            txtpath.ForeColor = Color.Silver;
            txtpath.Name = "txtpath";
            // 
            // splitContainer1
            // 
            resources.ApplyResources(splitContainer1, "splitContainer1");
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(TxtLoadpath);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(button1);
            // 
            // TxtLoadpath
            // 
            resources.ApplyResources(TxtLoadpath, "TxtLoadpath");
            TxtLoadpath.ForeColor = Color.Silver;
            TxtLoadpath.Name = "TxtLoadpath";
            // 
            // lblnamespace
            // 
            resources.ApplyResources(lblnamespace, "lblnamespace");
            lblnamespace.Name = "lblnamespace";
            // 
            // tableLayoutPanel3
            // 
            resources.ApplyResources(tableLayoutPanel3, "tableLayoutPanel3");
            tableLayoutPanel3.Controls.Add(tableLayoutPanel4, 0, 1);
            tableLayoutPanel3.Controls.Add(lstbxsequences, 1, 1);
            tableLayoutPanel3.Controls.Add(lblsteps, 0, 0);
            tableLayoutPanel3.Controls.Add(lblstep, 1, 0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            // 
            // tableLayoutPanel4
            // 
            resources.ApplyResources(tableLayoutPanel4, "tableLayoutPanel4");
            tableLayoutPanel4.Controls.Add(dagdsteps, 0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            // 
            // lblsteps
            // 
            resources.ApplyResources(lblsteps, "lblsteps");
            lblsteps.Name = "lblsteps";
            // 
            // lblstep
            // 
            resources.ApplyResources(lblstep, "lblstep");
            lblstep.Name = "lblstep";
            // 
            // overallpanel
            // 
            resources.ApplyResources(overallpanel, "overallpanel");
            overallpanel.Controls.Add(tableLayoutPanel1, 0, 0);
            overallpanel.Controls.Add(tableLayoutPanel3, 2, 0);
            overallpanel.Controls.Add(btnconvert, 1, 0);
            overallpanel.Name = "overallpanel";
            // 
            // tableLayoutPanel1
            // 
            resources.ApplyResources(tableLayoutPanel1, "tableLayoutPanel1");
            tableLayoutPanel1.Controls.Add(ckbxslctall, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel1.Controls.Add(Simplepanelclassnamespace, 0, 1);
            tableLayoutPanel1.Controls.Add(Simplepanellabelclsnamespace, 0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            // 
            // ckbxslctall
            // 
            resources.ApplyResources(ckbxslctall, "ckbxslctall");
            ckbxslctall.Name = "ckbxslctall";
            ckbxslctall.UseVisualStyleBackColor = true;
            ckbxslctall.CheckedChanged += ckbxslctall_CheckedChanged;
            // 
            // tableLayoutPanel2
            // 
            resources.ApplyResources(tableLayoutPanel2, "tableLayoutPanel2");
            tableLayoutPanel2.Controls.Add(dagdvwmethods, 0, 0);
            tableLayoutPanel2.Controls.Add(dagdparam, 0, 1);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            // 
            // dagdvwmethods
            // 
            dagdvwmethods.BackgroundColor = SystemColors.ControlLightLight;
            dagdvwmethods.BorderStyle = BorderStyle.Fixed3D;
            dagdvwmethods.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            resources.ApplyResources(dagdvwmethods, "dagdvwmethods");
            dagdvwmethods.Name = "dagdvwmethods";
            // 
            // dagdparam
            // 
            dagdparam.AllowUserToOrderColumns = true;
            dagdparam.BackgroundColor = Color.White;
            dagdparam.ClipboardCopyMode = DataGridViewClipboardCopyMode.Disable;
            resources.ApplyResources(dagdparam, "dagdparam");
            dagdparam.Columns.AddRange(new DataGridViewColumn[] { Parameter, DataType, Value });
            dagdparam.EditMode = DataGridViewEditMode.EditOnEnter;
            dagdparam.Name = "dagdparam";
            // 
            // Parameter
            // 
            resources.ApplyResources(Parameter, "Parameter");
            Parameter.Name = "Parameter";
            // 
            // DataType
            // 
            resources.ApplyResources(DataType, "DataType");
            DataType.Name = "DataType";
            // 
            // Value
            // 
            resources.ApplyResources(Value, "Value");
            Value.Name = "Value";
            // 
            // Simplepanelclassnamespace
            // 
            Simplepanelclassnamespace.Controls.Add(ckdltclasses);
            Simplepanelclassnamespace.Controls.Add(lstbxnamespace);
            resources.ApplyResources(Simplepanelclassnamespace, "Simplepanelclassnamespace");
            Simplepanelclassnamespace.Name = "Simplepanelclassnamespace";
            // 
            // ckdltclasses
            // 
            resources.ApplyResources(ckdltclasses, "ckdltclasses");
            ckdltclasses.FormattingEnabled = true;
            ckdltclasses.Name = "ckdltclasses";
            // 
            // Simplepanellabelclsnamespace
            // 
            Simplepanellabelclsnamespace.Controls.Add(lblnamespace);
            Simplepanellabelclsnamespace.Controls.Add(lblclasses);
            resources.ApplyResources(Simplepanellabelclsnamespace, "Simplepanellabelclsnamespace");
            Simplepanellabelclsnamespace.Name = "Simplepanellabelclsnamespace";
            // 
            // lblclasses
            // 
            resources.ApplyResources(lblclasses, "lblclasses");
            lblclasses.Name = "lblclasses";
            // 
            // statusStrip1
            // 
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripProgressBar1 });
            resources.ApplyResources(statusStrip1, "statusStrip1");
            statusStrip1.Name = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            resources.ApplyResources(toolStripStatusLabel1, "toolStripStatusLabel1");
            // 
            // toolStripProgressBar1
            // 
            toolStripProgressBar1.Name = "toolStripProgressBar1";
            resources.ApplyResources(toolStripProgressBar1, "toolStripProgressBar1");
            // 
            // tableLayoutPanel5
            // 
            resources.ApplyResources(tableLayoutPanel5, "tableLayoutPanel5");
            tableLayoutPanel5.Controls.Add(tableLayoutPanel6, 0, 0);
            tableLayoutPanel5.Controls.Add(overallpanel, 0, 1);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            // 
            // tableLayoutPanel6
            // 
            resources.ApplyResources(tableLayoutPanel6, "tableLayoutPanel6");
            tableLayoutPanel6.Controls.Add(label1, 0, 0);
            tableLayoutPanel6.Controls.Add(label2, 1, 0);
            tableLayoutPanel6.Name = "tableLayoutPanel6";
            // 
            // label1
            // 
            resources.ApplyResources(label1, "label1");
            label1.Name = "label1";
            // 
            // label2
            // 
            resources.ApplyResources(label2, "label2");
            label2.Name = "label2";
            // 
            // FrmMain
            // 
            resources.ApplyResources(this, "$this");
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(224, 224, 224);
            Controls.Add(tableLayoutPanel5);
            Controls.Add(statusStrip1);
            Controls.Add(Toppanel);
            Controls.Add(menuStrip1);
            Name = "FrmMain";
            SizeGripStyle = SizeGripStyle.Show;
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)dagdsteps).EndInit();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            Toppanel.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel1.PerformLayout();
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel1.PerformLayout();
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            tableLayoutPanel4.ResumeLayout(false);
            overallpanel.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dagdvwmethods).EndInit();
            ((System.ComponentModel.ISupportInitialize)dagdparam).EndInit();
            Simplepanelclassnamespace.ResumeLayout(false);
            Simplepanellabelclsnamespace.ResumeLayout(false);
            Simplepanellabelclsnamespace.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            tableLayoutPanel6.ResumeLayout(false);
            tableLayoutPanel6.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dagdsteps;
        private ListBox lstbxsequences;
        private Button button1;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private Button btnconvert;
        private Button BtnBrowse;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem browseDDLToolStripMenuItem;
        private ToolStripMenuItem browseSequenceToolStripMenuItem;
        private ToolStripMenuItem viewNamespaceToolStripMenuItem;
        private ListBox lstbxnamespace;
        private ToolStripMenuItem helpToolStripMenuItem;
        private Panel Toppanel;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
        private TextBox txtpath;
        private TextBox TxtLoadpath;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel overallpanel;
        private Label lblnamespace;
        private Label lblsteps;
        private Label lblstep;
        private CheckedListBox ckdltclasses;
        private Label lblclasses;
        private TableLayoutPanel tableLayoutPanel1;
        private CheckBox ckbxslctall;
        private TableLayoutPanel tableLayoutPanel2;
        private DataGridView dagdvwmethods;
        private DataGridView dagdparam;
        private DataGridViewTextBoxColumn Parameter;
        private DataGridViewTextBoxColumn DataType;
        private DataGridViewTextBoxColumn Value;
        private Panel Simplepanelclassnamespace;
        private Panel Simplepanellabelclsnamespace;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripProgressBar toolStripProgressBar1;
        private Button btnviewnamespace;
        private ToolStripMenuItem exitToolStripMenuItem;
        private Button btnpara;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel6;
        private Label label1;
        private Label label2;
        private Button btndependency;
        private Button btnrestart;
    }
}
