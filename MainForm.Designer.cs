namespace Miroslave_indiv
{
    partial class MainForm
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
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabDocs = new System.Windows.Forms.TabPage();
            this.gbReport = new System.Windows.Forms.GroupBox();
            this.btnExcel = new System.Windows.Forms.Button();
            this.btnWord = new System.Windows.Forms.Button();
            this.cmbGroup = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dtpEnd = new System.Windows.Forms.DateTimePicker();
            this.dtpStart = new System.Windows.Forms.DateTimePicker();
            this.gbPayment = new System.Windows.Forms.GroupBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.nudPayment = new System.Windows.Forms.NumericUpDown();
            this.gbItem = new System.Windows.Forms.GroupBox();
            this.btnDelItem = new System.Windows.Forms.Button();
            this.btnEditItem = new System.Windows.Forms.Button();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.nudPrice = new System.Windows.Forms.NumericUpDown();
            this.nudQty = new System.Windows.Forms.NumericUpDown();
            this.cmbGood = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.gbNote = new System.Windows.Forms.GroupBox();
            this.btnDelNote = new System.Windows.Forms.Button();
            this.btnEditNote = new System.Windows.Forms.Button();
            this.btnAddNote = new System.Windows.Forms.Button();
            this.dtpNoteDate = new System.Windows.Forms.DateTimePicker();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.dgvNotes = new System.Windows.Forms.DataGridView();
            this.tabDicts = new System.Windows.Forms.TabPage();
            this.gbDict = new System.Windows.Forms.GroupBox();
            this.btnDelDict = new System.Windows.Forms.Button();
            this.btnEditDict = new System.Windows.Forms.Button();
            this.btnAddDict = new System.Windows.Forms.Button();
            this.cmbDictGroup = new System.Windows.Forms.ComboBox();
            this.lblDictGroup = new System.Windows.Forms.Label();
            this.txtDictName = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.dgvDicts = new System.Windows.Forms.DataGridView();
            this.cmbDictType = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.tabControl.SuspendLayout();
            this.tabDocs.SuspendLayout();
            this.gbReport.SuspendLayout();
            this.gbPayment.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPayment)).BeginInit();
            this.gbItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).BeginInit();
            this.gbNote.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).BeginInit();
            this.tabDicts.SuspendLayout();
            this.gbDict.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDicts)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabDocs);
            this.tabControl.Controls.Add(this.tabDicts);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(984, 661);
            this.tabControl.TabIndex = 0;
            // 
            // tabDocs
            // 
            this.tabDocs.Controls.Add(this.gbReport);
            this.tabDocs.Controls.Add(this.gbPayment);
            this.tabDocs.Controls.Add(this.gbItem);
            this.tabDocs.Controls.Add(this.gbNote);
            this.tabDocs.Controls.Add(this.dgvItems);
            this.tabDocs.Controls.Add(this.dgvNotes);
            this.tabDocs.Location = new System.Drawing.Point(4, 22);
            this.tabDocs.Name = "tabDocs";
            this.tabDocs.Padding = new System.Windows.Forms.Padding(3);
            this.tabDocs.Size = new System.Drawing.Size(976, 635);
            this.tabDocs.TabIndex = 0;
            this.tabDocs.Text = "Учет накладных";
            this.tabDocs.UseVisualStyleBackColor = true;
            // 
            // gbReport
            // 
            this.gbReport.Controls.Add(this.btnExcel);
            this.gbReport.Controls.Add(this.btnWord);
            this.gbReport.Controls.Add(this.cmbGroup);
            this.gbReport.Controls.Add(this.label9);
            this.gbReport.Controls.Add(this.dtpEnd);
            this.gbReport.Controls.Add(this.dtpStart);
            this.gbReport.Location = new System.Drawing.Point(8, 545);
            this.gbReport.Name = "gbReport";
            this.gbReport.Size = new System.Drawing.Size(960, 80);
            this.gbReport.TabIndex = 5;
            this.gbReport.TabStop = false;
            this.gbReport.Text = "Отчеты";
            // 
            // btnExcel
            // 
            this.btnExcel.Location = new System.Drawing.Point(744, 25);
            this.btnExcel.Name = "btnExcel";
            this.btnExcel.Size = new System.Drawing.Size(200, 40);
            this.btnExcel.TabIndex = 5;
            this.btnExcel.Text = "Движение (В Excel)";
            this.btnExcel.UseVisualStyleBackColor = true;
            // 
            // btnWord
            // 
            this.btnWord.Location = new System.Drawing.Point(538, 25);
            this.btnWord.Name = "btnWord";
            this.btnWord.Size = new System.Drawing.Size(200, 40);
            this.btnWord.TabIndex = 4;
            this.btnWord.Text = "Накладная (В Word)";
            this.btnWord.UseVisualStyleBackColor = true;
            // 
            // cmbGroup
            // 
            this.cmbGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGroup.FormattingEnabled = true;
            this.cmbGroup.Location = new System.Drawing.Point(313, 36);
            this.cmbGroup.Name = "cmbGroup";
            this.cmbGroup.Size = new System.Drawing.Size(200, 21);
            this.cmbGroup.TabIndex = 3;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(310, 20);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(85, 13);
            this.label9.TabIndex = 2;
            this.label9.Text = "Группа (в Excel)";
            // 
            // dtpEnd
            // 
            this.dtpEnd.Location = new System.Drawing.Point(157, 37);
            this.dtpEnd.Name = "dtpEnd";
            this.dtpEnd.Size = new System.Drawing.Size(140, 20);
            this.dtpEnd.TabIndex = 1;
            // 
            // dtpStart
            // 
            this.dtpStart.Location = new System.Drawing.Point(11, 37);
            this.dtpStart.Name = "dtpStart";
            this.dtpStart.Size = new System.Drawing.Size(140, 20);
            this.dtpStart.TabIndex = 0;
            // 
            // gbPayment
            // 
            this.gbPayment.Controls.Add(this.btnPay);
            this.gbPayment.Controls.Add(this.nudPayment);
            this.gbPayment.Location = new System.Drawing.Point(668, 256);
            this.gbPayment.Name = "gbPayment";
            this.gbPayment.Size = new System.Drawing.Size(300, 70);
            this.gbPayment.TabIndex = 4;
            this.gbPayment.TabStop = false;
            this.gbPayment.Text = "Внести платеж по накладной";
            // 
            // btnPay
            // 
            this.btnPay.Location = new System.Drawing.Point(180, 25);
            this.btnPay.Name = "btnPay";
            this.btnPay.Size = new System.Drawing.Size(110, 23);
            this.btnPay.TabIndex = 5;
            this.btnPay.Text = "Оплатить";
            this.btnPay.UseVisualStyleBackColor = true;
            // 
            // nudPayment
            // 
            this.nudPayment.DecimalPlaces = 2;
            this.nudPayment.Location = new System.Drawing.Point(10, 28);
            this.nudPayment.Maximum = new decimal(new int[] { 100000000, 0, 0, 0 });
            this.nudPayment.Name = "nudPayment";
            this.nudPayment.Size = new System.Drawing.Size(160, 20);
            this.nudPayment.TabIndex = 3;
            // 
            // gbItem
            // 
            this.gbItem.Controls.Add(this.btnDelItem);
            this.gbItem.Controls.Add(this.btnEditItem);
            this.gbItem.Controls.Add(this.btnAddItem);
            this.gbItem.Controls.Add(this.label3);
            this.gbItem.Controls.Add(this.label2);
            this.gbItem.Controls.Add(this.nudPrice);
            this.gbItem.Controls.Add(this.nudQty);
            this.gbItem.Controls.Add(this.cmbGood);
            this.gbItem.Controls.Add(this.label1);
            this.gbItem.Location = new System.Drawing.Point(668, 332);
            this.gbItem.Name = "gbItem";
            this.gbItem.Size = new System.Drawing.Size(300, 207);
            this.gbItem.TabIndex = 3;
            this.gbItem.TabStop = false;
            this.gbItem.Text = "Товар в накладной";
            // 
            // btnDelItem
            // 
            this.btnDelItem.Location = new System.Drawing.Point(10, 172);
            this.btnDelItem.Name = "btnDelItem";
            this.btnDelItem.Size = new System.Drawing.Size(280, 25);
            this.btnDelItem.TabIndex = 8;
            this.btnDelItem.Text = "Удалить";
            this.btnDelItem.UseVisualStyleBackColor = true;
            // 
            // btnEditItem
            // 
            this.btnEditItem.Location = new System.Drawing.Point(10, 141);
            this.btnEditItem.Name = "btnEditItem";
            this.btnEditItem.Size = new System.Drawing.Size(280, 25);
            this.btnEditItem.TabIndex = 7;
            this.btnEditItem.Text = "Изменить";
            this.btnEditItem.UseVisualStyleBackColor = true;
            // 
            // btnAddItem
            // 
            this.btnAddItem.Location = new System.Drawing.Point(10, 110);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(280, 25);
            this.btnAddItem.TabIndex = 6;
            this.btnAddItem.Text = "Добавить";
            this.btnAddItem.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(157, 59);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Цена";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(7, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(66, 13);
            this.label2.TabIndex = 4;
            this.label2.Text = "Количество";
            // 
            // nudPrice
            // 
            this.nudPrice.DecimalPlaces = 2;
            this.nudPrice.Location = new System.Drawing.Point(160, 75);
            this.nudPrice.Maximum = new decimal(new int[] { 10000000, 0, 0, 0 });
            this.nudPrice.Name = "nudPrice";
            this.nudPrice.Size = new System.Drawing.Size(130, 20);
            this.nudPrice.TabIndex = 3;
            // 
            // nudQty
            // 
            this.nudQty.Location = new System.Drawing.Point(10, 75);
            this.nudQty.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            this.nudQty.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nudQty.Name = "nudQty";
            this.nudQty.Size = new System.Drawing.Size(130, 20);
            this.nudQty.TabIndex = 2;
            this.nudQty.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // cmbGood
            // 
            this.cmbGood.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGood.FormattingEnabled = true;
            this.cmbGood.Location = new System.Drawing.Point(10, 35);
            this.cmbGood.Name = "cmbGood";
            this.cmbGood.Size = new System.Drawing.Size(280, 21);
            this.cmbGood.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(7, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Товар";
            // 
            // gbNote
            // 
            this.gbNote.Controls.Add(this.btnDelNote);
            this.gbNote.Controls.Add(this.btnEditNote);
            this.gbNote.Controls.Add(this.btnAddNote);
            this.gbNote.Controls.Add(this.dtpNoteDate);
            this.gbNote.Controls.Add(this.cmbSupplier);
            this.gbNote.Controls.Add(this.label5);
            this.gbNote.Location = new System.Drawing.Point(668, 6);
            this.gbNote.Name = "gbNote";
            this.gbNote.Size = new System.Drawing.Size(300, 244);
            this.gbNote.TabIndex = 2;
            this.gbNote.TabStop = false;
            this.gbNote.Text = "Приходная накладная";
            // 
            // btnDelNote
            // 
            this.btnDelNote.Location = new System.Drawing.Point(10, 142);
            this.btnDelNote.Name = "btnDelNote";
            this.btnDelNote.Size = new System.Drawing.Size(280, 25);
            this.btnDelNote.TabIndex = 11;
            this.btnDelNote.Text = "Удалить";
            this.btnDelNote.UseVisualStyleBackColor = true;
            // 
            // btnEditNote
            // 
            this.btnEditNote.Location = new System.Drawing.Point(10, 111);
            this.btnEditNote.Name = "btnEditNote";
            this.btnEditNote.Size = new System.Drawing.Size(280, 25);
            this.btnEditNote.TabIndex = 10;
            this.btnEditNote.Text = "Изменить";
            this.btnEditNote.UseVisualStyleBackColor = true;
            // 
            // btnAddNote
            // 
            this.btnAddNote.Location = new System.Drawing.Point(10, 80);
            this.btnAddNote.Name = "btnAddNote";
            this.btnAddNote.Size = new System.Drawing.Size(280, 25);
            this.btnAddNote.TabIndex = 9;
            this.btnAddNote.Text = "Добавить";
            this.btnAddNote.UseVisualStyleBackColor = true;
            // 
            // dtpNoteDate
            // 
            this.dtpNoteDate.Location = new System.Drawing.Point(10, 54);
            this.dtpNoteDate.Name = "dtpNoteDate";
            this.dtpNoteDate.Size = new System.Drawing.Size(280, 20);
            this.dtpNoteDate.TabIndex = 2;
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(10, 27);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(280, 21);
            this.cmbSupplier.TabIndex = 1;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(7, 11);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Поставщик";
            // 
            // dgvItems
            // 
            this.dgvItems.AllowUserToAddRows = false;
            this.dgvItems.AllowUserToDeleteRows = false;
            this.dgvItems.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvItems.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvItems.Location = new System.Drawing.Point(8, 256);
            this.dgvItems.MultiSelect = false;
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.ReadOnly = true;
            this.dgvItems.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvItems.Size = new System.Drawing.Size(654, 283);
            this.dgvItems.TabIndex = 1;
            // 
            // dgvNotes
            // 
            this.dgvNotes.AllowUserToAddRows = false;
            this.dgvNotes.AllowUserToDeleteRows = false;
            this.dgvNotes.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvNotes.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvNotes.Location = new System.Drawing.Point(8, 6);
            this.dgvNotes.MultiSelect = false;
            this.dgvNotes.Name = "dgvNotes";
            this.dgvNotes.ReadOnly = true;
            this.dgvNotes.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvNotes.Size = new System.Drawing.Size(654, 244);
            this.dgvNotes.TabIndex = 0;
            // 
            // tabDicts
            // 
            this.tabDicts.Controls.Add(this.gbDict);
            this.tabDicts.Controls.Add(this.dgvDicts);
            this.tabDicts.Controls.Add(this.cmbDictType);
            this.tabDicts.Controls.Add(this.label4);
            this.tabDicts.Location = new System.Drawing.Point(4, 22);
            this.tabDicts.Name = "tabDicts";
            this.tabDicts.Padding = new System.Windows.Forms.Padding(3);
            this.tabDicts.Size = new System.Drawing.Size(976, 635);
            this.tabDicts.TabIndex = 1;
            this.tabDicts.Text = "Справочники";
            this.tabDicts.UseVisualStyleBackColor = true;
            // 
            // gbDict
            // 
            this.gbDict.Controls.Add(this.btnDelDict);
            this.gbDict.Controls.Add(this.btnEditDict);
            this.gbDict.Controls.Add(this.btnAddDict);
            this.gbDict.Controls.Add(this.cmbDictGroup);
            this.gbDict.Controls.Add(this.lblDictGroup);
            this.gbDict.Controls.Add(this.txtDictName);
            this.gbDict.Controls.Add(this.label6);
            this.gbDict.Location = new System.Drawing.Point(623, 56);
            this.gbDict.Name = "gbDict";
            this.gbDict.Size = new System.Drawing.Size(345, 178);
            this.gbDict.TabIndex = 3;
            this.gbDict.TabStop = false;
            this.gbDict.Text = "Управление записью";
            // 
            // btnDelDict
            // 
            this.btnDelDict.Location = new System.Drawing.Point(9, 137);
            this.btnDelDict.Name = "btnDelDict";
            this.btnDelDict.Size = new System.Drawing.Size(330, 23);
            this.btnDelDict.TabIndex = 6;
            this.btnDelDict.Text = "Удалить";
            this.btnDelDict.UseVisualStyleBackColor = true;
            // 
            // btnEditDict
            // 
            this.btnEditDict.Location = new System.Drawing.Point(180, 108);
            this.btnEditDict.Name = "btnEditDict";
            this.btnEditDict.Size = new System.Drawing.Size(159, 23);
            this.btnEditDict.TabIndex = 5;
            this.btnEditDict.Text = "Изменить";
            this.btnEditDict.UseVisualStyleBackColor = true;
            // 
            // btnAddDict
            // 
            this.btnAddDict.Location = new System.Drawing.Point(9, 108);
            this.btnAddDict.Name = "btnAddDict";
            this.btnAddDict.Size = new System.Drawing.Size(165, 23);
            this.btnAddDict.TabIndex = 4;
            this.btnAddDict.Text = "Добавить";
            this.btnAddDict.UseVisualStyleBackColor = true;
            // 
            // cmbDictGroup
            // 
            this.cmbDictGroup.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDictGroup.FormattingEnabled = true;
            this.cmbDictGroup.Location = new System.Drawing.Point(9, 81);
            this.cmbDictGroup.Name = "cmbDictGroup";
            this.cmbDictGroup.Size = new System.Drawing.Size(330, 21);
            this.cmbDictGroup.TabIndex = 3;
            this.cmbDictGroup.Visible = false;
            // 
            // lblDictGroup
            // 
            this.lblDictGroup.AutoSize = true;
            this.lblDictGroup.Location = new System.Drawing.Point(6, 65);
            this.lblDictGroup.Name = "lblDictGroup";
            this.lblDictGroup.Size = new System.Drawing.Size(129, 13);
            this.lblDictGroup.TabIndex = 2;
            this.lblDictGroup.Text = "Группа (только товаров)";
            this.lblDictGroup.Visible = false;
            // 
            // txtDictName
            // 
            this.txtDictName.Location = new System.Drawing.Point(9, 37);
            this.txtDictName.Name = "txtDictName";
            this.txtDictName.Size = new System.Drawing.Size(330, 20);
            this.txtDictName.TabIndex = 1;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(6, 21);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 13);
            this.label6.TabIndex = 0;
            this.label6.Text = "Наименование";
            // 
            // dgvDicts
            // 
            this.dgvDicts.AllowUserToAddRows = false;
            this.dgvDicts.AllowUserToDeleteRows = false;
            this.dgvDicts.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvDicts.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDicts.Location = new System.Drawing.Point(11, 56);
            this.dgvDicts.MultiSelect = false;
            this.dgvDicts.Name = "dgvDicts";
            this.dgvDicts.ReadOnly = true;
            this.dgvDicts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvDicts.Size = new System.Drawing.Size(606, 571);
            this.dgvDicts.TabIndex = 2;
            // 
            // cmbDictType
            // 
            this.cmbDictType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDictType.FormattingEnabled = true;
            this.cmbDictType.Items.AddRange(new object[] {
            "Группы товаров",
            "Поставщики",
            "Товары"});
            this.cmbDictType.Location = new System.Drawing.Point(11, 29);
            this.cmbDictType.Name = "cmbDictType";
            this.cmbDictType.Size = new System.Drawing.Size(300, 21);
            this.cmbDictType.TabIndex = 1;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(8, 13);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(125, 13);
            this.label4.TabIndex = 0;
            this.label4.Text = "Выберите справочник:";
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 661);
            this.Controls.Add(this.tabControl);
            this.Name = "MainForm";
            this.Text = "Учет канцтоваров (ПИ32-2)";
            this.tabControl.ResumeLayout(false);
            this.tabDocs.ResumeLayout(false);
            this.gbReport.ResumeLayout(false);
            this.gbReport.PerformLayout();
            this.gbPayment.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudPayment)).EndInit();
            this.gbItem.ResumeLayout(false);
            this.gbItem.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudQty)).EndInit();
            this.gbNote.ResumeLayout(false);
            this.gbNote.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvNotes)).EndInit();
            this.tabDicts.ResumeLayout(false);
            this.tabDicts.PerformLayout();
            this.gbDict.ResumeLayout(false);
            this.gbDict.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDicts)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabDocs;
        private System.Windows.Forms.TabPage tabDicts;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridView dgvNotes;
        private System.Windows.Forms.GroupBox gbNote;
        private System.Windows.Forms.Button btnDelNote;
        private System.Windows.Forms.Button btnEditNote;
        private System.Windows.Forms.Button btnAddNote;
        private System.Windows.Forms.DateTimePicker dtpNoteDate;
        private System.Windows.Forms.ComboBox cmbSupplier;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.GroupBox gbItem;
        private System.Windows.Forms.Button btnDelItem;
        private System.Windows.Forms.Button btnEditItem;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.ComboBox cmbGood;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox gbPayment;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.NumericUpDown nudPayment;
        private System.Windows.Forms.ComboBox cmbDictType;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.DataGridView dgvDicts;
        private System.Windows.Forms.GroupBox gbDict;
        private System.Windows.Forms.ComboBox cmbDictGroup;
        private System.Windows.Forms.Label lblDictGroup;
        private System.Windows.Forms.TextBox txtDictName;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnDelDict;
        private System.Windows.Forms.Button btnEditDict;
        private System.Windows.Forms.Button btnAddDict;
        private System.Windows.Forms.GroupBox gbReport;
        private System.Windows.Forms.Button btnExcel;
        private System.Windows.Forms.Button btnWord;
        private System.Windows.Forms.ComboBox cmbGroup;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.DateTimePicker dtpStart;
    }
}