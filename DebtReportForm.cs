using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Npgsql;
using NPOI.XSSF.UserModel;
using NPOI.SS.UserModel;

namespace Miroslave_indiv
{
    public class DebtReportForm : Form
    {
        private DateTimePicker dtpStart;
        private DateTimePicker dtpEnd;
        private Button btnRefresh;
        private Button btnExcel;
        private DataGridView dgvReport;
        private Label lblPeriod;

        public DebtReportForm()
        {
            InitializeComponent();
            LoadReport();
        }

        private void InitializeComponent()
        {
            this.Text = "Отчет по задолженности поставщикам по дням";
            this.Size = new Size(700, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);

            lblPeriod = new Label() { Text = "Период:", Location = new Point(10, 15), AutoSize = true };
            dtpStart = new DateTimePicker() { Location = new Point(70, 12), Size = new Size(130, 23), Format = DateTimePickerFormat.Short, Value = DateTime.Today.AddMonths(-1) };
            dtpEnd = new DateTimePicker() { Location = new Point(210, 12), Size = new Size(130, 23), Format = DateTimePickerFormat.Short, Value = DateTime.Today };

            btnRefresh = new Button() { Text = "Сформировать", Location = new Point(350, 11), Size = new Size(120, 25) };
            btnExcel = new Button() { Text = "Экспорт в Excel", Location = new Point(480, 11), Size = new Size(120, 25) };

            dgvReport = new DataGridView()
            {
                Location = new Point(10, 50),
                Size = new Size(664, 390),
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false
            };

            btnRefresh.Click += (s, e) => LoadReport();
            btnExcel.Click += (s, e) => ExportToExcel();

            this.Controls.Add(lblPeriod);
            this.Controls.Add(dtpStart);
            this.Controls.Add(dtpEnd);
            this.Controls.Add(btnRefresh);
            this.Controls.Add(btnExcel);
            this.Controls.Add(dgvReport);
        }

        private void LoadReport()
        {
            try
            {
                DateTime start = dtpStart.Value.Date;
                DateTime end = dtpEnd.Value.Date;

                if (start > end)
                {
                    MessageBox.Show("Начальная дата не может быть больше конечной!");
                    return;
                }

                // 1. Получаем сумму приходов до начала периода
                string sqlReceiptsBefore = @"SELECT COALESCE(SUM(ri.quantity * ri.price), 0) 
                                            FROM receipt_items ri
                                            JOIN receipt_notes rn ON ri.note_id = rn.id
                                            WHERE rn.note_date < @Start";
                DataTable dtRecBefore = DBHelper.GetTable(sqlReceiptsBefore, new NpgsqlParameter("@Start", start));
                decimal totalReceiptsBefore = Convert.ToDecimal(dtRecBefore.Rows[0][0]);

                // 2. Получаем сумму платежей до начала периода
                string sqlPaymentsBefore = "SELECT COALESCE(SUM(amount), 0) FROM payments WHERE payment_date < @Start";
                DataTable dtPayBefore = DBHelper.GetTable(sqlPaymentsBefore, new NpgsqlParameter("@Start", start));
                decimal totalPaymentsBefore = Convert.ToDecimal(dtPayBefore.Rows[0][0]);

                // Начальный долг перед поставщиками
                decimal runningDebt = totalReceiptsBefore - totalPaymentsBefore;

                // 3. Получаем приходы за период по дням
                string sqlReceiptsDaily = @"SELECT rn.note_date AS dt, SUM(ri.quantity * ri.price) AS amt 
                                           FROM receipt_items ri
                                           JOIN receipt_notes rn ON ri.note_id = rn.id
                                           WHERE rn.note_date BETWEEN @Start AND @End
                                           GROUP BY rn.note_date";
                DataTable dtRecDaily = DBHelper.GetTable(sqlReceiptsDaily, 
                    new NpgsqlParameter("@Start", start), 
                    new NpgsqlParameter("@End", end));

                // 4. Получаем платежи за период по дням
                string sqlPaymentsDaily = @"SELECT payment_date AS dt, SUM(amount) AS amt 
                                           FROM payments 
                                           WHERE payment_date BETWEEN @Start AND @End
                                           GROUP BY payment_date";
                DataTable dtPayDaily = DBHelper.GetTable(sqlPaymentsDaily, 
                    new NpgsqlParameter("@Start", start), 
                    new NpgsqlParameter("@End", end));

                // Создаем таблицу результатов
                DataTable dtResult = new DataTable();
                dtResult.Columns.Add("Дата", typeof(string));
                dtResult.Columns.Add("Закупки (Приход долга)", typeof(decimal));
                dtResult.Columns.Add("Платежи (Оплата долга)", typeof(decimal));
                dtResult.Columns.Add("Текущий долг", typeof(decimal));

                // Добавляем строку начального остатка
                dtResult.Rows.Add("До начала периода", 0m, 0m, runningDebt);

                // Заполняем таблицу по дням
                for (DateTime d = start; d <= end; d = d.AddDays(1))
                {
                    decimal purchased = 0;
                    decimal paid = 0;

                    // Ищем закупки в этот день
                    foreach (DataRow row in dtRecDaily.Rows)
                    {
                        if (Convert.ToDateTime(row["dt"].ToString()).Date == d)
                        {
                            purchased = Convert.ToDecimal(row["amt"]);
                            break;
                        }
                    }

                    // Ищем платежи в этот день
                    foreach (DataRow row in dtPayDaily.Rows)
                    {
                        if (Convert.ToDateTime(row["dt"].ToString()).Date == d)
                        {
                            paid = Convert.ToDecimal(row["amt"]);
                            break;
                        }
                    }

                    // Считаем нарастающий итог долга
                    runningDebt += (purchased - paid);

                    // Если в этот день были операции, или просто хотим показать всю динамику
                    // Для компактности вузовского проекта будем показывать дни, где были закупки, платежи ИЛИ долг изменился
                    if (purchased > 0 || paid > 0)
                    {
                        dtResult.Rows.Add(d.ToString("dd.MM.yyyy"), purchased, paid, runningDebt);
                    }
                }

                // Если операций за период не было, добавим финальную строку с итоговым долгом
                if (dtResult.Rows.Count == 1)
                {
                    dtResult.Rows.Add("За период операций нет", 0m, 0m, runningDebt);
                }

                dgvReport.DataSource = dtResult;

                // Красиво форматируем колонки
                dgvReport.Columns[1].DefaultCellStyle.Format = "N2";
                dgvReport.Columns[2].DefaultCellStyle.Format = "N2";
                dgvReport.Columns[3].DefaultCellStyle.Format = "N2";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка построения отчета: " + ex.Message);
            }
        }

        private void ExportToExcel()
        {
            if (dgvReport.Rows.Count == 0) return;

            using (SaveFileDialog sfd = new SaveFileDialog() { Filter = "Excel Files|*.xlsx", FileName = "Задолженность_поставщикам.xlsx" })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        XSSFWorkbook workbook = new XSSFWorkbook();
                        ISheet sheet = workbook.CreateSheet("Задолженность по дням");

                        // Стили
                        IFont headerFont = workbook.CreateFont();
                        headerFont.IsBold = true;
                        ICellStyle headerStyle = workbook.CreateCellStyle();
                        headerStyle.SetFont(headerFont);
                        headerStyle.BorderBottom = NPOI.SS.UserModel.BorderStyle.Thin;

                        // Заголовки
                        IRow headerRow = sheet.CreateRow(0);
                        headerRow.CreateCell(0).SetCellValue("Дата / Период");
                        headerRow.CreateCell(1).SetCellValue("Закупки (Приход долга)");
                        headerRow.CreateCell(2).SetCellValue("Платежи (Оплата долга)");
                        headerRow.CreateCell(3).SetCellValue("Текущий долг");

                        for (int c = 0; c < 4; c++)
                        {
                            headerRow.GetCell(c).CellStyle = headerStyle;
                        }

                        // Заполняем данные
                        int rowIdx = 1;
                        foreach (DataGridViewRow dgvRow in dgvReport.Rows)
                        {
                            IRow row = sheet.CreateRow(rowIdx++);
                            row.CreateCell(0).SetCellValue(dgvRow.Cells[0].Value.ToString());
                            row.CreateCell(1).SetCellValue(Convert.ToDouble(dgvRow.Cells[1].Value));
                            row.CreateCell(2).SetCellValue(Convert.ToDouble(dgvRow.Cells[2].Value));
                            row.CreateCell(3).SetCellValue(Convert.ToDouble(dgvRow.Cells[3].Value));
                        }

                        // Автоширина колонок
                        for (int c = 0; c < 4; c++)
                            sheet.AutoSizeColumn(c);

                        using (FileStream fs = new FileStream(sfd.FileName, FileMode.Create, FileAccess.Write))
                        {
                            workbook.Write(fs);
                        }

                        MessageBox.Show("Данные успешно экспортированы в Excel!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка экспорта в Excel: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }
    }
}
