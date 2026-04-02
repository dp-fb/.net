namespace DigiLocker;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.panelLeft = new System.Windows.Forms.Panel();
        this.grpUpload = new System.Windows.Forms.GroupBox();
        this.lblDocName = new System.Windows.Forms.Label();
        this.txtDocName = new System.Windows.Forms.TextBox();
        this.lblDocType = new System.Windows.Forms.Label();
        this.cmbDocType = new System.Windows.Forms.ComboBox();
        this.lblIssueDate = new System.Windows.Forms.Label();
        this.dtpIssueDate = new System.Windows.Forms.DateTimePicker();
        this.btnBrowseFile = new System.Windows.Forms.Button();
        this.lblSelectedFile = new System.Windows.Forms.Label();
        this.btnUpload = new System.Windows.Forms.Button();
        this.lblTitle = new System.Windows.Forms.Label();
        this.panelRight = new System.Windows.Forms.Panel();
        this.dgvDocuments = new System.Windows.Forms.DataGridView();
        this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
        this.panelLeft.SuspendLayout();
        this.grpUpload.SuspendLayout();
        this.panelRight.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).BeginInit();
        this.SuspendLayout();
        // 
        // panelLeft
        // 
        this.panelLeft.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(52)))), ((int)(((byte)(54)))));
        this.panelLeft.Controls.Add(this.grpUpload);
        this.panelLeft.Controls.Add(this.lblTitle);
        this.panelLeft.Dock = System.Windows.Forms.DockStyle.Left;
        this.panelLeft.ForeColor = System.Drawing.Color.White;
        this.panelLeft.Location = new System.Drawing.Point(0, 0);
        this.panelLeft.Name = "panelLeft";
        this.panelLeft.Size = new System.Drawing.Size(300, 561);
        this.panelLeft.TabIndex = 0;
        // 
        // grpUpload
        // 
        this.grpUpload.Controls.Add(this.lblDocName);
        this.grpUpload.Controls.Add(this.txtDocName);
        this.grpUpload.Controls.Add(this.lblDocType);
        this.grpUpload.Controls.Add(this.cmbDocType);
        this.grpUpload.Controls.Add(this.lblIssueDate);
        this.grpUpload.Controls.Add(this.dtpIssueDate);
        this.grpUpload.Controls.Add(this.btnBrowseFile);
        this.grpUpload.Controls.Add(this.lblSelectedFile);
        this.grpUpload.Controls.Add(this.btnUpload);
        this.grpUpload.ForeColor = System.Drawing.Color.White;
        this.grpUpload.Location = new System.Drawing.Point(20, 80);
        this.grpUpload.Name = "grpUpload";
        this.grpUpload.Size = new System.Drawing.Size(260, 400);
        this.grpUpload.TabIndex = 1;
        this.grpUpload.TabStop = false;
        this.grpUpload.Text = "Upload Document";
        // 
        // lblDocName
        // 
        this.lblDocName.AutoSize = true;
        this.lblDocName.Location = new System.Drawing.Point(15, 30);
        this.lblDocName.Name = "lblDocName";
        this.lblDocName.Size = new System.Drawing.Size(95, 15);
        this.lblDocName.TabIndex = 0;
        this.lblDocName.Text = "Document Name:";
        // 
        // txtDocName
        // 
        this.txtDocName.Location = new System.Drawing.Point(15, 50);
        this.txtDocName.Name = "txtDocName";
        this.txtDocName.Size = new System.Drawing.Size(230, 23);
        this.txtDocName.TabIndex = 1;
        // 
        // lblDocType
        // 
        this.lblDocType.AutoSize = true;
        this.lblDocType.Location = new System.Drawing.Point(15, 90);
        this.lblDocType.Name = "lblDocType";
        this.lblDocType.Size = new System.Drawing.Size(90, 15);
        this.lblDocType.TabIndex = 2;
        this.lblDocType.Text = "Document Type:";
        // 
        // cmbDocType
        // 
        this.cmbDocType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
        this.cmbDocType.FormattingEnabled = true;
        this.cmbDocType.Items.AddRange(new object[] {
            "Aadhar Card",
            "PAN Card",
            "Driving License",
            "Voter ID",
            "Passport",
            "Other"});
        this.cmbDocType.Location = new System.Drawing.Point(15, 110);
        this.cmbDocType.Name = "cmbDocType";
        this.cmbDocType.Size = new System.Drawing.Size(230, 23);
        this.cmbDocType.TabIndex = 3;
        // 
        // lblIssueDate
        // 
        this.lblIssueDate.AutoSize = true;
        this.lblIssueDate.Location = new System.Drawing.Point(15, 150);
        this.lblIssueDate.Name = "lblIssueDate";
        this.lblIssueDate.Size = new System.Drawing.Size(63, 15);
        this.lblIssueDate.TabIndex = 4;
        this.lblIssueDate.Text = "Issue Date:";
        // 
        // dtpIssueDate
        // 
        this.dtpIssueDate.Location = new System.Drawing.Point(15, 170);
        this.dtpIssueDate.Name = "dtpIssueDate";
        this.dtpIssueDate.Size = new System.Drawing.Size(230, 23);
        this.dtpIssueDate.TabIndex = 5;
        // 
        // btnBrowseFile
        // 
        this.btnBrowseFile.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(92)))), ((int)(((byte)(231)))));
        this.btnBrowseFile.FlatAppearance.BorderSize = 0;
        this.btnBrowseFile.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnBrowseFile.Location = new System.Drawing.Point(15, 220);
        this.btnBrowseFile.Name = "btnBrowseFile";
        this.btnBrowseFile.Size = new System.Drawing.Size(100, 30);
        this.btnBrowseFile.TabIndex = 6;
        this.btnBrowseFile.Text = "Browse File...";
        this.btnBrowseFile.UseVisualStyleBackColor = false;
        this.btnBrowseFile.Click += new System.EventHandler(this.BtnBrowseFile_Click);
        // 
        // lblSelectedFile
        // 
        this.lblSelectedFile.AutoSize = true;
        this.lblSelectedFile.Location = new System.Drawing.Point(15, 260);
        this.lblSelectedFile.Name = "lblSelectedFile";
        this.lblSelectedFile.Size = new System.Drawing.Size(89, 15);
        this.lblSelectedFile.TabIndex = 7;
        this.lblSelectedFile.Text = "No file selected.";
        // 
        // btnUpload
        // 
        this.btnUpload.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(184)))), ((int)(((byte)(148)))));
        this.btnUpload.FlatAppearance.BorderSize = 0;
        this.btnUpload.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
        this.btnUpload.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.btnUpload.Location = new System.Drawing.Point(15, 300);
        this.btnUpload.Name = "btnUpload";
        this.btnUpload.Size = new System.Drawing.Size(230, 40);
        this.btnUpload.TabIndex = 8;
        this.btnUpload.Text = "Upload to DigiLocker";
        this.btnUpload.UseVisualStyleBackColor = false;
        this.btnUpload.Click += new System.EventHandler(this.BtnUpload_Click);
        // 
        // lblTitle
        // 
        this.lblTitle.AutoSize = true;
        this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        this.lblTitle.Location = new System.Drawing.Point(20, 20);
        this.lblTitle.Name = "lblTitle";
        this.lblTitle.Size = new System.Drawing.Size(135, 32);
        this.lblTitle.TabIndex = 0;
        this.lblTitle.Text = "🛡️ DigiLocker";
        // 
        // panelRight
        // 
        this.panelRight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(242)))), ((int)(((byte)(246)))));
        this.panelRight.Controls.Add(this.dgvDocuments);
        this.panelRight.Dock = System.Windows.Forms.DockStyle.Fill;
        this.panelRight.Location = new System.Drawing.Point(300, 0);
        this.panelRight.Name = "panelRight";
        this.panelRight.Padding = new System.Windows.Forms.Padding(20);
        this.panelRight.Size = new System.Drawing.Size(684, 561);
        this.panelRight.TabIndex = 1;
        // 
        // dgvDocuments
        // 
        this.dgvDocuments.AllowUserToAddRows = false;
        this.dgvDocuments.AllowUserToDeleteRows = false;
        this.dgvDocuments.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
        this.dgvDocuments.BackgroundColor = System.Drawing.Color.White;
        this.dgvDocuments.BorderStyle = System.Windows.Forms.BorderStyle.None;
        this.dgvDocuments.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        this.dgvDocuments.Dock = System.Windows.Forms.DockStyle.Fill;
        this.dgvDocuments.Location = new System.Drawing.Point(20, 20);
        this.dgvDocuments.Name = "dgvDocuments";
        this.dgvDocuments.ReadOnly = true;
        this.dgvDocuments.RowTemplate.Height = 35;
        this.dgvDocuments.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        this.dgvDocuments.Size = new System.Drawing.Size(644, 521);
        this.dgvDocuments.TabIndex = 0;
        this.dgvDocuments.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDocuments_CellContentClick);
        // 
        // openFileDialog1
        // 
        this.openFileDialog1.Filter = "Document Files|*.pdf;*.jpg;*.png;*.jpeg|All files|*.*";
        // 
        // Form1
        // 
        this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(984, 561);
        this.Controls.Add(this.panelRight);
        this.Controls.Add(this.panelLeft);
        this.Name = "Form1";
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.Text = "DigiLocker - Secure Document Storage";
        this.Load += new System.EventHandler(this.Form1_Load);
        this.panelLeft.ResumeLayout(false);
        this.panelLeft.PerformLayout();
        this.grpUpload.ResumeLayout(false);
        this.grpUpload.PerformLayout();
        this.panelRight.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)(this.dgvDocuments)).EndInit();
        this.ResumeLayout(false);

    }

    #endregion

    private System.Windows.Forms.Panel panelLeft;
    private System.Windows.Forms.Panel panelRight;
    private System.Windows.Forms.Label lblTitle;
    private System.Windows.Forms.GroupBox grpUpload;
    private System.Windows.Forms.Label lblDocName;
    private System.Windows.Forms.TextBox txtDocName;
    private System.Windows.Forms.Label lblDocType;
    private System.Windows.Forms.ComboBox cmbDocType;
    private System.Windows.Forms.Label lblIssueDate;
    private System.Windows.Forms.DateTimePicker dtpIssueDate;
    private System.Windows.Forms.Button btnBrowseFile;
    private System.Windows.Forms.Label lblSelectedFile;
    private System.Windows.Forms.Button btnUpload;
    private System.Windows.Forms.DataGridView dgvDocuments;
    private System.Windows.Forms.OpenFileDialog openFileDialog1;
}
