namespace iaget
{
    partial class EditDateForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditDateForm));
            buttonCancel = new Button();
            buttonOk = new Button();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            monthCalendar = new MonthCalendar();
            numericUpDownDay = new NumericUpDown();
            numericUpDownMonth = new NumericUpDown();
            checkBoxAllDays = new CheckBox();
            checkBoxAllMonths = new CheckBox();
            checkBoxAllYears = new CheckBox();
            numericUpDownYear = new NumericUpDown();
            label8 = new Label();
            label7 = new Label();
            labelDay = new Label();
            labelMonth = new Label();
            labelYear = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            tabControl = new TabControl();
            tabPageSingle = new TabPage();
            label21 = new Label();
            label19 = new Label();
            tabPageRange = new TabPage();
            monthCalendarEnd = new MonthCalendar();
            label29 = new Label();
            label28 = new Label();
            label23 = new Label();
            label24 = new Label();
            labelEndDay = new Label();
            labelEndMonth = new Label();
            labelEndYear = new Label();
            label15 = new Label();
            label16 = new Label();
            labelStartDay = new Label();
            label18 = new Label();
            labelStartMonth = new Label();
            label20 = new Label();
            labelStartYear = new Label();
            label22 = new Label();
            monthCalendarStart = new MonthCalendar();
            groupBox2 = new GroupBox();
            checkBoxEndYear = new CheckBox();
            numericUpDownEndDay = new NumericUpDown();
            label12 = new Label();
            numericUpDownEndMonth = new NumericUpDown();
            label13 = new Label();
            checkBoxEndDay = new CheckBox();
            label14 = new Label();
            checkBoxEndMonth = new CheckBox();
            numericUpDownEndYear = new NumericUpDown();
            groupBox5 = new GroupBox();
            checkBoxStartYear = new CheckBox();
            numericUpDownStartDay = new NumericUpDown();
            label1 = new Label();
            numericUpDownStartMonth = new NumericUpDown();
            label2 = new Label();
            checkBoxStartDay = new CheckBox();
            label6 = new Label();
            checkBoxStartMonth = new CheckBox();
            numericUpDownStartYear = new NumericUpDown();
            TitleLabel = new Label();
            pictureBox1 = new PictureBox();
            label17 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericUpDownDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).BeginInit();
            tabControl.SuspendLayout();
            tabPageSingle.SuspendLayout();
            tabPageRange.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndYear).BeginInit();
            groupBox5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartDay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartMonth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartYear).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.DialogResult = DialogResult.Cancel;
            buttonCancel.Location = new Point(535, 899);
            buttonCancel.Margin = new Padding(4, 6, 4, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(124, 44);
            buttonCancel.TabIndex = 34;
            buttonCancel.Text = "&Cancel";
            buttonCancel.UseVisualStyleBackColor = true;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonOk
            // 
            buttonOk.DialogResult = DialogResult.OK;
            buttonOk.Location = new Point(711, 899);
            buttonOk.Margin = new Padding(4, 6, 4, 6);
            buttonOk.Name = "buttonOk";
            buttonOk.Size = new Size(124, 44);
            buttonOk.TabIndex = 33;
            buttonOk.Text = "&Ok";
            buttonOk.UseVisualStyleBackColor = true;
            buttonOk.Click += buttonOk_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(47, 150);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(47, 25);
            label5.TabIndex = 37;
            label5.Text = "Day:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(24, 94);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(69, 25);
            label4.TabIndex = 36;
            label4.Text = "Month:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(45, 36);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(48, 25);
            label3.TabIndex = 35;
            label3.Text = "Year:";
            // 
            // monthCalendar
            // 
            monthCalendar.Location = new Point(412, 36);
            monthCalendar.Name = "monthCalendar";
            monthCalendar.TabIndex = 70;
            monthCalendar.DateChanged += monthCalendar_DateChanged;
            monthCalendar.DateSelected += monthCalendar_DateSelected;
            // 
            // numericUpDownDay
            // 
            numericUpDownDay.Location = new Point(99, 148);
            numericUpDownDay.Margin = new Padding(4);
            numericUpDownDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numericUpDownDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownDay.Name = "numericUpDownDay";
            numericUpDownDay.Size = new Size(84, 31);
            numericUpDownDay.TabIndex = 46;
            numericUpDownDay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownDay.ValueChanged += numericUpDownDay_ValueChanged;
            numericUpDownDay.Leave += numericUpDownDay_Leave;
            // 
            // numericUpDownMonth
            // 
            numericUpDownMonth.Location = new Point(99, 94);
            numericUpDownMonth.Margin = new Padding(4);
            numericUpDownMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDownMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMonth.Name = "numericUpDownMonth";
            numericUpDownMonth.Size = new Size(84, 31);
            numericUpDownMonth.TabIndex = 45;
            numericUpDownMonth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownMonth.ValueChanged += numericUpDownMonth_ValueChanged;
            numericUpDownMonth.Leave += numericUpDownMonth_Leave;
            // 
            // checkBoxAllDays
            // 
            checkBoxAllDays.AutoSize = true;
            checkBoxAllDays.Location = new Point(195, 150);
            checkBoxAllDays.Margin = new Padding(2);
            checkBoxAllDays.Name = "checkBoxAllDays";
            checkBoxAllDays.Size = new Size(102, 29);
            checkBoxAllDays.TabIndex = 44;
            checkBoxAllDays.Text = "All Days";
            checkBoxAllDays.UseVisualStyleBackColor = true;
            checkBoxAllDays.CheckedChanged += checkBoxAllDays_CheckedChanged;
            // 
            // checkBoxAllMonths
            // 
            checkBoxAllMonths.AutoSize = true;
            checkBoxAllMonths.Location = new Point(195, 95);
            checkBoxAllMonths.Margin = new Padding(2);
            checkBoxAllMonths.Name = "checkBoxAllMonths";
            checkBoxAllMonths.Size = new Size(124, 29);
            checkBoxAllMonths.TabIndex = 43;
            checkBoxAllMonths.Text = "All Months";
            checkBoxAllMonths.UseVisualStyleBackColor = true;
            checkBoxAllMonths.CheckedChanged += checkBoxAllMonths_CheckedChanged;
            // 
            // checkBoxAllYears
            // 
            checkBoxAllYears.AutoSize = true;
            checkBoxAllYears.Location = new Point(198, 38);
            checkBoxAllYears.Margin = new Padding(2);
            checkBoxAllYears.Name = "checkBoxAllYears";
            checkBoxAllYears.Size = new Size(103, 29);
            checkBoxAllYears.TabIndex = 42;
            checkBoxAllYears.Text = "All Years";
            checkBoxAllYears.UseVisualStyleBackColor = true;
            checkBoxAllYears.CheckedChanged += checkBoxAllYears_CheckedChanged;
            // 
            // numericUpDownYear
            // 
            numericUpDownYear.Location = new Point(99, 36);
            numericUpDownYear.Margin = new Padding(4);
            numericUpDownYear.Maximum = new decimal(new int[] { 2999, 0, 0, 0 });
            numericUpDownYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownYear.Name = "numericUpDownYear";
            numericUpDownYear.Size = new Size(84, 31);
            numericUpDownYear.TabIndex = 41;
            numericUpDownYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownYear.ValueChanged += numericUpDownYear_ValueChanged;
            numericUpDownYear.Leave += numericUpDownYear_Leave;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(99, 328);
            label8.Margin = new Padding(2, 0, 2, 0);
            label8.Name = "label8";
            label8.Size = new Size(19, 25);
            label8.TabIndex = 69;
            label8.Text = "/";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(164, 328);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(19, 25);
            label7.TabIndex = 68;
            label7.Text = "/";
            // 
            // labelDay
            // 
            labelDay.AutoSize = true;
            labelDay.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelDay.Location = new Point(187, 328);
            labelDay.Margin = new Padding(2, 0, 2, 0);
            labelDay.Name = "labelDay";
            labelDay.Size = new Size(32, 25);
            labelDay.TabIndex = 67;
            labelDay.Text = "06";
            // 
            // labelMonth
            // 
            labelMonth.AutoSize = true;
            labelMonth.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelMonth.Location = new Point(128, 328);
            labelMonth.Margin = new Padding(2, 0, 2, 0);
            labelMonth.Name = "labelMonth";
            labelMonth.Size = new Size(32, 25);
            labelMonth.TabIndex = 66;
            labelMonth.Text = "02";
            // 
            // labelYear
            // 
            labelYear.AutoSize = true;
            labelYear.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            labelYear.Location = new Point(49, 328);
            labelYear.Margin = new Padding(2, 0, 2, 0);
            labelYear.Name = "labelYear";
            labelYear.Size = new Size(52, 25);
            labelYear.TabIndex = 65;
            labelYear.Text = "2022";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(187, 292);
            label9.Margin = new Padding(2, 0, 2, 0);
            label9.Name = "label9";
            label9.Size = new Size(43, 25);
            label9.TabIndex = 64;
            label9.Text = "Day";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(49, 292);
            label10.Margin = new Padding(2, 0, 2, 0);
            label10.Name = "label10";
            label10.Size = new Size(44, 25);
            label10.TabIndex = 63;
            label10.Text = "Year";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(118, 292);
            label11.Margin = new Padding(2, 0, 2, 0);
            label11.Name = "label11";
            label11.Size = new Size(65, 25);
            label11.TabIndex = 62;
            label11.Text = "Month";
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPageSingle);
            tabControl.Controls.Add(tabPageRange);
            tabControl.Location = new Point(30, 98);
            tabControl.Margin = new Padding(4);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(809, 791);
            tabControl.TabIndex = 70;
            // 
            // tabPageSingle
            // 
            tabPageSingle.Controls.Add(label21);
            tabPageSingle.Controls.Add(label19);
            tabPageSingle.Controls.Add(monthCalendar);
            tabPageSingle.Controls.Add(label8);
            tabPageSingle.Controls.Add(checkBoxAllYears);
            tabPageSingle.Controls.Add(numericUpDownDay);
            tabPageSingle.Controls.Add(label7);
            tabPageSingle.Controls.Add(label5);
            tabPageSingle.Controls.Add(numericUpDownMonth);
            tabPageSingle.Controls.Add(labelDay);
            tabPageSingle.Controls.Add(label4);
            tabPageSingle.Controls.Add(label10);
            tabPageSingle.Controls.Add(labelMonth);
            tabPageSingle.Controls.Add(checkBoxAllDays);
            tabPageSingle.Controls.Add(label11);
            tabPageSingle.Controls.Add(label3);
            tabPageSingle.Controls.Add(labelYear);
            tabPageSingle.Controls.Add(checkBoxAllMonths);
            tabPageSingle.Controls.Add(label9);
            tabPageSingle.Controls.Add(numericUpDownYear);
            tabPageSingle.Location = new Point(4, 34);
            tabPageSingle.Margin = new Padding(4);
            tabPageSingle.Name = "tabPageSingle";
            tabPageSingle.Padding = new Padding(4);
            tabPageSingle.Size = new Size(801, 753);
            tabPageSingle.TabIndex = 0;
            tabPageSingle.Text = "Single";
            tabPageSingle.UseVisualStyleBackColor = true;
            // 
            // label21
            // 
            label21.Location = new Point(24, 372);
            label21.Name = "label21";
            label21.Size = new Size(700, 50);
            label21.TabIndex = 72;
            label21.Text = "This is the resultant date criteria. Stars mean all of the of the date item. For example a star in the month segment means all months in that year. ";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(45, 253);
            label19.Margin = new Padding(2, 0, 2, 0);
            label19.Name = "label19";
            label19.Size = new Size(63, 25);
            label19.TabIndex = 71;
            label19.Text = "Result:";
            // 
            // tabPageRange
            // 
            tabPageRange.Controls.Add(monthCalendarEnd);
            tabPageRange.Controls.Add(label29);
            tabPageRange.Controls.Add(label28);
            tabPageRange.Controls.Add(label23);
            tabPageRange.Controls.Add(label24);
            tabPageRange.Controls.Add(labelEndDay);
            tabPageRange.Controls.Add(labelEndMonth);
            tabPageRange.Controls.Add(labelEndYear);
            tabPageRange.Controls.Add(label15);
            tabPageRange.Controls.Add(label16);
            tabPageRange.Controls.Add(labelStartDay);
            tabPageRange.Controls.Add(label18);
            tabPageRange.Controls.Add(labelStartMonth);
            tabPageRange.Controls.Add(label20);
            tabPageRange.Controls.Add(labelStartYear);
            tabPageRange.Controls.Add(label22);
            tabPageRange.Controls.Add(monthCalendarStart);
            tabPageRange.Controls.Add(groupBox2);
            tabPageRange.Controls.Add(groupBox5);
            tabPageRange.Location = new Point(4, 34);
            tabPageRange.Margin = new Padding(4);
            tabPageRange.Name = "tabPageRange";
            tabPageRange.Padding = new Padding(4);
            tabPageRange.Size = new Size(801, 753);
            tabPageRange.TabIndex = 1;
            tabPageRange.Text = "Range";
            tabPageRange.UseVisualStyleBackColor = true;
            // 
            // monthCalendarEnd
            // 
            monthCalendarEnd.Location = new Point(422, 328);
            monthCalendarEnd.Name = "monthCalendarEnd";
            monthCalendarEnd.TabIndex = 87;
            monthCalendarEnd.DateChanged += monthCalendarEnd_DateChanged;
            monthCalendarEnd.DateSelected += monthCalendarEnd_DateSelected;
            // 
            // label29
            // 
            label29.AutoSize = true;
            label29.Location = new Point(454, 692);
            label29.Margin = new Padding(2, 0, 2, 0);
            label29.Name = "label29";
            label29.Size = new Size(88, 25);
            label29.TabIndex = 86;
            label29.Text = "End Date:";
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(446, 650);
            label28.Margin = new Padding(2, 0, 2, 0);
            label28.Name = "label28";
            label28.Size = new Size(94, 25);
            label28.TabIndex = 85;
            label28.Text = "Start Date:";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Location = new Point(606, 692);
            label23.Margin = new Padding(2, 0, 2, 0);
            label23.Name = "label23";
            label23.Size = new Size(19, 25);
            label23.TabIndex = 84;
            label23.Text = "/";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(665, 692);
            label24.Margin = new Padding(2, 0, 2, 0);
            label24.Name = "label24";
            label24.Size = new Size(19, 25);
            label24.TabIndex = 83;
            label24.Text = "/";
            // 
            // labelEndDay
            // 
            labelEndDay.AutoSize = true;
            labelEndDay.Location = new Point(688, 692);
            labelEndDay.Margin = new Padding(2, 0, 2, 0);
            labelEndDay.Name = "labelEndDay";
            labelEndDay.Size = new Size(32, 25);
            labelEndDay.TabIndex = 82;
            labelEndDay.Text = "06";
            // 
            // labelEndMonth
            // 
            labelEndMonth.AutoSize = true;
            labelEndMonth.Location = new Point(629, 692);
            labelEndMonth.Margin = new Padding(2, 0, 2, 0);
            labelEndMonth.Name = "labelEndMonth";
            labelEndMonth.Size = new Size(32, 25);
            labelEndMonth.TabIndex = 81;
            labelEndMonth.Text = "02";
            // 
            // labelEndYear
            // 
            labelEndYear.AutoSize = true;
            labelEndYear.Location = new Point(550, 692);
            labelEndYear.Margin = new Padding(2, 0, 2, 0);
            labelEndYear.Name = "labelEndYear";
            labelEndYear.Size = new Size(52, 25);
            labelEndYear.TabIndex = 80;
            labelEndYear.Text = "2022";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(606, 650);
            label15.Margin = new Padding(2, 0, 2, 0);
            label15.Name = "label15";
            label15.Size = new Size(19, 25);
            label15.TabIndex = 79;
            label15.Text = "/";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(665, 650);
            label16.Margin = new Padding(2, 0, 2, 0);
            label16.Name = "label16";
            label16.Size = new Size(19, 25);
            label16.TabIndex = 78;
            label16.Text = "/";
            // 
            // labelStartDay
            // 
            labelStartDay.AutoSize = true;
            labelStartDay.Location = new Point(688, 650);
            labelStartDay.Margin = new Padding(2, 0, 2, 0);
            labelStartDay.Name = "labelStartDay";
            labelStartDay.Size = new Size(32, 25);
            labelStartDay.TabIndex = 77;
            labelStartDay.Text = "06";
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(550, 614);
            label18.Margin = new Padding(2, 0, 2, 0);
            label18.Name = "label18";
            label18.Size = new Size(44, 25);
            label18.TabIndex = 73;
            label18.Text = "Year";
            // 
            // labelStartMonth
            // 
            labelStartMonth.AutoSize = true;
            labelStartMonth.Location = new Point(629, 650);
            labelStartMonth.Margin = new Padding(2, 0, 2, 0);
            labelStartMonth.Name = "labelStartMonth";
            labelStartMonth.Size = new Size(32, 25);
            labelStartMonth.TabIndex = 76;
            labelStartMonth.Text = "02";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(619, 614);
            label20.Margin = new Padding(2, 0, 2, 0);
            label20.Name = "label20";
            label20.Size = new Size(65, 25);
            label20.TabIndex = 72;
            label20.Text = "Month";
            // 
            // labelStartYear
            // 
            labelStartYear.AutoSize = true;
            labelStartYear.Location = new Point(550, 650);
            labelStartYear.Margin = new Padding(2, 0, 2, 0);
            labelStartYear.Name = "labelStartYear";
            labelStartYear.Size = new Size(52, 25);
            labelStartYear.TabIndex = 75;
            labelStartYear.Text = "2022";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(688, 614);
            label22.Margin = new Padding(2, 0, 2, 0);
            label22.Name = "label22";
            label22.Size = new Size(43, 25);
            label22.TabIndex = 74;
            label22.Text = "Day";
            // 
            // monthCalendarStart
            // 
            monthCalendarStart.Location = new Point(422, 32);
            monthCalendarStart.Name = "monthCalendarStart";
            monthCalendarStart.TabIndex = 71;
            monthCalendarStart.DateChanged += monthCalendarStart_DateChanged;
            monthCalendarStart.DateSelected += monthCalendarStart_DateSelected;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(checkBoxEndYear);
            groupBox2.Controls.Add(numericUpDownEndDay);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(numericUpDownEndMonth);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(checkBoxEndDay);
            groupBox2.Controls.Add(label14);
            groupBox2.Controls.Add(checkBoxEndMonth);
            groupBox2.Controls.Add(numericUpDownEndYear);
            groupBox2.Location = new Point(19, 328);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(365, 234);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "End date";
            // 
            // checkBoxEndYear
            // 
            checkBoxEndYear.AutoSize = true;
            checkBoxEndYear.Location = new Point(202, 59);
            checkBoxEndYear.Margin = new Padding(2);
            checkBoxEndYear.Name = "checkBoxEndYear";
            checkBoxEndYear.Size = new Size(103, 29);
            checkBoxEndYear.TabIndex = 51;
            checkBoxEndYear.Text = "All Years";
            checkBoxEndYear.UseVisualStyleBackColor = true;
            checkBoxEndYear.CheckedChanged += checkBoxEndYear_CheckedChanged;
            // 
            // numericUpDownEndDay
            // 
            numericUpDownEndDay.Location = new Point(104, 169);
            numericUpDownEndDay.Margin = new Padding(4);
            numericUpDownEndDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numericUpDownEndDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownEndDay.Name = "numericUpDownEndDay";
            numericUpDownEndDay.Size = new Size(84, 31);
            numericUpDownEndDay.TabIndex = 55;
            numericUpDownEndDay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownEndDay.ValueChanged += numericUpDownEndDay_ValueChanged;
            numericUpDownEndDay.Leave += numericUpDownEndDay_Leave;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(51, 170);
            label12.Margin = new Padding(2, 0, 2, 0);
            label12.Name = "label12";
            label12.Size = new Size(47, 25);
            label12.TabIndex = 49;
            label12.Text = "Day:";
            // 
            // numericUpDownEndMonth
            // 
            numericUpDownEndMonth.Location = new Point(104, 114);
            numericUpDownEndMonth.Margin = new Padding(4);
            numericUpDownEndMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDownEndMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownEndMonth.Name = "numericUpDownEndMonth";
            numericUpDownEndMonth.Size = new Size(84, 31);
            numericUpDownEndMonth.TabIndex = 54;
            numericUpDownEndMonth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownEndMonth.ValueChanged += numericUpDownEndMonth_ValueChanged;
            numericUpDownEndMonth.Leave += numericUpDownEndMonth_Leave;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(29, 114);
            label13.Margin = new Padding(2, 0, 2, 0);
            label13.Name = "label13";
            label13.Size = new Size(69, 25);
            label13.TabIndex = 48;
            label13.Text = "Month:";
            // 
            // checkBoxEndDay
            // 
            checkBoxEndDay.AutoSize = true;
            checkBoxEndDay.Location = new Point(200, 170);
            checkBoxEndDay.Margin = new Padding(2);
            checkBoxEndDay.Name = "checkBoxEndDay";
            checkBoxEndDay.Size = new Size(102, 29);
            checkBoxEndDay.TabIndex = 53;
            checkBoxEndDay.Text = "All Days";
            checkBoxEndDay.UseVisualStyleBackColor = true;
            checkBoxEndDay.CheckedChanged += checkBoxEndDay_CheckedChanged;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(50, 56);
            label14.Margin = new Padding(2, 0, 2, 0);
            label14.Name = "label14";
            label14.Size = new Size(48, 25);
            label14.TabIndex = 47;
            label14.Text = "Year:";
            // 
            // checkBoxEndMonth
            // 
            checkBoxEndMonth.AutoSize = true;
            checkBoxEndMonth.Location = new Point(200, 115);
            checkBoxEndMonth.Margin = new Padding(2);
            checkBoxEndMonth.Name = "checkBoxEndMonth";
            checkBoxEndMonth.Size = new Size(124, 29);
            checkBoxEndMonth.TabIndex = 52;
            checkBoxEndMonth.Text = "All Months";
            checkBoxEndMonth.UseVisualStyleBackColor = true;
            checkBoxEndMonth.CheckedChanged += checkBoxEndMonth_CheckedChanged;
            // 
            // numericUpDownEndYear
            // 
            numericUpDownEndYear.Location = new Point(104, 56);
            numericUpDownEndYear.Margin = new Padding(4);
            numericUpDownEndYear.Maximum = new decimal(new int[] { 2999, 0, 0, 0 });
            numericUpDownEndYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownEndYear.Name = "numericUpDownEndYear";
            numericUpDownEndYear.Size = new Size(84, 31);
            numericUpDownEndYear.TabIndex = 50;
            numericUpDownEndYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownEndYear.ValueChanged += numericUpDownEndYear_ValueChanged;
            numericUpDownEndYear.Leave += numericUpDownEndYear_Leave;
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(checkBoxStartYear);
            groupBox5.Controls.Add(numericUpDownStartDay);
            groupBox5.Controls.Add(label1);
            groupBox5.Controls.Add(numericUpDownStartMonth);
            groupBox5.Controls.Add(label2);
            groupBox5.Controls.Add(checkBoxStartDay);
            groupBox5.Controls.Add(label6);
            groupBox5.Controls.Add(checkBoxStartMonth);
            groupBox5.Controls.Add(numericUpDownStartYear);
            groupBox5.Location = new Point(19, 32);
            groupBox5.Margin = new Padding(4);
            groupBox5.Name = "groupBox5";
            groupBox5.Padding = new Padding(4);
            groupBox5.Size = new Size(365, 212);
            groupBox5.TabIndex = 0;
            groupBox5.TabStop = false;
            groupBox5.Text = "Start date";
            // 
            // checkBoxStartYear
            // 
            checkBoxStartYear.AutoSize = true;
            checkBoxStartYear.Location = new Point(202, 46);
            checkBoxStartYear.Margin = new Padding(2);
            checkBoxStartYear.Name = "checkBoxStartYear";
            checkBoxStartYear.Size = new Size(103, 29);
            checkBoxStartYear.TabIndex = 51;
            checkBoxStartYear.Text = "All Years";
            checkBoxStartYear.UseVisualStyleBackColor = true;
            checkBoxStartYear.CheckedChanged += checkBoxStartYear_CheckedChanged;
            // 
            // numericUpDownStartDay
            // 
            numericUpDownStartDay.Location = new Point(104, 156);
            numericUpDownStartDay.Margin = new Padding(4);
            numericUpDownStartDay.Maximum = new decimal(new int[] { 31, 0, 0, 0 });
            numericUpDownStartDay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownStartDay.Name = "numericUpDownStartDay";
            numericUpDownStartDay.Size = new Size(84, 31);
            numericUpDownStartDay.TabIndex = 55;
            numericUpDownStartDay.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownStartDay.ValueChanged += numericUpDownStartDay_ValueChanged;
            numericUpDownStartDay.Leave += numericUpDownStartDay_Leave;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(51, 158);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(47, 25);
            label1.TabIndex = 49;
            label1.Text = "Day:";
            // 
            // numericUpDownStartMonth
            // 
            numericUpDownStartMonth.Location = new Point(104, 101);
            numericUpDownStartMonth.Margin = new Padding(4);
            numericUpDownStartMonth.Maximum = new decimal(new int[] { 12, 0, 0, 0 });
            numericUpDownStartMonth.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownStartMonth.Name = "numericUpDownStartMonth";
            numericUpDownStartMonth.Size = new Size(84, 31);
            numericUpDownStartMonth.TabIndex = 54;
            numericUpDownStartMonth.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownStartMonth.ValueChanged += numericUpDownStartMonth_ValueChanged;
            numericUpDownStartMonth.Leave += numericUpDownStartMonth_Leave;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(29, 101);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(69, 25);
            label2.TabIndex = 48;
            label2.Text = "Month:";
            // 
            // checkBoxStartDay
            // 
            checkBoxStartDay.AutoSize = true;
            checkBoxStartDay.Location = new Point(200, 158);
            checkBoxStartDay.Margin = new Padding(2);
            checkBoxStartDay.Name = "checkBoxStartDay";
            checkBoxStartDay.Size = new Size(102, 29);
            checkBoxStartDay.TabIndex = 53;
            checkBoxStartDay.Text = "All Days";
            checkBoxStartDay.UseVisualStyleBackColor = true;
            checkBoxStartDay.CheckedChanged += checkBoxStartDay_CheckedChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(50, 44);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(48, 25);
            label6.TabIndex = 47;
            label6.Text = "Year:";
            // 
            // checkBoxStartMonth
            // 
            checkBoxStartMonth.AutoSize = true;
            checkBoxStartMonth.Location = new Point(200, 102);
            checkBoxStartMonth.Margin = new Padding(2);
            checkBoxStartMonth.Name = "checkBoxStartMonth";
            checkBoxStartMonth.Size = new Size(124, 29);
            checkBoxStartMonth.TabIndex = 52;
            checkBoxStartMonth.Text = "All Months";
            checkBoxStartMonth.UseVisualStyleBackColor = true;
            checkBoxStartMonth.CheckedChanged += checkBoxStartMonth_CheckedChanged;
            // 
            // numericUpDownStartYear
            // 
            numericUpDownStartYear.Location = new Point(104, 44);
            numericUpDownStartYear.Margin = new Padding(4);
            numericUpDownStartYear.Maximum = new decimal(new int[] { 2999, 0, 0, 0 });
            numericUpDownStartYear.Minimum = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownStartYear.Name = "numericUpDownStartYear";
            numericUpDownStartYear.Size = new Size(84, 31);
            numericUpDownStartYear.TabIndex = 50;
            numericUpDownStartYear.Value = new decimal(new int[] { 1950, 0, 0, 0 });
            numericUpDownStartYear.ValueChanged += numericUpDownStartYear_ValueChanged;
            numericUpDownStartYear.Leave += numericUpDownStartYear_Leave;
            // 
            // TitleLabel
            // 
            TitleLabel.AutoSize = true;
            TitleLabel.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            TitleLabel.ForeColor = SystemColors.Highlight;
            TitleLabel.Location = new Point(88, 30);
            TitleLabel.Margin = new Padding(4, 0, 4, 0);
            TitleLabel.Name = "TitleLabel";
            TitleLabel.Size = new Size(174, 29);
            TitleLabel.TabIndex = 72;
            TitleLabel.Text = "Add/Edit Date";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.InitialImage = (Image)resources.GetObject("pictureBox1.InitialImage");
            pictureBox1.Location = new Point(16, 30);
            pictureBox1.Margin = new Padding(5, 6, 5, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(54, 58);
            pictureBox1.TabIndex = 71;
            pictureBox1.TabStop = false;
            // 
            // label17
            // 
            label17.Location = new Point(289, 33);
            label17.Name = "label17";
            label17.Size = new Size(274, 81);
            label17.TabIndex = 73;
            label17.Text = "This allows you to select the date ranges and filename criteria ";
            // 
            // EditDateForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(869, 964);
            Controls.Add(label17);
            Controls.Add(TitleLabel);
            Controls.Add(pictureBox1);
            Controls.Add(tabControl);
            Controls.Add(buttonCancel);
            Controls.Add(buttonOk);
            Margin = new Padding(4);
            Name = "EditDateForm";
            Text = "ImportFolderListForm";
            ((System.ComponentModel.ISupportInitialize)numericUpDownDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownYear).EndInit();
            tabControl.ResumeLayout(false);
            tabPageSingle.ResumeLayout(false);
            tabPageSingle.PerformLayout();
            tabPageRange.ResumeLayout(false);
            tabPageRange.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownEndYear).EndInit();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartDay).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartMonth).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericUpDownStartYear).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonOk;
        private Label label5;
        private Label label4;
        private Label label3;
        private NumericUpDown numericUpDownYear;
        private NumericUpDown numericUpDownDay;
        private NumericUpDown numericUpDownMonth;
        private CheckBox checkBoxAllDays;
        private CheckBox checkBoxAllMonths;
        private CheckBox checkBoxAllYears;
        private Label label8;
        private Label label7;
        private Label labelDay;
        private Label labelMonth;
        private Label labelYear;
        private Label label9;
        private Label label10;
        private Label label11;
        private MonthCalendar monthCalendarStart;
        private MonthCalendar monthCalendar;
        private TabControl tabControl;
        private TabPage tabPageSingle;
        private TabPage tabPageRange;
        private GroupBox groupBox2;
        private GroupBox groupBox5;
        private Label TitleLabel;
        private PictureBox pictureBox1;
        private CheckBox checkBoxEndYear;
        private NumericUpDown numericUpDownEndDay;
        private Label label12;
        private NumericUpDown numericUpDownEndMonth;
        private Label label13;
        private CheckBox checkBoxEndDay;
        private Label label14;
        private CheckBox checkBoxEndMonth;
        private NumericUpDown numericUpDownEndYear;
        private CheckBox checkBoxStartYear;
        private NumericUpDown numericUpDownStartDay;
        private Label label1;
        private NumericUpDown numericUpDownStartMonth;
        private Label label2;
        private CheckBox checkBoxStartDay;
        private Label label6;
        private CheckBox checkBoxStartMonth;
        private NumericUpDown numericUpDownStartYear;
        private Label label23;
        private Label label24;
        private Label labelEndDay;
        private Label labelEndMonth;
        private Label labelEndYear;
        private Label label15;
        private Label label16;
        private Label labelStartDay;
        private Label label18;
        private Label labelStartMonth;
        private Label label20;
        private Label labelStartYear;
        private Label label22;
        private Label label29;
        private Label label28;
        private MonthCalendar monthCalendarEnd;
        private Label label17;
        private Label label19;
        private Label label21;
    }
}