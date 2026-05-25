using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace NotesApp
{
    public partial class Form1 : Form
    {
        private readonly DatabaseManager _db;
        private int _selectedNoteId = -1;

        public Form1()
        {
            InitializeComponent();
            _db = new DatabaseManager();
            StyleDataGridView();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadNotes();
        }

        private void LoadNotes(string searchText = "")
        {
            DataTable dt;

            if (string.IsNullOrWhiteSpace(searchText))
            {
                dt = _db.GetAllNotes();
            }
            else
            {
                dt = _db.SearchNotesByTitle(searchText);
            }

            dgvNotes.DataSource = dt;

            if (dgvNotes.Columns.Count > 0)
            {
                dgvNotes.Columns["Id"].HeaderText = "ID";
                dgvNotes.Columns["Id"].Width = 50;
                dgvNotes.Columns["Title"].HeaderText = "Заголовок";
                dgvNotes.Columns["Content"].HeaderText = "Текст заметки";
            }

            ClearInputFields();
        }

        private void ClearInputFields()
        {
            txtTitle.Clear();
            txtContent.Clear();
            _selectedNoteId = -1;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = txtTitle.Text.Trim();
            string content = txtContent.Text.Trim();

            if (!ValidateInput(title, content))
                return;

            try
            {
                _db.AddNote(title, content);
                LoadNotes(txtSearch.Text.Trim());
                MessageBox.Show("Заметка успешно добавлена.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при добавлении заметки", ex);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (_selectedNoteId == -1)
            {
                MessageBox.Show("Выберите заметку для редактирования.",
                    "Ничего не выбрано", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string title = txtTitle.Text.Trim();
            string content = txtContent.Text.Trim();

            if (!ValidateInput(title, content))
                return;

            try
            {
                _db.UpdateNote(_selectedNoteId, title, content);
                LoadNotes(txtSearch.Text.Trim());
                MessageBox.Show("Заметка успешно обновлена.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при редактировании заметки", ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectedNoteId == -1)
            {
                MessageBox.Show("Выберите заметку для удаления.",
                    "Ничего не выбрано", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить эту заметку?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                _db.DeleteNote(_selectedNoteId);
                LoadNotes(txtSearch.Text.Trim());
                MessageBox.Show("Заметка успешно удалена.", "Успех",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ShowError("Ошибка при удалении заметки", ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txtSearch.Text.Trim();
            LoadNotes(searchText);
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadNotes();
        }

        private void dgvNotes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNotes.SelectedRows.Count == 0)
                return;

            DataGridViewRow row = dgvNotes.SelectedRows[0];
            _selectedNoteId = Convert.ToInt32(row.Cells["Id"].Value);
            txtTitle.Text = row.Cells["Title"].Value?.ToString() ?? string.Empty;
            txtContent.Text = row.Cells["Content"].Value?.ToString() ?? string.Empty;
        }

        private bool ValidateInput(string title, string content)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                MessageBox.Show("Заголовок заметки не может быть пустым.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTitle.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(content))
            {
                MessageBox.Show("Текст заметки не может быть пустым.",
                    "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtContent.Focus();
                return false;
            }

            return true;
        }

        private void ShowError(string message, Exception ex)
        {
            MessageBox.Show($"{message}:\n{ex.Message}",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void StyleDataGridView()
        {
            dgvNotes.DefaultCellStyle.Font = new Font("Segoe UI", 9.5f);
            dgvNotes.DefaultCellStyle.SelectionBackColor = Color.FromArgb(70, 130, 200);
            dgvNotes.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvNotes.DefaultCellStyle.Padding = new Padding(4);

            dgvNotes.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5f, FontStyle.Bold);
            dgvNotes.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(50, 50, 80);
            dgvNotes.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvNotes.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(50, 50, 80);
            dgvNotes.EnableHeadersVisualStyles = false;

            dgvNotes.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 248, 255);
            dgvNotes.RowTemplate.Height = 30;
        }
    }
}