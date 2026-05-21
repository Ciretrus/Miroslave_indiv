using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using NPOI.XWPF.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace Miroslave_indiv
{
    public partial class MainForm : Form
    {
        private ComboBox cmbDocType = null!;
        private Label lblDocType = null!;

        public MainForm()
        {
            InitializeComponent();
            InitializeDocumentControls();
        }

        // Программная инициализация дополнительных контролов и донастройка интерфейса
        private void InitializeDocumentControls()
        {
            // Создаем переключатель типов накладных (Приход / Расход)
            lblDocType = new Label
            {
                Text = "Тип документов:",
                Location = new Point(8, 11),
                AutoSize = true,
                Font = new Font("Segoe UI", 9F, FontStyle.Bold)
            };

            cmbDocType = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(115, 7),
                Size = new Size(200, 23)
            };
            cmbDocType.Items.AddRange(new object[] { "Приходные (закупки)", "Расходные (продажи)" });
            cmbDocType.SelectedIndex = 0;
            cmbDocType.SelectedIndexChanged += CmbDocType_SelectedIndexChanged;

            tabDocs.Controls.Add(lblDocType);
            tabDocs.Controls.Add(cmbDocType);

            // Корректируем расположение таблиц и панелей управления для красивого вида
            dgvNotes.Location = new Point(8, 36);
            dgvNotes.Height = 214;
            gbNote.Location = new Point(668, 36);
            gbNote.Height = 214;

            // Настройка кнопок отчетов в gbReport
            btnWord.Location = new Point(520, 25);
            btnWord.Size = new Size(140, 40);
            btnWord.Text = "Накладная в Word";

            btnExcel.Location = new Point(670, 25);
            btnExcel.Size = new Size(140, 40);
            btnExcel.Text = "Движение в Excel";

            Button btnDebt = new Button
            {
                Name = "btnDebtReport",
                Text = "Долги поставщикам",
                Location = new Point(820, 25),
                Size = new Size(130, 40),
                UseVisualStyleBackColor = true
            };
            btnDebt.Click += BtnDebtReport_Click;
            gbReport.Controls.Add(btnDebt);

            // Привязка основных событий для документов
            this.Load += MainForm_Load;
            dgvNotes.SelectionChanged += DgvNotes_SelectionChanged;
            dgvItems.SelectionChanged += DgvItems_SelectionChanged;

            btnAddNote.Click += BtnAddNote_Click;
            btnEditNote.Click += BtnEditNote_Click;
            btnDelNote.Click += BtnDelNote_Click;

            btnAddItem.Click += BtnAddItem_Click;
            btnEditItem.Click += BtnEditItem_Click;
            btnDelItem.Click += BtnDelItem_Click;

            btnPay.Click += BtnPay_Click;

            btnWord.Click += BtnWord_Click;
            btnExcel.Click += BtnExcel_Click;

            // Привязка событий для справочников
            cmbDictType.SelectedIndexChanged += CmbDictType_SelectedIndexChanged;
            dgvDicts.SelectionChanged += DgvDicts_SelectionChanged;

            btnAddDict.Click += BtnAddDict_Click;
            btnEditDict.Click += BtnEditDict_Click;
            btnDelDict.Click += BtnDelDict_Click;
        }

        // Запуск приложения
        private void MainForm_Load(object sender, EventArgs e)
        {
            DBHelper.InitializeDatabase(); // Автозаполнение базы при первом запуске
            LoadComboBoxes(); // Загрузка выпадающих списков
            LoadNotes();      // Загрузка накладных
            cmbDictType.SelectedIndex = 0; // Инициализация справочников
        }

        // Загрузка всех ComboBox
        private void LoadComboBoxes()
        {
            try
            {
                // Поставщики
                cmbSupplier.DataSource = DBHelper.GetTable("SELECT id, name FROM suppliers ORDER BY name");
                cmbSupplier.DisplayMember = "name";
                cmbSupplier.ValueMember = "id";

                // Товары
                cmbGood.DataSource = DBHelper.GetTable("SELECT id, name FROM goods ORDER BY name");
                cmbGood.DisplayMember = "name";
                cmbGood.ValueMember = "id";

                // Группы товаров для отчетов
                DataTable dtGroups = DBHelper.GetTable("SELECT id, name FROM goods_groups ORDER BY name");
                DataTable dtGroupsReport = dtGroups.Copy();
                DataRow newRow = dtGroupsReport.NewRow();
                newRow["id"] = -1;
                newRow["name"] = "Все группы";
                dtGroupsReport.Rows.InsertAt(newRow, 0);

                cmbGroup.DataSource = dtGroupsReport;
                cmbGroup.DisplayMember = "name";
                cmbGroup.ValueMember = "id";

                // Группы товаров для справочника товаров
                cmbDictGroup.DataSource = dtGroups;
                cmbDictGroup.DisplayMember = "name";
                cmbDictGroup.ValueMember = "id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки списков: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Переключение типа накладных (Приход / Расход)
        private void CmbDocType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDocType.SelectedIndex == 0) // Приход
            {
                gbNote.Text = "Приходная накладная";
                label5.Visible = true;
                cmbSupplier.Visible = true;
                gbPayment.Visible = true;
            }
            else // Расход
            {
                gbNote.Text = "Расходная накладная";
                label5.Visible = false;
                cmbSupplier.Visible = false;
                gbPayment.Visible = false;
            }
            LoadNotes();
        }

        // Загрузка списка накладных
        private void LoadNotes()
        {
            try
            {
                string sql;
                if (cmbDocType.SelectedIndex == 0) // Приходные
                {
                    sql = @"SELECT rn.id, s.name as ""Поставщик"", rn.note_date as ""Дата"" 
                           FROM receipt_notes rn 
                           JOIN suppliers s ON rn.supplier_id = s.id
                           ORDER BY rn.note_date DESC, rn.id DESC";
                }
                else // Расходные
                {
                    sql = @"SELECT id, note_date as ""Дата"" 
                           FROM expense_notes
                           ORDER BY note_date DESC, id DESC";
                }

                dgvNotes.DataSource = DBHelper.GetTable(sql);

                if (dgvNotes.Columns["id"] != null)
                    dgvNotes.Columns["id"].Visible = false;

                if (dgvNotes.Rows.Count == 0)
                {
                    dgvItems.DataSource = null;
                    UpdatePaymentStats(0);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки накладных: " + ex.Message);
            }
        }

        // Смена выбранной накладной -> Загрузка товаров этой накладной
        private void DgvNotes_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null)
            {
                dgvItems.DataSource = null;
                UpdatePaymentStats(0);
                return;
            }

            try
            {
                int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);
                dtpNoteDate.Value = Convert.ToDateTime(dgvNotes.CurrentRow.Cells["Дата"].Value.ToString());

                if (cmbDocType.SelectedIndex == 0 && dgvNotes.CurrentRow.Cells["Поставщик"].Value != null)
                {
                    cmbSupplier.Text = dgvNotes.CurrentRow.Cells["Поставщик"].Value.ToString();
                }

                string sql;
                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    sql = @"SELECT ri.id, g.name AS ""Товар"", ri.quantity AS ""Количество"", ri.price AS ""Цена"", (ri.quantity * ri.price) AS ""Сумма"" 
                           FROM receipt_items ri
                           JOIN goods g ON ri.good_id = g.id
                           WHERE ri.note_id = @NoteId
                           ORDER BY ri.id";
                }
                else // Расход
                {
                    sql = @"SELECT ei.id, g.name AS ""Товар"", ei.quantity AS ""Количество"", ei.price AS ""Цена"", (ei.quantity * ei.price) AS ""Сумма"" 
                           FROM expense_items ei
                           JOIN goods g ON ei.good_id = g.id
                           WHERE ei.note_id = @NoteId
                           ORDER BY ei.id";
                }

                dgvItems.DataSource = DBHelper.GetTable(sql, new NpgsqlParameter("@NoteId", noteId));

                if (dgvItems.Columns["id"] != null)
                    dgvItems.Columns["id"].Visible = false;

                UpdatePaymentStats(noteId);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки состава накладной: " + ex.Message);
            }
        }

        // Выбор позиции в составе накладной -> Предзаполнение полей изменения
        private void DgvItems_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;

            try
            {
                if (dgvItems.CurrentRow.Cells["Товар"].Value != null)
                    cmbGood.Text = dgvItems.CurrentRow.Cells["Товар"].Value.ToString();

                nudQty.Value = Convert.ToDecimal(dgvItems.CurrentRow.Cells["Количество"].Value);
                nudPrice.Value = Convert.ToDecimal(dgvItems.CurrentRow.Cells["Цена"].Value);
            }
            catch { }
        }

        // Обновление статистики по платежам
        private void UpdatePaymentStats(int noteId)
        {
            if (cmbDocType.SelectedIndex != 0 || noteId == 0)
            {
                gbPayment.Text = "Платежи";
                return;
            }

            try
            {
                // Общая сумма накладной
                DataTable dtSum = DBHelper.GetTable("SELECT COALESCE(SUM(quantity * price), 0) FROM receipt_items WHERE note_id = @NoteId", new NpgsqlParameter("@NoteId", noteId));
                decimal total = Convert.ToDecimal(dtSum.Rows[0][0]);

                // Оплаченная сумма
                DataTable dtPaid = DBHelper.GetTable("SELECT COALESCE(SUM(amount), 0) FROM payments WHERE receipt_note_id = @NoteId", new NpgsqlParameter("@NoteId", noteId));
                decimal paid = Convert.ToDecimal(dtPaid.Rows[0][0]);

                decimal debt = total - paid;
                gbPayment.Text = $"Платежи (Сумма: {total:F2}, Оплачено: {paid:F2}, Долг: {debt:F2})";
            }
            catch
            {
                gbPayment.Text = "Платежи";
            }
        }

        // Внесение платежа по приходной накладной
        private void BtnPay_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null || cmbDocType.SelectedIndex != 0) return;

            try
            {
                int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);
                decimal amount = nudPayment.Value;

                if (amount <= 0)
                {
                    MessageBox.Show("Сумма платежа должна быть больше нуля!");
                    return;
                }

                string sql = "INSERT INTO payments (receipt_note_id, payment_date, amount) VALUES (@NoteId, CURRENT_DATE, @Amount)";
                DBHelper.ExecuteNonQuery(sql, 
                    new NpgsqlParameter("@NoteId", noteId), 
                    new NpgsqlParameter("@Amount", amount));

                nudPayment.Value = 0;
                UpdatePaymentStats(noteId);
                MessageBox.Show("Платеж успешно внесен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка внесения платежа: " + ex.Message);
            }
        }

        // CRUD НАКЛАДНЫХ: Добавить накладную
        private void BtnAddNote_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime date = dtpNoteDate.Value.Date;

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    if (cmbSupplier.SelectedValue == null) return;
                    int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);

                    string sql = "INSERT INTO receipt_notes (supplier_id, note_date) VALUES (@SupId, @Date)";
                    DBHelper.ExecuteNonQuery(sql, 
                        new NpgsqlParameter("@SupId", supplierId), 
                        new NpgsqlParameter("@Date", date));
                }
                else // Расход
                {
                    string sql = "INSERT INTO expense_notes (note_date) VALUES (@Date)";
                    DBHelper.ExecuteNonQuery(sql, new NpgsqlParameter("@Date", date));
                }

                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления накладной: " + ex.Message);
            }
        }

        // CRUD НАКЛАДНЫХ: Изменить накладную
        private void BtnEditNote_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null) return;

            try
            {
                int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);
                DateTime date = dtpNoteDate.Value.Date;

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    if (cmbSupplier.SelectedValue == null) return;
                    int supplierId = Convert.ToInt32(cmbSupplier.SelectedValue);

                    string sql = "UPDATE receipt_notes SET supplier_id = @SupId, note_date = @Date WHERE id = @Id";
                    DBHelper.ExecuteNonQuery(sql, 
                        new NpgsqlParameter("@SupId", supplierId), 
                        new NpgsqlParameter("@Date", date),
                        new NpgsqlParameter("@Id", noteId));
                }
                else // Расход
                {
                    string sql = "UPDATE expense_notes SET note_date = @Date WHERE id = @Id";
                    DBHelper.ExecuteNonQuery(sql, 
                        new NpgsqlParameter("@Date", date),
                        new NpgsqlParameter("@Id", noteId));
                }

                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения накладной: " + ex.Message);
            }
        }

        // CRUD НАКЛАДНЫХ: Удалить накладную
        private void BtnDelNote_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null) return;

            var result = MessageBox.Show("Вы уверены, что хотите удалить выбранную накладную со всеми ее позициями?", "Подтверждение удаления", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM payments WHERE receipt_note_id = @Id", new NpgsqlParameter("@Id", noteId));
                    DBHelper.ExecuteNonQuery("DELETE FROM receipt_items WHERE note_id = @Id", new NpgsqlParameter("@Id", noteId));
                    DBHelper.ExecuteNonQuery("DELETE FROM receipt_notes WHERE id = @Id", new NpgsqlParameter("@Id", noteId));
                }
                else // Расход
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM expense_items WHERE note_id = @Id", new NpgsqlParameter("@Id", noteId));
                    DBHelper.ExecuteNonQuery("DELETE FROM expense_notes WHERE id = @Id", new NpgsqlParameter("@Id", noteId));
                }

                LoadNotes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления накладной: " + ex.Message);
            }
        }

        // CRUD ПОЗИЦИЙ НАКЛАДНОЙ: Добавить позицию
        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null || cmbGood.SelectedValue == null) return;

            try
            {
                int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);
                int goodId = Convert.ToInt32(cmbGood.SelectedValue);
                int qty = Convert.ToInt32(nudQty.Value);
                decimal price = nudPrice.Value;

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    string sql = "INSERT INTO receipt_items (note_id, good_id, quantity, price) VALUES (@NoteId, @GoodId, @Qty, @Price)";
                    DBHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@NoteId", noteId),
                        new NpgsqlParameter("@GoodId", goodId),
                        new NpgsqlParameter("@Qty", qty),
                        new NpgsqlParameter("@Price", price));
                }
                else // Расход
                {
                    string sql = "INSERT INTO expense_items (note_id, good_id, quantity, price) VALUES (@NoteId, @GoodId, @Qty, @Price)";
                    DBHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@NoteId", noteId),
                        new NpgsqlParameter("@GoodId", goodId),
                        new NpgsqlParameter("@Qty", qty),
                        new NpgsqlParameter("@Price", price));
                }

                DgvNotes_SelectionChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления товара в накладную: " + ex.Message);
            }
        }

        // CRUD ПОЗИЦИЙ НАКЛАДНОЙ: Изменить позицию
        private void BtnEditItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null || cmbGood.SelectedValue == null) return;

            try
            {
                int itemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["id"].Value);
                int goodId = Convert.ToInt32(cmbGood.SelectedValue);
                int qty = Convert.ToInt32(nudQty.Value);
                decimal price = nudPrice.Value;

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    string sql = "UPDATE receipt_items SET good_id = @GoodId, quantity = @Qty, price = @Price WHERE id = @Id";
                    DBHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@GoodId", goodId),
                        new NpgsqlParameter("@Qty", qty),
                        new NpgsqlParameter("@Price", price),
                        new NpgsqlParameter("@Id", itemId));
                }
                else // Расход
                {
                    string sql = "UPDATE expense_items SET good_id = @GoodId, quantity = @Qty, price = @Price WHERE id = @Id";
                    DBHelper.ExecuteNonQuery(sql,
                        new NpgsqlParameter("@GoodId", goodId),
                        new NpgsqlParameter("@Qty", qty),
                        new NpgsqlParameter("@Price", price),
                        new NpgsqlParameter("@Id", itemId));
                }

                DgvNotes_SelectionChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения товара в накладной: " + ex.Message);
            }
        }

        // CRUD ПОЗИЦИЙ НАКЛАДНОЙ: Удалить позицию
        private void BtnDelItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;

            try
            {
                int itemId = Convert.ToInt32(dgvItems.CurrentRow.Cells["id"].Value);

                if (cmbDocType.SelectedIndex == 0) // Приход
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM receipt_items WHERE id = @Id", new NpgsqlParameter("@Id", itemId));
                }
                else // Расход
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM expense_items WHERE id = @Id", new NpgsqlParameter("@Id", itemId));
                }

                DgvNotes_SelectionChanged(this, EventArgs.Empty);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления товара из накладной: " + ex.Message);
            }
        }

        // Смена типа справочника на вкладке справочников
        private void CmbDictType_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbDictType.SelectedIndex == 2) // Товары
            {
                lblDictGroup.Visible = true;
                cmbDictGroup.Visible = true;
            }
            else
            {
                lblDictGroup.Visible = false;
                cmbDictGroup.Visible = false;
            }
            LoadDictData();
        }

        // Загрузка данных справочника
        private void LoadDictData()
        {
            try
            {
                string sql = "";
                if (cmbDictType.SelectedIndex == 0) // Группы
                {
                    sql = "SELECT id, name AS \"Группа\" FROM goods_groups ORDER BY id";
                }
                else if (cmbDictType.SelectedIndex == 1) // Поставщики
                {
                    sql = "SELECT id, name AS \"Поставщик\" FROM suppliers ORDER BY id";
                }
                else if (cmbDictType.SelectedIndex == 2) // Товары
                {
                    sql = @"SELECT g.id, g.name AS ""Товар"", gg.name AS ""Группа"" 
                           FROM goods g 
                           JOIN goods_groups gg ON g.group_id = gg.id 
                           ORDER BY g.id";
                }

                dgvDicts.DataSource = DBHelper.GetTable(sql);

                if (dgvDicts.Columns["id"] != null)
                    dgvDicts.Columns["id"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки справочника: " + ex.Message);
            }
        }

        // Выбор записи в справочнике -> предзаполнение полей формы
        private void DgvDicts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDicts.CurrentRow == null) return;

            try
            {
                txtDictName.Text = dgvDicts.CurrentRow.Cells[1].Value.ToString();

                if (cmbDictType.SelectedIndex == 2 && dgvDicts.CurrentRow.Cells[2].Value != null)
                {
                    cmbDictGroup.Text = dgvDicts.CurrentRow.Cells[2].Value.ToString();
                }
            }
            catch { }
        }

        // CRUD СПРАВОЧНИКОВ: Добавить
        private void BtnAddDict_Click(object sender, EventArgs e)
        {
            string name = txtDictName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                if (cmbDictType.SelectedIndex == 0) // Группы
                {
                    DBHelper.ExecuteNonQuery("INSERT INTO goods_groups (name) VALUES (@Name)", new NpgsqlParameter("@Name", name));
                }
                else if (cmbDictType.SelectedIndex == 1) // Поставщики
                {
                    DBHelper.ExecuteNonQuery("INSERT INTO suppliers (name) VALUES (@Name)", new NpgsqlParameter("@Name", name));
                }
                else if (cmbDictType.SelectedIndex == 2) // Товары
                {
                    if (cmbDictGroup.SelectedValue == null) return;
                    int groupId = Convert.ToInt32(cmbDictGroup.SelectedValue);

                    DBHelper.ExecuteNonQuery("INSERT INTO goods (name, group_id) VALUES (@Name, @GroupId)",
                        new NpgsqlParameter("@Name", name),
                        new NpgsqlParameter("@GroupId", groupId));
                }

                LoadDictData();
                LoadComboBoxes(); // Обновляем выпадающие списки на вкладке Документов
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка добавления в справочник: " + ex.Message);
            }
        }

        // CRUD СПРАВОЧНИКОВ: Изменить
        private void BtnEditDict_Click(object sender, EventArgs e)
        {
            if (dgvDicts.CurrentRow == null) return;

            string name = txtDictName.Text.Trim();
            if (string.IsNullOrEmpty(name)) return;

            try
            {
                int id = Convert.ToInt32(dgvDicts.CurrentRow.Cells["id"].Value);

                if (cmbDictType.SelectedIndex == 0) // Группы
                {
                    DBHelper.ExecuteNonQuery("UPDATE goods_groups SET name = @Name WHERE id = @Id", 
                        new NpgsqlParameter("@Name", name), 
                        new NpgsqlParameter("@Id", id));
                }
                else if (cmbDictType.SelectedIndex == 1) // Поставщики
                {
                    DBHelper.ExecuteNonQuery("UPDATE suppliers SET name = @Name WHERE id = @Id", 
                        new NpgsqlParameter("@Name", name), 
                        new NpgsqlParameter("@Id", id));
                }
                else if (cmbDictType.SelectedIndex == 2) // Товары
                {
                    if (cmbDictGroup.SelectedValue == null) return;
                    int groupId = Convert.ToInt32(cmbDictGroup.SelectedValue);

                    DBHelper.ExecuteNonQuery("UPDATE goods SET name = @Name, group_id = @GroupId WHERE id = @Id",
                        new NpgsqlParameter("@Name", name),
                        new NpgsqlParameter("@GroupId", groupId),
                        new NpgsqlParameter("@Id", id));
                }

                LoadDictData();
                LoadComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка изменения справочника: " + ex.Message);
            }
        }

        // CRUD СПРАВОЧНИКОВ: Удалить
        private void BtnDelDict_Click(object sender, EventArgs e)
        {
            if (dgvDicts.CurrentRow == null) return;

            var result = MessageBox.Show("Удаление этого элемента может привести к удалению связанных данных! Вы уверены?", "Предупреждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            try
            {
                int id = Convert.ToInt32(dgvDicts.CurrentRow.Cells["id"].Value);

                if (cmbDictType.SelectedIndex == 0) // Группы
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM goods_groups WHERE id = @Id", new NpgsqlParameter("@Id", id));
                }
                else if (cmbDictType.SelectedIndex == 1) // Поставщики
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM suppliers WHERE id = @Id", new NpgsqlParameter("@Id", id));
                }
                else if (cmbDictType.SelectedIndex == 2) // Товары
                {
                    DBHelper.ExecuteNonQuery("DELETE FROM goods WHERE id = @Id", new NpgsqlParameter("@Id", id));
                }

                LoadDictData();
                LoadComboBoxes();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка удаления: " + ex.Message);
            }
        }

        // Открытие формы отчета по долгам
        private void BtnDebtReport_Click(object sender, EventArgs e)
        {
            using (DebtReportForm reportForm = new DebtReportForm())
            {
                reportForm.ShowDialog(this);
            }
        }

        // ЭКСПОРТ В WORD (NPOI)
        private void BtnWord_Click(object sender, EventArgs e)
        {
            if (dgvNotes.CurrentRow == null) return;

            int noteId = Convert.ToInt32(dgvNotes.CurrentRow.Cells["id"].Value);
            string dateStr = Convert.ToDateTime(dgvNotes.CurrentRow.Cells["Дата"].Value.ToString()).ToString("dd.MM.yyyy");
            string docType = cmbDocType.SelectedIndex == 0 ? "Приходная" : "Расходная";
            string partner = cmbDocType.SelectedIndex == 0 ? dgvNotes.CurrentRow.Cells["Поставщик"].Value.ToString() : "-";

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Word Documents|*.docx", FileName = $"{docType}_накладная_№{noteId}.docx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XWPFDocument doc = new XWPFDocument();

                        // Заголовок
                        XWPFParagraph pTitle = doc.CreateParagraph();
                        pTitle.Alignment = ParagraphAlignment.CENTER;
                        XWPFRun rTitle = pTitle.CreateRun();
                        rTitle.IsBold = true;
                        rTitle.FontSize = 16;
                        rTitle.SetText($"{docType.ToUpper()} НАКЛАДНАЯ №{noteId}");

                        // Инфо
                        XWPFParagraph pInfo = doc.CreateParagraph();
                        pInfo.CreateRun().SetText($"Дата документа: {dateStr}\n");
                        if (cmbDocType.SelectedIndex == 0)
                        {
                            pInfo.CreateRun().SetText($"Поставщик: {partner}\n");
                        }
                        pInfo.CreateRun().SetText($"Магазин: Магазин канцтоваров (ПИ32-2)\n");

                        // Таблица
                        int rowsCount = dgvItems.Rows.Count + 2; // +1 для заголовка, +1 для ИТОГО
                        XWPFTable table = doc.CreateTable(rowsCount, 5);

                        // Шапка таблицы
                        table.GetRow(0).GetCell(0).SetText("№");
                        table.GetRow(0).GetCell(1).SetText("Товар");
                        table.GetRow(0).GetCell(2).SetText("Количество");
                        table.GetRow(0).GetCell(3).SetText("Цена");
                        table.GetRow(0).GetCell(4).SetText("Сумма");

                        decimal grandTotal = 0;
                        int idx = 1;
                        foreach (DataGridViewRow dgvRow in dgvItems.Rows)
                        {
                            string item = dgvRow.Cells["Товар"].Value.ToString();
                            int qty = Convert.ToInt32(dgvRow.Cells["Количество"].Value);
                            decimal price = Convert.ToDecimal(dgvRow.Cells["Цена"].Value);
                            decimal sum = qty * price;
                            grandTotal += sum;

                            XWPFTableRow row = table.GetRow(idx);
                            row.GetCell(0).SetText(idx.ToString());
                            row.GetCell(1).SetText(item);
                            row.GetCell(2).SetText(qty.ToString());
                            row.GetCell(3).SetText(price.ToString("F2"));
                            row.GetCell(4).SetText(sum.ToString("F2"));

                            idx++;
                        }

                        // ИТОГО
                        XWPFTableRow lastRow = table.GetRow(idx);
                        lastRow.GetCell(0).SetText("");
                        lastRow.GetCell(1).SetText("ИТОГО");
                        lastRow.GetCell(2).SetText("");
                        lastRow.GetCell(3).SetText("");
                        lastRow.GetCell(4).SetText(grandTotal.ToString("F2"));

                        // Подписи
                        XWPFParagraph pSign = doc.CreateParagraph();
                        pSign.SpacingBefore = 400;
                        pSign.CreateRun().SetText("\nОтпустил: __________________                Получил: __________________");

                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                        {
                            doc.Write(fs);
                        }

                        MessageBox.Show("Документ Word успешно создан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка сохранения Word: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // ЭКСПОРТ В EXCEL (NPOI) - ДВИЖЕНИЕ ТОВАРОВ + РАСШИФРОВКА
        private void BtnExcel_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;
            int groupId = Convert.ToInt32(cmbGroup.SelectedValue);

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Workbooks|*.xlsx", FileName = $"Движение_товаров_{start:yyyyMMdd}_{end:yyyyMMdd}.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        // 1. Получаем сводный отчет о движении товаров
                        string sqlMovement = @"
                            WITH start_received AS (
                                SELECT ri.good_id, COALESCE(SUM(ri.quantity), 0) as qty
                                FROM receipt_items ri
                                JOIN receipt_notes rn ON ri.note_id = rn.id
                                WHERE rn.note_date < @Start
                                GROUP BY ri.good_id
                            ),
                            start_expensed AS (
                                SELECT ei.good_id, COALESCE(SUM(ei.quantity), 0) as qty
                                FROM expense_items ei
                                JOIN expense_notes en ON ei.note_id = en.id
                                WHERE en.note_date < @Start
                                GROUP BY ei.good_id
                            ),
                            period_received AS (
                                SELECT ri.good_id, COALESCE(SUM(ri.quantity), 0) as qty
                                FROM receipt_items ri
                                JOIN receipt_notes rn ON ri.note_id = rn.id
                                WHERE rn.note_date BETWEEN @Start AND @End
                                GROUP BY ri.good_id
                            ),
                            period_expensed AS (
                                SELECT ei.good_id, COALESCE(SUM(ei.quantity), 0) as qty
                                FROM expense_items ei
                                JOIN expense_notes en ON ei.note_id = en.id
                                WHERE en.note_date BETWEEN @Start AND @End
                                GROUP BY ei.good_id
                            )
                            SELECT 
                                g.id as good_id,
                                g.name as good_name,
                                gg.name as group_name,
                                COALESCE(sr.qty, 0) - COALESCE(se.qty, 0) as start_balance,
                                COALESCE(pr.qty, 0) as period_in,
                                COALESCE(pe.qty, 0) as period_out,
                                (COALESCE(sr.qty, 0) - COALESCE(se.qty, 0)) + COALESCE(pr.qty, 0) - COALESCE(pe.qty, 0) as end_balance
                            FROM goods g
                            JOIN goods_groups gg ON g.group_id = gg.id
                            LEFT JOIN start_received sr ON g.id = sr.good_id
                            LEFT JOIN start_expensed se ON g.id = se.good_id
                            LEFT JOIN period_received pr ON g.id = pr.good_id
                            LEFT JOIN period_expensed pe ON g.id = pe.good_id
                            WHERE (@GroupId = -1 OR g.group_id = @GroupId)
                            ORDER BY gg.name, g.name";

                        DataTable dtMov = DBHelper.GetTable(sqlMovement, 
                            new NpgsqlParameter("@Start", start), 
                            new NpgsqlParameter("@End", end),
                            new NpgsqlParameter("@GroupId", groupId));

                        // 2. Получаем расшифровку операций
                        string sqlDetails = @"
                            SELECT rn.note_date AS ""Дата"", 'Приход' AS ""Операция"", rn.id AS ""Документ №"", g.name AS ""Товар"", ri.quantity AS ""Количество"", ri.price AS ""Цена"", (ri.quantity * ri.price) AS ""Сумма""
                            FROM receipt_items ri
                            JOIN receipt_notes rn ON ri.note_id = rn.id
                            JOIN goods g ON ri.good_id = g.id
                            WHERE rn.note_date BETWEEN @Start AND @End AND (@GroupId = -1 OR g.group_id = @GroupId)
                            UNION ALL
                            SELECT en.note_date AS ""Дата"", 'Расход' AS ""Операция"", en.id AS ""Документ №"", g.name AS ""Товар"", ei.quantity AS ""Количество"", ei.price AS ""Цена"", (ei.quantity * ei.price) AS ""Сумма""
                            FROM expense_items ei
                            JOIN expense_notes en ON ei.note_id = en.id
                            JOIN goods g ON ei.good_id = g.id
                            WHERE en.note_date BETWEEN @Start AND @End AND (@GroupId = -1 OR g.group_id = @GroupId)
                            ORDER BY 1, 4";

                        DataTable dtDetails = DBHelper.GetTable(sqlDetails, 
                            new NpgsqlParameter("@Start", start), 
                            new NpgsqlParameter("@End", end),
                            new NpgsqlParameter("@GroupId", groupId));

                        // Создаем Workbook Excel
                        XSSFWorkbook workbook = new XSSFWorkbook();

                        // Лист 1: Сводный
                        ISheet sheet1 = workbook.CreateSheet("Движение товаров");
                        IFont headerFont = workbook.CreateFont();
                        headerFont.IsBold = true;
                        ICellStyle headerStyle = workbook.CreateCellStyle();
                        headerStyle.SetFont(headerFont);
                        headerStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;

                        IRow headerRow = sheet1.CreateRow(0);
                        headerRow.CreateCell(0).SetCellValue("Товар");
                        headerRow.CreateCell(1).SetCellValue("Группа");
                        headerRow.CreateCell(2).SetCellValue("Нач. Остаток");
                        headerRow.CreateCell(3).SetCellValue("Приход");
                        headerRow.CreateCell(4).SetCellValue("Расход");
                        headerRow.CreateCell(5).SetCellValue("Кон. Остаток");

                        for (int c = 0; c < 6; c++)
                            headerRow.GetCell(c).CellStyle = headerStyle;

                        int rowIdx = 1;
                        foreach (DataRow row in dtMov.Rows)
                        {
                            IRow excelRow = sheet1.CreateRow(rowIdx++);
                            excelRow.CreateCell(0).SetCellValue(row["good_name"].ToString());
                            excelRow.CreateCell(1).SetCellValue(row["group_name"].ToString());
                            excelRow.CreateCell(2).SetCellValue(Convert.ToDouble(row["start_balance"]));
                            excelRow.CreateCell(3).SetCellValue(Convert.ToDouble(row["period_in"]));
                            excelRow.CreateCell(4).SetCellValue(Convert.ToDouble(row["period_out"]));
                            excelRow.CreateCell(5).SetCellValue(Convert.ToDouble(row["end_balance"]));
                        }

                        // Итого
                        IRow totalRow = sheet1.CreateRow(rowIdx);
                        totalRow.CreateCell(0).SetCellValue("ИТОГО:");
                        totalRow.GetCell(0).CellStyle = headerStyle;

                        for (int c = 2; c < 6; c++)
                        {
                            NPOI.SS.UserModel.ICell cell = totalRow.CreateCell(c);
                            string colName = ((char)('A' + c)).ToString();
                            cell.CellFormula = $"SUM({colName}2:{colName}{rowIdx})";
                            cell.CellStyle = headerStyle;
                        }

                        // Лист 2: Детализация (расшифровка)
                        ISheet sheet2 = workbook.CreateSheet("Расшифровка движения");
                        IRow headerRow2 = sheet2.CreateRow(0);
                        headerRow2.CreateCell(0).SetCellValue("Дата");
                        headerRow2.CreateCell(1).SetCellValue("Операция");
                        headerRow2.CreateCell(2).SetCellValue("Документ №");
                        headerRow2.CreateCell(3).SetCellValue("Товар");
                        headerRow2.CreateCell(4).SetCellValue("Количество");
                        headerRow2.CreateCell(5).SetCellValue("Цена");
                        headerRow2.CreateCell(6).SetCellValue("Сумма");

                        for (int c = 0; c < 7; c++)
                            headerRow2.GetCell(c).CellStyle = headerStyle;

                        int rowIdx2 = 1;
                        foreach (DataRow row in dtDetails.Rows)
                        {
                            IRow excelRow = sheet2.CreateRow(rowIdx2++);
                            excelRow.CreateCell(0).SetCellValue(Convert.ToDateTime(row["Дата"].ToString()).ToString("dd.MM.yyyy"));
                            excelRow.CreateCell(1).SetCellValue(row["Операция"].ToString());
                            excelRow.CreateCell(2).SetCellValue(Convert.ToDouble(row["Документ №"]));
                            excelRow.CreateCell(3).SetCellValue(row["Товар"].ToString());
                            excelRow.CreateCell(4).SetCellValue(Convert.ToDouble(row["Количество"]));
                            excelRow.CreateCell(5).SetCellValue(Convert.ToDouble(row["Цена"]));
                            excelRow.CreateCell(6).SetCellValue(Convert.ToDouble(row["Сумма"]));
                        }

                        // Автоподбор ширины
                        for (int c = 0; c < 6; c++) sheet1.AutoSizeColumn(c);
                        for (int c = 0; c < 7; c++) sheet2.AutoSizeColumn(c);

                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                        {
                            workbook.Write(fs);
                        }

                        MessageBox.Show("Отчет успешно выгружен в Excel с возможностью расшифровки!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка построения отчета в Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}