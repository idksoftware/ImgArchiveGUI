using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace iaget
{
    public partial class EditDateForm : Form
    {
        private int m_day;
        private int m_month;
        private int m_year;

        private int m_startDay;
        private int m_startMonth;
        private int m_startYear;

        private int m_endDay;
        private int m_endMonth;
        private int m_endYear;

        private string m_dataString;

       
        public EditDateForm(string dateString)
        {
            InitializeComponent();

            DateTime today = monthCalendar.TodayDate;

            if (!string.IsNullOrEmpty(dateString))
            {
                m_dataString = dateString;
                if (dateString.Length == 10)
                {
                    string year = m_dataString.Substring(0, 4);
                    string month = m_dataString.Substring(5, 2);
                    string day = m_dataString.Substring(8, 2);

                    DateTime date = new DateTime(int.Parse(year), int.Parse(month), int.Parse(day), 0, 0, 0);
                    setDate(date);

                    // defaults
                    monthCalendarStart.SetDate(today.AddDays(-1));
                    setStartDate(today.AddDays(-1));
                    monthCalendarEnd.SetDate(today);
                    setEndDate(today);

                }

                /*
                  numericUpDownYear.Value = m_year;
                   numericUpDownMonth.Value = m_month;
                   numericUpDownDay.Value = m_day;
                 */
                else if (dateString.Length < 10) // must cantain stars
                {
                    monthCalendarStart.SetDate(today.AddDays(-1));
                    setStartDate(today.AddDays(-1));
                    monthCalendarEnd.SetDate(today);
                    setEndDate(today);
                    /*
                    int yearPos = m_dataString.IndexOf('-', 0);
                    if (yearPos < 4)
                    {
                        checkBoxAllYears.Checked = false;
                    }
                    else
                    {
                        string year = m_dataString.Substring(0, 4);
                        labelYear.Text = year;
                        numericUpDownYear.Value = Convert.ToInt32(year);

                    }

                    int monthPos = m_dataString.IndexOf('-', yearPos + 1);
                    if (monthPos - yearPos < 3)
                    {
                        checkBoxAllMonths.Checked = true;
                    }
                    else
                    {
                        string month = m_dataString.Substring(monthPos, 2);
                        numericUpDownMonth.Value = Convert.ToInt32(month);
                    }

                    if (m_dataString.Length - monthPos < 3)
                    {
                        checkBoxAllDays.Checked = true;
                    }
                    else
                    {
                        string day = m_dataString.Substring(monthPos, 2);
                        numericUpDownDay.Value = Convert.ToInt32(day);
                    }
                    */

                }
                else if (dateString.Length == 21)
                {
                    string syear = m_dataString.Substring(0, 4);
                    string smonth = m_dataString.Substring(5, 2);
                    string sday = m_dataString.Substring(8, 2);

                    DateTime sdate = new DateTime(int.Parse(syear), int.Parse(smonth), int.Parse(sday), 0, 0, 0);
                    setStartDate(sdate);

                    string eyear = m_dataString.Substring(11, 4);
                    string emonth = m_dataString.Substring(16, 2);
                    string eday = m_dataString.Substring(19, 2);

                    DateTime edate = new DateTime(int.Parse(eyear), int.Parse(emonth), int.Parse(eday), 0, 0, 0);
                    setEndDate(edate);

                    // defaults
                    setDate(today);
                }
                else if (dateString.Length < 21)
                {
                    setStartDate(today);
                    setEndDate(today);
                    setDate(today);
                }
            }
            else
            {
                // defaults
                setDate(today);

                monthCalendarStart.SetDate(today.AddDays(-1));
                setStartDate(today.AddDays(-1));
                monthCalendarEnd.SetDate(today);
                setEndDate(today);
            }

            monthCalendar.MaxSelectionCount = 1;
            monthCalendarStart.MaxSelectionCount = 1;
            monthCalendarEnd.MaxSelectionCount = 1;

        }



        private void setDate(DateTime date)
        {
            m_day = date.Day;
            m_month = date.Month;
            m_year = date.Year;

            if (labelDay.Text.Equals("*") == false)
            {
                labelDay.Text = m_day.ToString("00");
            }

            if (labelMonth.Text.Equals("*") == false)
            {
                labelMonth.Text = m_month.ToString("00");
            }

            if (labelYear.Text.Equals("*") == false)
            {
                labelYear.Text = m_year.ToString("0000");
            }

            numericUpDownYear.Value = m_year;
            numericUpDownMonth.Value = m_month;
            numericUpDownDay.Value = m_day;
        }

        private void setStartDate(DateTime date)
        {
            m_startDay = date.Day;
            m_startMonth = date.Month;
            m_startYear = date.Year;

            if (labelStartDay.Text.Equals("*") == false)
            {
                labelStartDay.Text = m_startDay.ToString("00");
            }

            if (labelStartMonth.Text.Equals("*") == false)
            {
                labelStartMonth.Text = m_startMonth.ToString("00");
            }

            if (labelStartYear.Text.Equals("*") == false)
            {
                labelStartYear.Text = m_startYear.ToString("0000");
            }

            numericUpDownStartYear.Value = m_startYear;
            numericUpDownStartMonth.Value = m_startMonth;
            numericUpDownStartDay.Value = m_startDay;
        }

        private void setEndDate(DateTime date)
        {
            m_endDay = date.Day;
            m_endMonth = date.Month;
            m_endYear = date.Year;

            if (labelEndDay.Text.Equals("*") == false)
            {
                labelEndDay.Text = m_endDay.ToString("00");
            }

            if (labelEndMonth.Text.Equals("*") == false)
            {
                labelEndMonth.Text = m_endMonth.ToString("00");
            }

            if (labelEndYear.Text.Equals("*") == false)
            {
                labelEndYear.Text = m_endYear.ToString("0000");
            }

            numericUpDownEndYear.Value = m_endYear;
            numericUpDownEndMonth.Value = m_endMonth;
            numericUpDownEndDay.Value = m_endDay;
        }

        private void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendar.SelectionRange.Start;
            setDate(startDate);
        }

        private void monthCalendar_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendar.SelectionRange.Start;
            setDate(startDate);
        }

        private DateTime monthCalendarDate(int year, int month, int day)
        {
            DateTime today = monthCalendar.TodayDate;
            if (year == 0)
            {
                year = today.Year;
            }
            if (month == 0)
            {
                month = today.Month;
            }
            if (day == 0)
            {
                day = today.Day;
            }
            DateTime date = new DateTime(year, month, day, 0, 0, 0);
            return date;
        }


        private void numericUpDownYear_ValueChanged(object sender, EventArgs e)
        {
            m_year = Convert.ToInt32(numericUpDownYear.Value);
            labelYear.Text = m_year.ToString("0000");
            DateTime date = monthCalendarDate(m_year, m_month, m_day);
            monthCalendar.SetDate(date);
        }

        private void numericUpDownMonth_ValueChanged(object sender, EventArgs e)
        {
            m_month = Convert.ToInt32(numericUpDownMonth.Value);
            labelMonth.Text = m_month.ToString("00");
            DateTime date = new DateTime(m_year, m_month, m_day, 0, 0, 0);
            monthCalendar.SetDate(date);
        }

        private void numericUpDownDay_ValueChanged(object sender, EventArgs e)
        {
            m_day = Convert.ToInt32(numericUpDownDay.Value);
            labelDay.Text = m_day.ToString("00");
            DateTime date = new DateTime(m_year, m_month, m_day, 0, 0, 0);
            monthCalendar.SetDate(date);
        }

        private void numericUpDownYear_Leave(object sender, EventArgs e)
        {
            m_year = Convert.ToInt32(numericUpDownYear.Value);
            labelYear.Text = m_year.ToString("0000");
            DateTime date = new DateTime(m_year, m_month, m_day, 0, 0, 0);
            monthCalendar.SetDate(date);
        }

        private void numericUpDownMonth_Leave(object sender, EventArgs e)
        {
            m_month = Convert.ToInt32(numericUpDownMonth.Value);
            labelMonth.Text = m_month.ToString("00");
            DateTime date = new DateTime(m_year, m_month, m_day, 0, 0, 0);
            monthCalendar.SetDate(date);
        }

        private void numericUpDownDay_Leave(object sender, EventArgs e)
        {
            m_day = Convert.ToInt32(numericUpDownDay.Value);
            labelDay.Text = m_day.ToString("00");
            DateTime date = new DateTime(m_year, m_month, m_day, 0, 0, 0);
            monthCalendar.SetDate(date);
        }

        private void checkBoxAllYears_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAllYears.Checked)
            {
                checkBoxAllMonths.Checked = true;
                checkBoxAllDays.Checked = true;

                labelYear.Text = "*";
                labelMonth.Text = "*";
                labelDay.Text = "*";
            }
            else
            {
                checkBoxAllMonths.Checked = false;
                checkBoxAllDays.Checked = false;

                labelYear.Text = m_year.ToString("0000");
                labelMonth.Text = m_month.ToString("00");
                labelDay.Text = m_day.ToString("00");
            }

        }

        private void checkBoxAllMonths_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAllMonths.Checked)
            {
                checkBoxAllDays.Checked = true;

                labelMonth.Text = "*";
                labelDay.Text = "*";
            }
            else
            {
                checkBoxAllDays.Checked = false;

                labelMonth.Text = m_month.ToString("00");
                labelDay.Text = m_day.ToString("00");
            }
        }

        private void checkBoxAllDays_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxAllDays.Checked)
            {
                labelDay.Text = "*";
            }
            else
            {
                labelDay.Text = m_day.ToString("00");
            }
        }

        private void monthCalendarStart_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendarStart.SelectionRange.Start;
            setStartDate(startDate);
        }

        private void monthCalendarStart_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendarStart.SelectionRange.Start;
            setStartDate(startDate);
        }

        private void monthCalendarEnd_DateChanged(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendarEnd.SelectionRange.Start;
            setEndDate(startDate);
        }

        private void monthCalendarEnd_DateSelected(object sender, DateRangeEventArgs e)
        {
            DateTime startDate = monthCalendarEnd.SelectionRange.Start;
            setEndDate(startDate);
        }

        private void numericUpDownStartYear_ValueChanged(object sender, EventArgs e)
        {
            m_startYear = Convert.ToInt32(numericUpDownStartYear.Value);
            labelStartYear.Text = m_startYear.ToString("0000");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownStartMonth_ValueChanged(object sender, EventArgs e)
        {
            m_startMonth = Convert.ToInt32(numericUpDownStartMonth.Value);
            labelStartMonth.Text = m_startMonth.ToString("00");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownStartDay_ValueChanged(object sender, EventArgs e)
        {
            m_startDay = Convert.ToInt32(numericUpDownStartDay.Value);
            labelStartDay.Text = m_startDay.ToString("00");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownEndYear_ValueChanged(object sender, EventArgs e)
        {
            m_endYear = Convert.ToInt32(numericUpDownEndYear.Value);
            labelEndYear.Text = m_endYear.ToString("0000");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void numericUpDownEndMonth_ValueChanged(object sender, EventArgs e)
        {
            m_endMonth = Convert.ToInt32(numericUpDownEndMonth.Value);
            labelEndMonth.Text = m_endMonth.ToString("00");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void numericUpDownEndDay_ValueChanged(object sender, EventArgs e)
        {
            m_endDay = Convert.ToInt32(numericUpDownEndDay.Value);
            labelEndDay.Text = m_endDay.ToString("00");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void numericUpDownStartYear_Leave(object sender, EventArgs e)
        {
            m_startYear = Convert.ToInt32(numericUpDownStartYear.Value);
            labelStartYear.Text = m_startYear.ToString("0000");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownStartMonth_Leave(object sender, EventArgs e)
        {
            m_startMonth = Convert.ToInt32(numericUpDownStartMonth.Value);
            labelStartMonth.Text = m_startMonth.ToString("00");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownStartDay_Leave(object sender, EventArgs e)
        {
            m_startDay = Convert.ToInt32(numericUpDownStartDay.Value);
            labelStartDay.Text = m_startDay.ToString("00");
            DateTime date = new DateTime(m_startYear, m_startMonth, m_startDay, 0, 0, 0);
            monthCalendarStart.SetDate(date);
        }

        private void numericUpDownEndYear_Leave(object sender, EventArgs e)
        {
            m_endYear = Convert.ToInt32(numericUpDownEndYear.Value);
            labelEndYear.Text = m_endYear.ToString("0000");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void numericUpDownEndMonth_Leave(object sender, EventArgs e)
        {
            m_endMonth = Convert.ToInt32(numericUpDownEndMonth.Value);
            labelEndMonth.Text = m_endMonth.ToString("00");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void numericUpDownEndDay_Leave(object sender, EventArgs e)
        {
            m_endDay = Convert.ToInt32(numericUpDownEndDay.Value);
            labelEndDay.Text = m_endDay.ToString("00");
            DateTime date = new DateTime(m_endYear, m_endMonth, m_endDay, 0, 0, 0);
            monthCalendarEnd.SetDate(date);
        }

        private void checkBoxStartYear_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxStartYear.Checked)
            {
                checkBoxStartMonth.Checked = true;
                checkBoxStartDay.Checked = true;

                labelStartYear.Text = "*";
                labelStartMonth.Text = "*";
                labelStartDay.Text = "*";
            }
            else
            {
                checkBoxStartMonth.Checked = false;
                checkBoxStartDay.Checked = false;

                labelStartYear.Text = m_startYear.ToString("0000");
                labelStartMonth.Text = m_startMonth.ToString("00");
                labelStartDay.Text = m_startDay.ToString("00");
            }

        }

        private void checkBoxStartMonth_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxStartMonth.Checked)
            {
                checkBoxStartDay.Checked = true;

                labelStartMonth.Text = "*";
                labelStartDay.Text = "*";
            }
            else
            {
                checkBoxStartDay.Checked = false;

                labelStartMonth.Text = m_startMonth.ToString("00");
                labelStartDay.Text = m_startDay.ToString("00");
            }
        }

        private void checkBoxStartDay_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxStartDay.Checked)
            {
                labelStartDay.Text = "*";
            }
            else
            {
                labelStartDay.Text = m_startDay.ToString("00");
            }
        }

        private void checkBoxEndYear_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEndYear.Checked)
            {
                checkBoxEndMonth.Checked = true;
                checkBoxEndDay.Checked = true;

                labelEndYear.Text = "*";
                labelEndMonth.Text = "*";
                labelEndDay.Text = "*";
            }
            else
            {
                checkBoxEndMonth.Checked = false;
                checkBoxEndDay.Checked = false;

                labelEndYear.Text = m_endYear.ToString("0000");
                labelEndMonth.Text = m_endMonth.ToString("00");
                labelEndDay.Text = m_endDay.ToString("00");
            }
        }

        private void checkBoxEndMonth_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEndMonth.Checked)
            {
                checkBoxEndDay.Checked = true;

                labelEndMonth.Text = "*";
                labelEndDay.Text = "*";
            }
            else
            {
                checkBoxEndDay.Checked = false;

                labelEndMonth.Text = m_endMonth.ToString("00");
                labelEndDay.Text = m_endDay.ToString("00");
            }
        }

        private void checkBoxEndDay_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxEndDay.Checked)
            {
                labelEndDay.Text = "*";
            }
            else
            {
                labelEndDay.Text = m_endDay.ToString("00");
            }
        }

        private void buttonOk_Click(object sender, EventArgs e)
        {
            

            if (tabControl.SelectedIndex == 0)
            {
                if (checkBoxAllYears.Checked)
                {
                    m_dataString = "*" + "-" + "*" + "-" + "*";
                    //m_dataString = "All-Dates";
                } else if (checkBoxAllMonths.Checked)
                {
                    m_dataString = m_year.ToString("0000") + "-" + "*" + "-" + "*";
                }
                else if (checkBoxAllDays.Checked)
                {
                    m_dataString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + "*";
                }
                else
                {

                    m_dataString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + m_day.ToString("00");
                }
            }
            else
            {
                string startDateString;
                string endDateString;
                if (checkBoxStartYear.Checked)
                {
                    startDateString = "*" + "-" + "*" + "-" + "*";
                    //m_dataString = "All-Dates";
                }
                else if (checkBoxStartMonth.Checked)
                {
                    startDateString = m_year.ToString("0000") + "-" + "*" + "-" + "*";
                }
                else if (checkBoxStartDay.Checked)
                {
                    startDateString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + "*";
                }
                else
                {

                    startDateString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + m_day.ToString("00");
                }

                if (checkBoxEndYear.Checked)
                {
                    endDateString = "*" + "-" + "*" + "-" + "*";
                    //m_dataString = "All-Dates";
                }
                else if (checkBoxEndMonth.Checked)
                {
                    endDateString = m_year.ToString("0000") + "-" + "*" + "-" + "*";
                }
                else if (checkBoxEndDay.Checked)
                {
                    endDateString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + "*";
                }
                else
                {

                    endDateString = m_year.ToString("0000") + "-" + m_month.ToString("00") + "-" + m_day.ToString("00");
                }


                m_dataString = startDateString + "+" + endDateString;

            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void buttonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        public string DateString
        {
            get { return m_dataString; }
        }
    }
}
