namespace ComputerSales.Forms
{
    partial class ReportsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            gbWord = new GroupBox();
            btnExportWord = new Button();
            chkProducts = new CheckBox();
            chkClients = new CheckBox();
            chkCategories = new CheckBox();
            gbExcel = new GroupBox();
            btnExportExcel = new Button();
            dtpTo = new DateTimePicker();
            dtpFrom = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            gbPdf = new GroupBox();
            btnExportPdf = new Button();
            dtpPdfDate = new DateTimePicker();
            label3 = new Label();
            cmbExcelProduct = new ComboBox();
            label4 = new Label();
            gbWord.SuspendLayout();
            gbExcel.SuspendLayout();
            gbPdf.SuspendLayout();
            SuspendLayout();
            // 
            // gbWord
            // 
            gbWord.Controls.Add(btnExportWord);
            gbWord.Controls.Add(chkProducts);
            gbWord.Controls.Add(chkClients);
            gbWord.Controls.Add(chkCategories);
            gbWord.Location = new Point(12, 12);
            gbWord.Name = "gbWord";
            gbWord.Size = new Size(274, 97);
            gbWord.TabIndex = 0;
            gbWord.TabStop = false;
            gbWord.Text = "Отчет 1. Выгрузка справочников в Word ";
            // 
            // btnExportWord
            // 
            btnExportWord.Location = new Point(131, 37);
            btnExportWord.Name = "btnExportWord";
            btnExportWord.Size = new Size(118, 31);
            btnExportWord.TabIndex = 3;
            btnExportWord.Text = "Сформировать";
            btnExportWord.UseVisualStyleBackColor = true;
            btnExportWord.Click += btnExportWord_Click;
            // 
            // chkProducts
            // 
            chkProducts.AutoSize = true;
            chkProducts.Checked = true;
            chkProducts.CheckState = CheckState.Checked;
            chkProducts.Location = new Point(3, 69);
            chkProducts.Name = "chkProducts";
            chkProducts.Size = new Size(68, 19);
            chkProducts.TabIndex = 2;
            chkProducts.Text = "Товары";
            chkProducts.UseVisualStyleBackColor = true;
            // 
            // chkClients
            // 
            chkClients.AutoSize = true;
            chkClients.Checked = true;
            chkClients.CheckState = CheckState.Checked;
            chkClients.Location = new Point(3, 44);
            chkClients.Name = "chkClients";
            chkClients.Size = new Size(74, 19);
            chkClients.TabIndex = 1;
            chkClients.Text = "Клиенты";
            chkClients.UseVisualStyleBackColor = true;
            // 
            // chkCategories
            // 
            chkCategories.AutoSize = true;
            chkCategories.Checked = true;
            chkCategories.CheckState = CheckState.Checked;
            chkCategories.Location = new Point(3, 19);
            chkCategories.Name = "chkCategories";
            chkCategories.Size = new Size(83, 19);
            chkCategories.TabIndex = 0;
            chkCategories.Text = "Категории";
            chkCategories.UseVisualStyleBackColor = true;
            // 
            // gbExcel
            // 
            gbExcel.Controls.Add(label4);
            gbExcel.Controls.Add(cmbExcelProduct);
            gbExcel.Controls.Add(btnExportExcel);
            gbExcel.Controls.Add(dtpTo);
            gbExcel.Controls.Add(dtpFrom);
            gbExcel.Controls.Add(label2);
            gbExcel.Controls.Add(label1);
            gbExcel.Location = new Point(12, 125);
            gbExcel.Name = "gbExcel";
            gbExcel.Size = new Size(299, 145);
            gbExcel.TabIndex = 1;
            gbExcel.TabStop = false;
            gbExcel.Text = "Отчет 2. Операции по товарам за период в Excel ";
            // 
            // btnExportExcel
            // 
            btnExportExcel.Location = new Point(140, 86);
            btnExportExcel.Name = "btnExportExcel";
            btnExportExcel.Size = new Size(134, 28);
            btnExportExcel.TabIndex = 4;
            btnExportExcel.Text = "Сформировать";
            btnExportExcel.UseVisualStyleBackColor = true;
            btnExportExcel.Click += btnExportExcel_Click;
            // 
            // dtpTo
            // 
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(177, 22);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(88, 23);
            dtpTo.TabIndex = 3;
            // 
            // dtpFrom
            // 
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(33, 22);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(90, 23);
            dtpFrom.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(145, 27);
            label2.Name = "label2";
            label2.Size = new Size(26, 15);
            label2.TabIndex = 1;
            label2.Text = "По:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 27);
            label1.Name = "label1";
            label1.Size = new Size(21, 15);
            label1.TabIndex = 0;
            label1.Text = "С: ";
            // 
            // gbPdf
            // 
            gbPdf.Controls.Add(btnExportPdf);
            gbPdf.Controls.Add(dtpPdfDate);
            gbPdf.Controls.Add(label3);
            gbPdf.Location = new Point(12, 276);
            gbPdf.Name = "gbPdf";
            gbPdf.Size = new Size(339, 109);
            gbPdf.TabIndex = 2;
            gbPdf.TabStop = false;
            gbPdf.Text = "Отчет 3. Диаграмма продаж по категориям на дату в PDF";
            // 
            // btnExportPdf
            // 
            btnExportPdf.Location = new Point(99, 61);
            btnExportPdf.Name = "btnExportPdf";
            btnExportPdf.Size = new Size(126, 23);
            btnExportPdf.TabIndex = 2;
            btnExportPdf.Text = "Сформировать";
            btnExportPdf.UseVisualStyleBackColor = true;
            btnExportPdf.Click += btnExportPdf_Click;
            // 
            // dtpPdfDate
            // 
            dtpPdfDate.Format = DateTimePickerFormat.Short;
            dtpPdfDate.Location = new Point(49, 22);
            dtpPdfDate.Name = "dtpPdfDate";
            dtpPdfDate.Size = new Size(200, 23);
            dtpPdfDate.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(8, 28);
            label3.Name = "label3";
            label3.Size = new Size(35, 15);
            label3.TabIndex = 0;
            label3.Text = "Дата:";
            // 
            // cmbExcelProduct
            // 
            cmbExcelProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExcelProduct.FormattingEnabled = true;
            cmbExcelProduct.Location = new Point(6, 86);
            cmbExcelProduct.Name = "cmbExcelProduct";
            cmbExcelProduct.Size = new Size(121, 23);
            cmbExcelProduct.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(8, 68);
            label4.Name = "label4";
            label4.Size = new Size(43, 15);
            label4.TabIndex = 6;
            label4.Text = "Товар:";
            // 
            // ReportsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(427, 397);
            Controls.Add(gbPdf);
            Controls.Add(gbExcel);
            Controls.Add(gbWord);
            Name = "ReportsForm";
            Text = "Формирование отчетов";
            gbWord.ResumeLayout(false);
            gbWord.PerformLayout();
            gbExcel.ResumeLayout(false);
            gbExcel.PerformLayout();
            gbPdf.ResumeLayout(false);
            gbPdf.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbWord;
        private Button btnExportWord;
        private CheckBox chkProducts;
        private CheckBox chkClients;
        private CheckBox chkCategories;
        private GroupBox gbExcel;
        private Button btnExportExcel;
        private DateTimePicker dtpTo;
        private DateTimePicker dtpFrom;
        private Label label2;
        private Label label1;
        private GroupBox gbPdf;
        private Button btnExportPdf;
        private DateTimePicker dtpPdfDate;
        private Label label3;
        private Label label4;
        private ComboBox cmbExcelProduct;
    }
}