using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;
using System.Diagnostics;

namespace DigiLocker;

public partial class Form1 : Form
{
    private string selectedFilePath = "";
    private string appDataFolder = "";
    private string metadataFile = "";
    private string uploadsFolder = "";
    private List<Document> documents = new List<Document>();

    public Form1()
    {
        InitializeComponent();
        SetupStorage();
        SetupDataGridView();
    }
    
    private void SetupStorage()
    {
        // Store user files in AppData to avoid permission issues and keep files persistent
        appDataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "DigiLockerApp");
        uploadsFolder = Path.Combine(appDataFolder, "Uploads");
        metadataFile = Path.Combine(appDataFolder, "documents.json");

        if (!Directory.Exists(appDataFolder)) Directory.CreateDirectory(appDataFolder);
        if (!Directory.Exists(uploadsFolder)) Directory.CreateDirectory(uploadsFolder);

        if (File.Exists(metadataFile))
        {
            var json = File.ReadAllText(metadataFile);
            documents = JsonSerializer.Deserialize<List<Document>>(json) ?? new List<Document>();
        }
    }

    private void SetupDataGridView()
    {
        dgvDocuments.AutoGenerateColumns = false;
        dgvDocuments.Columns.Clear();

        dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Id", HeaderText = "ID", Visible = false });
        dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DocumentName", HeaderText = "Document Name", FillWeight = 30 });
        dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "DocumentType", HeaderText = "Type", FillWeight = 20 });
        dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "IssueDate", HeaderText = "Issue Date", DefaultCellStyle = new DataGridViewCellStyle { Format = "d" }, FillWeight = 15 });
        dgvDocuments.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UploadDate", HeaderText = "Upload Date", DefaultCellStyle = new DataGridViewCellStyle { Format = "d" }, FillWeight = 15 });
        
        var btnView = new DataGridViewButtonColumn { HeaderText = "View", Text = "Open", UseColumnTextForButtonValue = true, FillWeight = 10, FlatStyle = FlatStyle.Flat };
        dgvDocuments.Columns.Add(btnView);
        
        var btnDelete = new DataGridViewButtonColumn { HeaderText = "Delete", Text = "Delete", UseColumnTextForButtonValue = true, FillWeight = 10, FlatStyle = FlatStyle.Flat };
        dgvDocuments.Columns.Add(btnDelete);
    }

    private void Form1_Load(object sender, EventArgs e)
    {
        cmbDocType.SelectedIndex = 0;
        RefreshGrid();
    }

    private void RefreshGrid()
    {
        dgvDocuments.DataSource = null;
        dgvDocuments.DataSource = documents.OrderByDescending(d => d.UploadDate).ToList();
    }

    private void SaveMetadata()
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        var json = JsonSerializer.Serialize(documents, options);
        File.WriteAllText(metadataFile, json);
    }

    private void BtnBrowseFile_Click(object sender, EventArgs e)
    {
        if (openFileDialog1.ShowDialog() == DialogResult.OK)
        {
            selectedFilePath = openFileDialog1.FileName;
            lblSelectedFile.Text = Path.GetFileName(selectedFilePath);
        }
    }

    private void BtnUpload_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtDocName.Text))
        {
            MessageBox.Show("Please enter a document name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (string.IsNullOrEmpty(selectedFilePath) || !File.Exists(selectedFilePath))
        {
            MessageBox.Show("Please select a valid file.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            var fileName = Path.GetFileName(selectedFilePath);
            var extension = Path.GetExtension(fileName);
            // Create a unique filename for storage to avoid collision
            var newFileName = $"{Guid.NewGuid()}{extension}";
            var destinationPath = Path.Combine(uploadsFolder, newFileName);
            
            File.Copy(selectedFilePath, destinationPath);

            var doc = new Document
            {
                Id = Guid.NewGuid().ToString(),
                DocumentName = txtDocName.Text,
                DocumentType = cmbDocType.Text,
                IssueDate = dtpIssueDate.Value,
                UploadDate = DateTime.Now,
                FilePath = destinationPath,
                OriginalFileName = fileName
            };

            documents.Add(doc);
            SaveMetadata();
            RefreshGrid();

            MessageBox.Show("Document uploaded successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            
            // Reset form
            txtDocName.Clear();
            cmbDocType.SelectedIndex = 0;
            dtpIssueDate.Value = DateTime.Now;
            selectedFilePath = "";
            lblSelectedFile.Text = "No file selected.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Error uploading file: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void DgvDocuments_CellContentClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        var commandStr = dgvDocuments.Columns[e.ColumnIndex].HeaderText;
        if (commandStr != "View" && commandStr != "Delete") return;

        var doc = (Document)dgvDocuments.Rows[e.RowIndex].DataBoundItem;

        if (commandStr == "View")
        {
            if (File.Exists(doc.FilePath))
            {
                try
                {
                    var p = new Process();
                    p.StartInfo = new ProcessStartInfo(doc.FilePath)
                    {
                        UseShellExecute = true
                    };
                    p.Start();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Could not open file: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("File not found on system. It might have been deleted manually.");
            }
        }
        else if (commandStr == "Delete")
        {
            var confirm = MessageBox.Show($"Are you sure you want to delete {doc.DocumentName}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    if (File.Exists(doc.FilePath))
                    {
                        File.Delete(doc.FilePath);
                    }
                }
                catch (Exception ex)
                {
                    // Ignore physical delete error, maybe file is locked, just remove from DB
                }

                documents.Remove(doc);
                SaveMetadata();
                RefreshGrid();
            }
        }
    }
}

public class Document
{
    public string Id { get; set; } = "";
    public string DocumentName { get; set; } = "";
    public string DocumentType { get; set; } = "";
    public DateTime IssueDate { get; set; }
    public DateTime UploadDate { get; set; }
    public string FilePath { get; set; } = "";
    public string OriginalFileName { get; set; } = "";
}
