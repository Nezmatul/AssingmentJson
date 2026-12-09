
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;

namespace Module7JsonStudentRecords
{
    public partial class Form1 : Form
    {
        // Stores student records while the application is running.
        private List<Student> students = new List<Student>();

        // Determines where the JSON file will be stored.
        private readonly string filePath =
            Path.Combine(Application.StartupPath, "students.json");

        public Form1()
        {
            InitializeComponent();

            // Connect buttons to their respective event handlers.
            btnAddStudent.Click += btnAddStudent_Click;
            btnSaveJson.Click += btnSaveJson_Click;
            btnLoadJson.Click += btnLoadJson_Click;
            btnClear.Click += btnClear_Click;

            // Configure the DataGridView.
            dgvStudents.AutoGenerateColumns = true;
            dgvStudents.ReadOnly = true;
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            DisplayStudents();
        }

        // Validates the information entered by the user.
        private bool ValidateInput()
        {
            if (nudStudentId.Value <= 0)
            {
                lblStatus.Text = "Please enter a valid Student ID.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                lblStatus.Text = "First name cannot be blank.";
                txtFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                lblStatus.Text = "Last name cannot be blank.";
                txtLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtProgram.Text))
            {
                lblStatus.Text = "Program name cannot be blank.";
                txtProgram.Focus();
                return false;
            }

            if (nudGpa.Value < 0 || nudGpa.Value > 4)
            {
                lblStatus.Text = "GPA must be between 0.0 and 4.0.";
                return false;
            }

            return true;
        }

        // Creates and adds a student to the collection.
        private void AddStudent()
        {
            if (!ValidateInput())
                return;

            Student newStudent = new Student
            {
                StudentId = (int)nudStudentId.Value,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                ProgramName = txtProgram.Text.Trim(),
                GPA = (double)nudGpa.Value
            };

            students.Add(newStudent);

            DisplayStudents();
            ClearInputFields();

            lblStatus.Text = "Student added successfully.";
        }

        // Refreshes the DataGridView.
        private void DisplayStudents()
        {
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = students;
        }

        // Clears the student input controls.
        private void ClearInputFields()
        {
            nudStudentId.Value = nudStudentId.Minimum;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtProgram.Clear();
            nudGpa.Value = 0;

            txtFirstName.Focus();
        }

        // Serializes the student collection and saves it to JSON.
        private void SaveStudents()
        {
            if (students.Count < 5)
            {
                lblStatus.Text =
                    "Add at least five students before saving.";

                MessageBox.Show(
                    "You must add at least five student records before saving.",
                    "Insufficient Records",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };

                string json = JsonSerializer.Serialize(students, options);

                File.WriteAllText(filePath, json);

                lblStatus.Text = "Student records saved successfully.";

                MessageBox.Show(
                    "Student records saved to:\n" + filePath,
                    "Save Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (UnauthorizedAccessException ex)
            {
                lblStatus.Text = "Permission denied while saving.";

                MessageBox.Show(ex.Message, "Access Denied");
            }
            catch (IOException ex)
            {
                lblStatus.Text = "An error occurred while saving.";

                MessageBox.Show(ex.Message, "File Error");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "An unexpected error occurred.";

                MessageBox.Show(ex.Message, "Unexpected Error");
            }
        }

        // Reads and deserializes the JSON file.
        private void LoadStudents()
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    lblStatus.Text = "JSON file could not be found.";

                    MessageBox.Show(
                        "The students.json file does not exist.",
                        "File Not Found",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                string json = File.ReadAllText(filePath);

                if (string.IsNullOrWhiteSpace(json))
                {
                    lblStatus.Text = "The JSON file is empty.";

                    MessageBox.Show(
                        "The students.json file contains no data.",
                        "Empty File",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                List<Student>? loadedStudents =
                    JsonSerializer.Deserialize<List<Student>>(json);

                if (loadedStudents == null)
                {
                    lblStatus.Text = "Unable to read student records.";

                    MessageBox.Show(
                        "The JSON file did not contain valid student records.",
                        "Invalid Data");

                    return;
                }

                students = loadedStudents;

                DisplayStudents();

                lblStatus.Text = "Student records loaded successfully.";

                MessageBox.Show(
                    "Student records loaded successfully.",
                    "Load Successful",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (JsonException ex)
            {
                lblStatus.Text = "The JSON file contains invalid data.";

                MessageBox.Show(ex.Message, "JSON Error");
            }
            catch (UnauthorizedAccessException ex)
            {
                lblStatus.Text = "Permission denied while loading.";

                MessageBox.Show(ex.Message, "Access Denied");
            }
            catch (IOException ex)
            {
                lblStatus.Text = "An error occurred while loading.";

                MessageBox.Show(ex.Message, "File Error");
            }
            catch (Exception ex)
            {
                lblStatus.Text = "An unexpected error occurred.";

                MessageBox.Show(ex.Message, "Unexpected Error");
            }
        }

        // Clears the collection and displayed records.
        private void ClearDisplay()
        {
            students.Clear();

            DisplayStudents();
            ClearInputFields();

            lblStatus.Text = "Student records cleared successfully.";
        }

        // Add Student button.
        private void btnAddStudent_Click(object sender, EventArgs e)
        {
            AddStudent();
        }

        // Save to JSON button.
        private void btnSaveJson_Click(object sender, EventArgs e)
        {
            SaveStudents();
        }

        // Load from JSON button.
        private void btnLoadJson_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        // Clear Display button.
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearDisplay();
        }
    }
}
