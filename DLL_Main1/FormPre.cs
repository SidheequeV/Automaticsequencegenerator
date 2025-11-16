using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.IO;
using System.Windows.Forms;
using Mono.Cecil;
using DLL_Main.DLL;
using System;
using TestStandAPIapplication;
using Microsoft.VisualBasic;
using NationalInstruments.TestStand.Interop.API;
using VariantType = Microsoft.VisualBasic.VariantType;
using System.Collections;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using ComboBox = System.Windows.Forms.ComboBox;
using Button = System.Windows.Forms.Button;
using System.Security.Cryptography;
using System.Reflection;

namespace DLL_Main
{
    public partial class FrmMain : Form
    {


        HashSet<string> addedItems = new HashSet<string>();

        private SequenceContext Seq_context = null;
        //Selected Class
        string previousclass = null;

        public FrmMain(SequenceContext sequenceContext)
        {
            InitializeComponent();
            Seq_context = sequenceContext;

        }

        public SequenceContext _SequenceContext
        {
            get { return this.Seq_context; }
        }
        public FrmMain()
        {
            InitializeComponent();


            //events
            dagdparam.CellValueChanged += dagdparam_CellValueChanged;
            dagdvwmethods.CellValueChanged += dagdvwmethods_CellValueChanged;
            this.dagdvwmethods.CellClick += dagdvwmethods_CellClick;
            lstbxnamespace.SelectedIndexChanged += lstbxnamespace_SelectedIndexChanged;
            ckdltclasses.SelectedIndexChanged += ckdltclasses_SelectedIndexChanged;

            txtpath.ReadOnly = true;
            TxtLoadpath.ReadOnly = true;


            ckbxslctall.Visible = false;
            this.AutoScaleMode = AutoScaleMode.Dpi;
            this.MinimumSize = new Size(1200, 800);

            lstbxnamespace.BackColor = Color.Silver;

            //visibility of namespace
            lstbxnamespace.Visible = false;
            //lblmethods.Visible = false;
            lblnamespace.Visible = false;
            lblnamespace.Size = ckdltclasses.Size;
            lstbxnamespace.Location = ckdltclasses.Location;
            lstbxnamespace.Size = new Size(ckdltclasses.Width + 80, ckdltclasses.Height);
            dagdparam.Visible = false;
            dagdvwmethods.Visible = false;

            txtpath.ForeColor = Color.Silver;
            TxtLoadpath.ForeColor = Color.Silver;

            txtpath.BackColor = Color.White;
            TxtLoadpath.BackColor = Color.White;
            //txtpath.Font.
        }



        //creating a message box for the sequence name
        //Can reuse this code for other purposes
        public class DropdownMessageBox : Form
        {
            private ComboBox comboBox;
            private Button okButton;
            public string SelectedValue { get; private set; }

            public DropdownMessageBox(string title, string message, string[] options)
            {
                Text = title;
                Width = 350;
                Height = 200;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                StartPosition = FormStartPosition.CenterScreen;
                MaximizeBox = false;
                MinimizeBox = false;

                Label label = new Label
                {
                    Text = message,
                    Left = 20,
                    Top = 20,
                    Width = 280
                };
                Controls.Add(label);

                comboBox = new ComboBox
                {
                    Left = 20,
                    Top = 60,
                    Width = 280,
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                comboBox.Items.AddRange(options);
                comboBox.SelectedIndex = 0;
                Controls.Add(comboBox);

                okButton = new Button
                {
                    Text = "OK",
                    Left = 120,
                    Top = 110,
                    Width = 80
                };
                okButton.Click += (sender, e) =>
                {
                    SelectedValue = comboBox.SelectedItem.ToString();
                    DialogResult = DialogResult.OK;
                    Close();
                };
                Controls.Add(okButton);
            }


            public static string Show(string title, string message, string[] options)
            {
                using (var box = new DropdownMessageBox(title, message, options))
                {
                    return box.ShowDialog() == DialogResult.OK ? box.SelectedValue : null;
                }
            }
        }


        //public static List<sequences> Datacontainer = new List<sequences>();

        //This function is created to refresh the acceptance sequence so that the latest added sequences will get added
        public static void Add_in_acceptance_teststand(string acceptance, string sequencename)
        {
            int count = 0;
            foreach (var data in Global.Datacontainer)
            {

                if (data.Name == acceptance)
                {

                    if (!data.stepss.Any(x => x.Name == sequencename + "s"))
                    {
                        count++;
                        data.stepss.Add(new Steps { Name = sequencename + "s" });
                    }

                }

            }


        }



        //Declaring the parameters
        protected static string selectedPath;
        protected Dictionary<string, string> storedParamValues = new Dictionary<string, string>();
        protected List<DllNamespace> Datacont = new List<DllNamespace>();


        //for the cell value change event
        protected bool cellvaluechanged = true;

        //Loading the DLL
        public void Loaddll()
        {
            using (OpenFileDialog folderDialog = new OpenFileDialog())
            {
                lstbxnamespace.Items.Clear();
                folderDialog.Filter = "DLL files (*.dll)|*.dll";
                folderDialog.Title = "Select a DLL file";

                if (folderDialog.ShowDialog() == DialogResult.OK)
                {
                    selectedPath = folderDialog.FileName;
                    txtpath.Text = selectedPath;

                    //tracking the container
                    DataModelFun modelobject = new DataModelFun();
                    Datacont = modelobject.Data_model(selectedPath);

                    if (!System.IO.File.Exists(selectedPath))
                    {
                        MessageBox.Show("DLL file not found.");
                        return;
                    }
                    else
                    {
                        foreach (var ns in Datacont)
                        {
                            lstbxnamespace.Items.Add(ns.Name);
                        }

                        foreach (var classe in Datacont[0].Classes)
                        {
                            ckdltclasses.Items.Add(classe.Name);

                        }

                        if (lstbxnamespace.Items.Count > 0)
                        {
                            lstbxnamespace.SelectedIndex = 0;

                        }
                    }
                }
            }
        }

        //Loading the Sequence
        public async void Loadsequence()
        {
            List<Sequence> seqList = new List<Sequence>();

            (List<Step>, List<Step>, List<Step>) stepsTuple = (new List<Step>(), new List<Step>(), new List<Step>());

            // Create a folder browser dialog
            using (OpenFileDialog folderDialog = new OpenFileDialog())
            {

                folderDialog.Filter = "Seq Files (*.seq)|*.seq";
                folderDialog.Title = "Select a Sequence file";
                // string selectedPath = folderDialog.FileName;


                if (folderDialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(folderDialog.FileName))
                {

                    TxtLoadpath.Text = folderDialog.FileName;

                    lstbxsequences.Items.Clear();
                    //clear the methods
                    dagdsteps.DataSource = null;
                    dagdsteps.Columns.Clear();
                    dagdsteps.Rows.Clear();
                    dagdsteps.Refresh();
                    // fileName = ofd.FileName;
                    //TxtSeqName.Text = Path.GetFileName(CmbSeqfile.Text);
                    //TxtLoadpath.Text = fileName;




                    Global.Datacontainer = SequenceClass.LoadSequence(Seq_context, folderDialog.FileName);


                    foreach (var data in Global.Datacontainer)
                    {
                        lstbxsequences.Items.Add((data.Name));

                    }

                    toolStripProgressBar1.Visible = false;
                    UpdateStatus("Sequence loaded succesfully");

                    //}
                }

                else
                {
                    lstbxsequences.Items.Clear();
                    //clear the methods
                    dagdvwmethods.DataSource = null;
                    dagdvwmethods.Columns.Clear();
                    dagdvwmethods.Rows.Clear();
                    dagdvwmethods.Refresh();
                    TxtLoadpath.Text = null;
                    MessageBox.Show("Sequence file not found");

                    string seqname = null;
                    DialogResult resultmes = MessageBox.Show("Do you want to go with default name?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resultmes == DialogResult.Yes && txtpath.Text != null && txtpath.Text != "Please Browse the DLL")
                    {
                        seqname = Path.GetFileNameWithoutExtension(txtpath.Text);

                    }
                    else if (resultmes == DialogResult.No)
                    {
                        string input = Interaction.InputBox("Enter your sequencefile name:", "Input Required",
                            "Default");
                        seqname = input;

                    }

                    if (seqname != null && seqname != "")
                    {
                        string path1 = Path.GetDirectoryName(txtpath.Text);

                        if (File.Exists(path1 + "\\" + seqname + ".seq"))
                        {
                            MessageBox.Show("Sequence File is already present in the directory " + path1 + " Please Load from the Directory");
                            toolStripProgressBar1.Visible = false;
                            UpdateStatus("Sequence not loaded");


                        }
                        else
                        {
                            SequenceFileClass.CreateSeqFile(path1, seqname + ".seq");
                            TxtLoadpath.Text = path1 + "\\" + seqname + ".seq";
                            toolStripProgressBar1.Visible = false;
                            UpdateStatus("Empty Sequence file created succesfully");

                        }


                        return;
                    }

                    toolStripProgressBar1.Visible = false;
                    UpdateStatus("Sequence not loaded");

                    if (txtpath.Text == "Please Browse the DLL" || txtpath.Text == "" || txtpath.Text == null)
                    {
                        MessageBox.Show("DLL is not loaded");

                    }


                }



            }
        }



        private void ckdltclasses_SelectedIndexChanged(object sender, EventArgs e)
        {


            if (ckdltclasses.SelectedItem != null)
            {



                //clearing the methods and parameters box

                dagdvwmethods.DataSource = null;
                dagdvwmethods.Columns.Clear();
                dagdvwmethods.Rows.Clear();
                dagdvwmethods.Refresh();

                dagdparam.DataSource = null;
                dagdparam.Columns.Clear();
                dagdparam.Rows.Clear();
                dagdparam.Refresh();

                dagdvwmethods.Visible = true;
                ckbxslctall.Visible = true;

                dagdvwmethods.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                //lblmethods.Visible = true;
                //removing the row index
                dagdvwmethods.RowHeadersVisible = false;
                //removing the addition of extra row
                dagdvwmethods.AllowUserToAddRows = false;
                //autosizing
                //dagdvwmethods.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                // dagdvwmethods.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //colour matching
                //  dagdvwmethods.BackgroundColor = this.BackColor;
                // dagdvwmethods.BorderStyle = BorderStyle.None;

                //Keeping track f the ckd list class 
                previousclass = ckdltclasses.SelectedItem.ToString();
                string selectedItem = ckdltclasses.SelectedItem.ToString();
                string selectedItem1 = lstbxnamespace.SelectedItem.ToString();
                //string stype = "";

                foreach (var ns in Datacont)
                {
                    if (ns.Name == selectedItem1)
                    {
                        foreach (var cls in ns.Classes)
                        {
                            if (cls.Name == selectedItem)
                            {


                                DataGridViewCheckBoxColumn checkboxColumn = new DataGridViewCheckBoxColumn();
                                checkboxColumn.HeaderText = "Select";
                                checkboxColumn.Name = "chkSelect";
                                checkboxColumn.Width = 50;
                                checkboxColumn.TrueValue = true;
                                checkboxColumn.FalseValue = false;
                                dagdvwmethods.Columns.Insert(0, checkboxColumn);

                                dagdvwmethods.Columns.Add("Methods", "Methods");

                                var actionColumn = new DataGridViewComboBoxColumn() { HeaderText = "Step Type" };
                                actionColumn.Items.AddRange("Action", "PassFailTestWithNameChange", "MultipleNumericLimitTestWithNameChange", "DigitalTest", "DigitalTestWithNameChange", "NumericLimitTestWithNameChange", "NumericLimitTestWithSoftLimitsNameChange", "NumericLimitTestWithSoftLimits", "NumericLimitTestWithUnits", "NumericLimitTestWithUnitsNameChange", "MultipleNumericLimitTestWithNameChange", "MultipleNumericLimitTestWithSoftlimits", "MultipleNumericLimitTestWithSoftlimitsWithNameChange", "MultipleNumericLimitTestManual");  // example actions
                                dagdvwmethods.Columns.Add(actionColumn);
                                dagdvwmethods.Columns["Methods"].ReadOnly = true;


                                dagdvwmethods.Columns[0].FillWeight = 8;  // small column
                                dagdvwmethods.Columns[1].FillWeight = 26;  // medium
                                dagdvwmethods.Columns[2].FillWeight = 66;



                                foreach (var method in cls.Methods)
                                {
                                    string stype = Global.Findtesttype(txtpath.Text, method.Name, selectedItem, selectedItem1);

                                    if (method.Name == "Initialize" || method.Name == "Dispose" || method.Name == "Release")
                                        dagdvwmethods.Rows.Add(null, method.DupName, "Action");
                                    else if (stype == "sorry")
                                        dagdvwmethods.Rows.Add(null, method.DupName, "Action");
                                    else
                                        dagdvwmethods.Rows.Add(null, method.DupName, stype);

                                }
                            }
                        }
                    }
                }

            }
        }

        private void dagdparam_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {

            if (cellvaluechanged)
            {
                // e.RowIndex and e.ColumnIndex tell you which cell was edited
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
                {

                    var changedCell = dagdparam.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    var changedCells = dagdparam.Rows[e.RowIndex].Cells[0];
                    string changedCellss = changedCells.Value?.ToString() ?? "";
                    string newValue = changedCell.Value?.ToString() ?? "";
                    string methodName = null;


                    //Need the values to store the value

                    int currentRowIndex = dagdvwmethods.CurrentCell.RowIndex;
                    int currentColumnIndex = 1;

                    object cellValue = dagdvwmethods.Rows[currentRowIndex].Cells[currentColumnIndex].Value;
                    methodName = cellValue?.ToString()?.Trim();


                    int count = 0;

                    string parameterName = changedCellss;
                    string classname = ckdltclasses.SelectedItem.ToString().Trim();
                    string namespacename = lstbxnamespace.SelectedItem.ToString().Trim();



                    foreach (var ns in Datacont)
                    {
                        if (ns.Name == namespacename)
                        {
                            foreach (var cls in ns.Classes)
                            {
                                if (cls.Name == classname)
                                {

                                    foreach (var method in cls.Methods)
                                    {
                                        if (count == currentRowIndex)
                                        {

                                            if (method.Name == methodName)
                                            {
                                                int flag = 0;


                                                foreach (var param in method.Parameters)
                                                {
                                                    if (param.Name == parameterName)
                                                    {
                                                        param.Value = newValue;
                                                        flag++;
                                                    }
                                                }

                                                if (flag == 0)
                                                {
                                                    int lastRowIndex = dagdparam.Rows.Count - 1;
                                                    var lastRow = dagdparam.Rows[lastRowIndex];
                                                    int lastColIndex = lastRow.Cells.Count - 1;
                                                    string lastCellValue = lastRow.Cells[lastColIndex].Value?.ToString();


                                                    string value = "hello";
                                                    if (lastRowIndex >= 0) // still valid row exists
                                                    {
                                                        value = dagdparam.Rows[lastRowIndex].Cells[0].Value?.ToString();
                                                    }

                                                    if (string.Equals(value, "Return", StringComparison.OrdinalIgnoreCase))
                                                    {
                                                        method.method_val = lastCellValue;
                                                    }


                                                    flag = 0;
                                                }



                                                break;
                                            }
                                        }
                                        else
                                        {
                                            count++;
                                        }
                                    }
                                }
                            }
                        }
                    }


                }
            }
        }


        private void lstbxnamespace_SelectedIndexChanged(object sender, EventArgs e)

        {
            if (lstbxnamespace.SelectedItem != null)
            {
                ckdltclasses.Items.Clear();

                //clear the methods
                dagdvwmethods.DataSource = null;
                dagdvwmethods.Columns.Clear();
                dagdvwmethods.Rows.Clear();
                dagdvwmethods.Refresh();


                dagdparam.DataSource = null;
                dagdparam.Columns.Clear();
                dagdparam.Rows.Clear();
                dagdparam.Refresh();

                lstbxnamespace.Visible = false;
                lblnamespace.Visible = false;

                ckdltclasses.Visible = true;
                lblclasses.Visible = true;

                string selectedItem = lstbxnamespace.SelectedItem.ToString();

                foreach (var ns in Datacont)
                {
                    if (selectedItem == ns.Name)
                    {
                        foreach (var cls in ns.Classes)
                        {

                            ckdltclasses.Items.Add(cls.Name);
                        }
                    }
                }
            }
        }


        private void dagdvwmethods_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {


                int selectedRowIndex = e.RowIndex;
                // Access the clicked cell
                var cell =
                    dagdvwmethods.Rows[selectedRowIndex].Cells[1];

                //value of the cell
                string valueStr = cell.Value?.ToString()?.Trim();

                dagdparam.DataSource = null;
                dagdparam.Columns.Clear();
                dagdparam.Rows.Clear();
                dagdparam.Refresh();


                dagdparam.Visible = true;

                //removing the row index
                dagdparam.RowHeadersVisible = false;
                //removing the addition of extra row
                dagdparam.AllowUserToAddRows = false;
                //autosizing
                //dagdparam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
                // dagdparam.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
                //colour matching
                dagdparam.BackgroundColor = this.BackColor;
                dagdparam.BorderStyle = BorderStyle.None;

                dagdparam.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;



                //Namespace
                string selectedItem = lstbxnamespace.SelectedItem.ToString();
                selectedItem = selectedItem.Trim();

                //class
                string selectedItem1 = ckdltclasses.SelectedItem.ToString();
                selectedItem1 = selectedItem1.Trim();

                //Method
                int selectedindex = selectedRowIndex;
                int counts = 0;

                foreach (var ns in Datacont)
                {

                    if (selectedItem == ns.Name)
                    {
                        foreach (var cls in ns.Classes)
                        {
                            if (selectedItem1 == cls.Name)
                            {
                                foreach (var method in cls.Methods)
                                {

                                    if (counts == selectedindex)
                                    {

                                        if (valueStr == method.Name)
                                        {

                                            dagdparam.Columns.Add("Parameter", "Parameter");
                                            dagdparam.Columns.Add("Datatype", "Datatype");
                                            dagdparam.Columns.Add("Value", "Value");
                                            dagdparam.Columns["Parameter"].ReadOnly = true;
                                            dagdparam.Columns["Datatype"].ReadOnly = true;
                                            dagdparam.Columns[0].FillWeight = 33;
                                            dagdparam.Columns[1].FillWeight = 33;
                                            dagdparam.Columns[2].FillWeight = 34;

                                            foreach (var param in method.Parameters)
                                            {


                                                dagdparam.Rows.Add(param.Name, param.Type);
                                            }

                                            dagdparam.Rows.Add("Return", method.method_ret);

                                            break;
                                        }
                                    }
                                    else

                                    {
                                        counts++;

                                    }

                                }


                            }

                        }


                    }
                }






                //checking the stored values
                //handling the same methods in the class with different parameter

                foreach (var ns in Datacont)
                {
                    if (selectedItem == ns.Name)
                    {
                        foreach (var cls in ns.Classes)
                        {
                            if (cls.Name == selectedItem1)
                            {
                                counts = 0;
                                foreach (var method in cls.Methods)
                                {


                                    //handling the same methods in the class
                                    if (counts == selectedindex)
                                    {

                                        if (method.Name == valueStr)
                                        {

                                            int count = 0;
                                            foreach (var param in method.Parameters)
                                            {

                                                cellvaluechanged = false;

                                                if (param.Value != null)
                                                {

                                                    dagdparam.Rows[count].Cells[2].Value = param.Value;
                                                    count++;
                                                    cellvaluechanged = false;
                                                    continue;

                                                }

                                                count++;
                                            }

                                            --count;
                                            if (dagdparam.Rows.Count > count)
                                            {
                                                dagdparam.Rows[++count].Cells[2].Value = method.method_val;
                                            }


                                            cellvaluechanged = true;
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        counts++;
                                    }
                                }
                            }
                        }
                    }
                }



            }
        }


        private void dagdvwmethods_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure it's not a header cell
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                // Check if the change is in your specific ComboBox column
                //if (e.ColumnIndex == 1)
                // {

                //Namespace
                string selectedItem = lstbxnamespace.SelectedItem.ToString();
                selectedItem = selectedItem.Trim();

                //class
                string selectedItem1 = ckdltclasses.SelectedItem.ToString();
                selectedItem1 = selectedItem1.Trim();


                var newValue = dagdvwmethods.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                string steptype = newValue?.ToString();

                //method name 
                var newValues = dagdvwmethods.Rows[e.RowIndex].Cells[0].Value;
                string methodn = newValues?.ToString();

                //To check whether its selected or not
                var selected = dagdvwmethods.Rows[e.RowIndex].Cells[0].Value;
                string selectedstring = newValues?.ToString();

                int selectedindex = e.RowIndex;


                //here will feed the action Item value
                foreach (var ns in Datacont)
                {
                    if (selectedItem == ns.Name)
                    {
                        foreach (var cls in ns.Classes)
                        {
                            if (cls.Name == selectedItem1)
                            {
                                int counts = 0;
                                foreach (var method in cls.Methods)
                                {


                                    //handling the same methods in the class
                                    if (counts == selectedindex)
                                    {

                                        if (method.Name == methodn)
                                        {

                                            method.Methodsteptype = steptype;
                                            return;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }

            }
            //}
        }

        private void ckbxslctall_CheckedChanged(object sender, EventArgs e)
        {
            bool checkstatus = ckbxslctall.Checked;

            dagdvwmethods.EndEdit();

            foreach (DataGridViewRow row in dagdvwmethods.Rows)
            {
                if (!row.IsNewRow)
                {
                    DataGridViewCheckBoxCell chk = row.Cells["chkSelect"] as DataGridViewCheckBoxCell;
                    chk.Value = checkstatus;
                }
            }
        }


        private async void BtnBrowse_Click(object sender, EventArgs e)
        {
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee; // moving animation

            UpdateStatus("Loading Dll");
            Loaddll();
            txtpath.ForeColor = Color.Black;
            toolStripProgressBar1.Visible = false;

            UpdateStatus("Dll loaded succesfully");
        }




        //Adding code for browse DDL
        private async void browseDDLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee; // moving animation

            UpdateStatus("Loading Dll");
            Loaddll();
            toolStripProgressBar1.Visible = false;

            UpdateStatus("Dll loaded succesfully");
        }

        private void browseSequenceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Continuous; // moving animation

            UpdateStatus("Loading Sequence");
            Loadsequence();
        }

        private void viewNamespaceToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (lstbxnamespace.Visible)
            {
                lstbxnamespace.Visible = false;
                ckdltclasses.Visible = true;
                ckdltclasses.BringToFront(); // Ensure it's above
                lblclasses.Visible = true;
                lblnamespace.Visible = false;
            }
            else
            {
                ckdltclasses.Visible = false;
                lstbxnamespace.Visible = true;
                lstbxnamespace.BringToFront();
                lblclasses.Visible = false;
                lblnamespace.Visible = true;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            toolStripProgressBar1.Visible = true;
            toolStripProgressBar1.Style = ProgressBarStyle.Marquee; // moving animation

            UpdateStatus("Loading Sequence");
            Loadsequence();
            TxtLoadpath.ForeColor = Color.Black;
        }

        private void lstbxsequences_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            if (lstbxsequences.SelectedItem != null)
            {
                //clear the methods
                dagdsteps.DataSource = null;
                dagdsteps.Columns.Clear();
                dagdsteps.Rows.Clear();
                dagdsteps.Refresh();


                dagdsteps.Visible = true;

                dagdsteps.RowHeadersVisible = false;
                //removing the addition of extra row
                dagdsteps.AllowUserToAddRows = false;
                dagdsteps.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;


                string selectedItem = lstbxsequences.SelectedItem.ToString();

                //Adding coloumn
                dagdsteps.Columns.Add("Para no.", "Para no.");
                dagdsteps.Columns.Add("Steps", "Steps");

                dagdsteps.Columns[0].FillWeight = 10;  // small column
                dagdsteps.Columns[1].FillWeight = 90;  // medium
                //making step read only
                dagdsteps.Columns["Steps"].ReadOnly = true;

                //Only need to add para for main
                //List showing the keywords where need to remove Initialize and cleanup for paragraph numbering
                var skipItems = new List<string>
                {
                    "Initialize",
                    "Release",
                    "Dispose",
                    "Check for Run-time Errors",
                    "Check for Run-time Error"
                };


                foreach (var ns in Global.Datacontainer)
                {
                    int stepno = 1;
                    if (selectedItem == ns.Name)
                    {

                        ns.stepss.Reverse();

                        foreach (var cls in ns.stepss)
                        {

                            if (!skipItems.Any(x => x.Equals(cls.Name, StringComparison.OrdinalIgnoreCase)))
                            {

                                dagdsteps.Rows.Add(stepno, cls.DupName);
                                stepno++;
                            }
                            else
                            {
                                dagdsteps.Rows.Add(null, cls.Name);
                            }
                        }



                    }
                }
            }
        }



        private void UpdateStatus(string message)
        {
            toolStripStatusLabel1.Text = message;
            statusStrip1.Refresh(); // immediately updates UI
        }

        private void btnviewnamespace_Click(object sender, EventArgs e)
        {
            if (lstbxnamespace.Visible)
            {
                lstbxnamespace.Visible = false;
                ckdltclasses.Visible = true;
                ckdltclasses.BringToFront(); // Ensure it's above
                lblclasses.Visible = true;
                lblnamespace.Visible = false;
            }
            else
            {
                ckdltclasses.Visible = false;
                lstbxnamespace.Visible = true;
                lstbxnamespace.BringToFront();
                lblclasses.Visible = false;
                lblnamespace.Visible = true;
            }
        }

        private void btnconvert_Click_1(object sender, EventArgs e)
        {

            if ((TxtLoadpath.Text != "Please Browse the Sequence File") && (ckdltclasses.SelectedItem != null))
            {

                string sequences = ckdltclasses.SelectedItem.ToString();
                string names = lstbxnamespace.SelectedItem.ToString();

                var ObjSequence = new sequences();
                ObjSequence.Name = sequences;

                DialogResult result = DialogResult.None;
                bool flag = false;
                //check there is existing sequences
                foreach (var sequenceName in Global.Datacontainer)
                {
                    if (sequenceName.Name == sequences)
                    {

                        result = MessageBox.Show(
                            "Do you want to add this new sequence?",
                            "Replace the existing Sequence",
                            MessageBoxButtons.OKCancel,
                            MessageBoxIcon.Question
                        );
                        if (result == DialogResult.OK)
                        {
                            //Datacontainer.Remove(ObjSequence);
                            foreach (var test in Global.Datacontainer)
                            {
                                if (test.Name == sequenceName.Name)
                                {
                                    Global.Datacontainer.Remove(test);
                                    break;
                                }
                            }


                            StepClass.DeleteSequence(sequences, TxtLoadpath.Text);


                            //remove the deleted from the user view
                            lstbxsequences.Items.Clear();
                            //clear the methods
                            dagdsteps.DataSource = null;
                            dagdsteps.Columns.Clear();
                            dagdsteps.Rows.Clear();
                            dagdsteps.Refresh();

                            //foreach (var data in Datacontainer)
                            //{

                            //    lstbxsequences.Items.Add((data.Name));

                            //}



                            flag = true;
                            break;
                        }
                        else if (result == DialogResult.Cancel)
                        {
                            return;
                        }

                    }
                }


                //Adding the new steps and sequence in this part of code
                foreach (DataGridViewRow row in dagdvwmethods.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells[0].Value ?? false);

                        if (isChecked)
                        {
                            var someValue = row.Cells[1].Value?.ToString();


                            //string stepsss = stepss.ToString();

                            var ObjSteps = new Steps();
                            ObjSteps.Name = someValue;


                            //need to navigate through the container to check the methods and parameters
                            foreach (var objj in Datacont)
                            {
                                if (names == objj.Name)
                                {
                                    foreach (var cls in objj.Classes)
                                    {
                                        if (sequences == cls.Name)
                                        {
                                            foreach (var metho in cls.Methods)
                                            {
                                                if (ObjSteps.Name == metho.DupName)
                                                {


                                                    string StepType = row.Cells[2].Value?.ToString();
                                                    ObjSteps.Steptype = StepType;
                                                    ObjSteps.methodreturn = metho.method_ret;
                                                    ObjSteps.methodreturnvalue = metho.method_val;
                                                    ObjSteps.Name = metho.Name;
                                                    ObjSteps.DupName = metho.DupName;



                                                    foreach (var param in metho.Parameters)
                                                    {
                                                        var par = new parameterandreturn();
                                                        par.Name = param.Name;
                                                        par.datatype = param.Type;
                                                        par.value = param.Value;


                                                        // if(par.)
                                                        ObjSteps.parameterss.Add(par);
                                                    }

                                                }
                                                //else if (ObjSteps.Name == metho.Name)
                                                //{
                                                //    string StepType = row.Cells[2].Value?.ToString();
                                                //    ObjSteps.Steptype = StepType;
                                                //    ObjSteps.methodreturn = metho.method_ret;
                                                //    ObjSteps.methodreturnvalue = metho.method_val;




                                                //    foreach (var param in metho.Parameters)
                                                //    {
                                                //        var par = new parameterandreturn();
                                                //        par.Name = param.Name;
                                                //        par.datatype = param.Type;
                                                //        par.value = param.Value;


                                                //        // if(par.)
                                                //        ObjSteps.parameterss.Add(par);
                                                //    }

                                                //}

                                            }
                                        }
                                    }

                                }
                            }


                            ObjSequence.stepss.Add(ObjSteps);

                            //To remove the duplicating of the same objects

                        }
                    }




                }




                //Need to check whatever selected item it had already given the action type
                foreach (DataGridViewRow row in dagdvwmethods.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        bool isChecked = Convert.ToBoolean(row.Cells[0].Value ?? false);

                        if (isChecked)
                        {
                            // Validate Action (ComboBox) not null/empty
                            if (row.Cells[2].Value == null)
                            {
                                MessageBox.Show($"Please select an Action for method '{row.Cells[1].Value}'.",
                                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                                return;
                            }

                        }
                    }

                }


                if (flag)
                {
                    Global.Datacontainer.RemoveAll(x => x.Name == ObjSequence.Name);
                }
                Global.Datacontainer.Add(ObjSequence);

                ObjSequence.stepss.Reverse();

                string[] choices = { "SequenceCallWithNameChange", "SequenceCallWithTimeStamp", "SequenceCallWithNameChangeTimeStamp" };
                string value = DropdownMessageBox.Show("Select Option for the Action type required in Acceptance Subsequence call", "Please choose one:", choices);
                if (value != null)
                {
                    SequenceClass.CreateSequence(Seq_context, ObjSequence, TxtLoadpath.Text, txtpath.Text, names, value);
                    //Adding in container
                    Add_in_acceptance_teststand("Acceptance Test", ObjSequence.Name);
                }
                else
                    return;



                lstbxsequences.Items.Clear();
                //clear the methods
                dagdvwmethods.DataSource = null;
                dagdvwmethods.Columns.Clear();
                dagdvwmethods.Rows.Clear();
                dagdvwmethods.Refresh();



                foreach (var data in Global.Datacontainer)
                {

                    lstbxsequences.Items.Add((data.Name));

                }





            }
            else
            {
                // Show message box and optionally do nothing else
                MessageBox.Show("Please give inputs:-  sequence file and classes", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                toolStripProgressBar1.Visible = false;
                UpdateStatus("Please upload sequence file and select the class, methods to do the Convertion");

                return;
            }

            ckbxslctall.Checked = false;


        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnpara_Click_1(object sender, EventArgs e)
        {
            if (lstbxsequences.SelectedItem != null)
            {

                string sequence_name = lstbxsequences.SelectedItem.ToString();

                // Create a dictionary to store key-value pairs
                Dictionary<string, string> methodSteps = new Dictionary<string, string>();

                // Loop through each row in DataGridView
                foreach (DataGridViewRow row in dagdsteps.Rows)
                {
                    // Skip empty rows
                    if (row.IsNewRow) continue;

                    // Get values from first two columns
                    string key = row.Cells[0].Value?.ToString();   // First column = key
                    string value = row.Cells[1].Value?.ToString(); // Second column = value

                    // Add to dictionary if key not empty
                    if (!string.IsNullOrEmpty(key))
                    {
                        // Optional: check for duplicates
                        if (!methodSteps.ContainsKey(key))
                        {
                            methodSteps.Add(key, value);
                        }
                        else
                        {
                            MessageBox.Show("Sorry same para number");
                            return;
                        }
                    }

                }



                SequenceClass.Add_para(sequence_name, methodSteps, TxtLoadpath.Text, txtpath.Text);
            }
            else
            {
                MessageBox.Show("No Sequence or Step Selected");
                toolStripProgressBar1.Visible = false;
                UpdateStatus("No Sequence or Step Selected for doing the operation Update Para");
            }

        }

        private void btndependency_Click(object sender, EventArgs e)
        {

            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "DLL files (*.dll)|*.dll";
                dlg.Title = "Select the dependency DLL to replace";

                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    string selectedPath = dlg.FileName;
                    string dllName = Path.GetFileName(selectedPath);


                    Assembly loaded = TestStandAPIapplication.DllManager.ReplaceAndLoadDll(selectedPath, dllName);

                    if (loaded != null)
                    {
                        MessageBox.Show($"DLL {dllName} replaced and loaded successfully!");
                    }

                }
            }
        }

        private void btnrestart_Click(object sender, EventArgs e)
        {
            try
            {
                // Get path to the current executable
                string exePath = Application.ExecutablePath;

                // Start a new instance
                System.Diagnostics.Process.Start(exePath);

                // Close the current instance
                Application.Exit();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to restart application: {ex.Message}");
            }
        }
    }
}



