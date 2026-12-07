using Microsoft.Data.Sqlite;

namespace TodoList
{
    public partial class Form1 : Form
    {
        private TodoRepository _repository = null!;
        private int? _selectedTodoId;

        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            tbSTT.ReadOnly = true;
            dtpStartDate.Format = DateTimePickerFormat.Custom;
            dtpStartDate.CustomFormat = "yyyy-MM-dd";
            dgvToDoList.AllowUserToAddRows = false;
            dgvToDoList.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvToDoList.MultiSelect = false;
            dgvToDoList.Columns[nameof(TodoItem.StartDate)]!.DefaultCellStyle.Format = "yyyy-MM-dd";
            foreach (DataGridViewColumn column in dgvToDoList.Columns)
            {
                column.ReadOnly = column != Done;
            }

            btnNew.Text = "New";
            btnNew.Click += (_, _) => SaveTodo();
            btnDelete.Click += (_, _) => DeleteTodo();
            dgvToDoList.CellClick += OnTodoCellClick;
            dgvToDoList.CurrentCellDirtyStateChanged += (_, _) =>
            {
                if (dgvToDoList.IsCurrentCellDirty)
                {
                    dgvToDoList.CommitEdit(DataGridViewDataErrorContexts.Commit);
                }
            };
            dgvToDoList.CellValueChanged += OnTodoCellValueChanged;

            try
            {
                _repository = new TodoRepository();
                LoadTodos();
                tbSTT.Text = _repository.GetNextId().ToString();
            }
            catch (Exception ex) when (IsDatabaseException(ex))
            {
                MessageBox.Show(
                    $"Không thể mở database todo.\n{ex.Message}",
                    "Lỗi database",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                btnNew.Enabled = false;
                btnDelete.Enabled = false;
            }
        }

        private void LoadTodos()
        {
            dgvToDoList.DataSource = null;
            dgvToDoList.DataSource = _repository.GetAll();
            dgvToDoList.ClearSelection();
        }

        private void OnTodoCellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvToDoList.Rows[e.RowIndex].DataBoundItem is not TodoItem item)
            {
                return;
            }

            _selectedTodoId = item.STT;
            if (e.ColumnIndex == Done.Index)
            {
                return;
            }

            tbSTT.Text = item.STT.ToString();
            tbTitle.Text = item.Title;
            dtpStartDate.Value = item.StartDate;
            tbDetail.Text = item.Detail;
        }

        private void OnTodoCellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != Done.Index ||
                dgvToDoList.Rows[e.RowIndex].DataBoundItem is not TodoItem item)
            {
                return;
            }

            try
            {
                _repository.SetDone(item.STT, item.Done);
            }
            catch (Exception ex) when (IsDatabaseException(ex))
            {
                ShowDatabaseError(ex);
                LoadTodos();
            }
        }

        private void SaveTodo()
        {
            var title = tbTitle.Text.Trim();
            if (title.Length == 0)
            {
                MessageBox.Show("Vui lòng nhập tiêu đề công việc.", "Thiếu tiêu đề", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                tbTitle.Focus();
                return;
            }

            var item = new TodoItem
            {
                STT = _selectedTodoId ?? 0,
                Title = title,
                StartDate = dtpStartDate.Value.Date,
                Detail = tbDetail.Text.Trim()
            };

            try
            {
                if (_selectedTodoId is int id)
                {
                    item.STT = id;
                    _repository.Update(item);
                }
                else
                {
                    _repository.Add(item);
                }

                ClearEditor();
                LoadTodos();
                tbSTT.Text = _repository.GetNextId().ToString();
            }
            catch (Exception ex) when (IsDatabaseException(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void DeleteTodo()
        {
            if (_selectedTodoId is not int id)
            {
                MessageBox.Show("Hãy chọn một công việc trong danh sách trước.", "Chưa chọn công việc", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var answer = MessageBox.Show(
                "Bạn có chắc muốn xóa công việc này?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            try
            {
                _repository.Delete(id);
                ClearEditor();
                LoadTodos();
                tbSTT.Text = _repository.GetNextId().ToString();
            }
            catch (Exception ex) when (IsDatabaseException(ex))
            {
                ShowDatabaseError(ex);
            }
        }

        private void ClearEditor()
        {
            _selectedTodoId = null;
            tbSTT.Text = _repository.GetNextId().ToString();
            tbTitle.Clear();
            tbDetail.Clear();
            dtpStartDate.Value = DateTime.Today;
            dgvToDoList.ClearSelection();
            tbTitle.Focus();
        }

        private void ShowDatabaseError(Exception ex)
        {
            MessageBox.Show(
                $"Không thể lưu thay đổi vào database.\n{ex.Message}",
                "Lỗi database",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static bool IsDatabaseException(Exception ex) =>
            ex is SqliteException or IOException or UnauthorizedAccessException;

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
