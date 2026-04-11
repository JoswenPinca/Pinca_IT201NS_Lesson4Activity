using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Pinca_IT201NS_Lesson4Activity
{
    public partial class Form1 : Form
    {
        private string picpath;
        private Double basic_netincome = 0.00,
            basic_numhrs = 0.00,
            basic_rate = 0.00,
            hono_netincome = 0.00,
            hono_numhrs = 0.00,
            hono_rate = 0.00,
            other_netincome = 0.00,
            other_numhrs = 0.00,
            other_rate = 0.00;

        private Double netincome = 0.00,
            grossincome = 0.00,
            sss_contrib = 0.00,
            pagibig_contrib = 0.00,
            philhealth_contrib = 0.00,
            tax_contrib = 0.00;

        private void button3_Click(object sender, EventArgs e)
        {
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            middlenameTxtbox.Clear();
            surnameTxtbox.Clear();
            civilStatusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();
            basic_netincomeTxtbox.Clear();
            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            hono_netincomeTxtbox.Clear();
            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            other_netincomeTxtbox.Clear();
            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            net_incomeTxtbox.Clear();
            gross_incomeTxtbox.Clear();
            sss_contribTxtbox.Text = "0.00";
            pagibig_contribTxtbox.Text = "0.00";
            philhealth_contribTxtbox.Text = "0.00";
            tax_contribTxtbox.Text = "0.00";
            sss_loanTxtbox.Text = "0.00";
            pagibig_loanTxtbox.Text = "0.00";
            FSD_depositTxtbox.Text = "0.00";
            FS_loanTxtbox.Text = "0.00";
            sal_loanTxtbox.Text = "0.00";
            others_loanCombo.SelectedItem = -1;
            otherLoanTxtbox.Text = "0.00";
            emp_nuTxtbox.Focus();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            emp_nuTxtbox.Clear();
            firstnameTxtbox.Clear();
            middlenameTxtbox.Clear();
            surnameTxtbox.Clear();
            civilStatusTxtbox.Clear();
            desigTxtbox.Clear();
            numDependentTxtbox.Clear();
            empStatusTxtbox.Clear();
            DeptNameTxtbox.Clear();
            basic_netincomeTxtbox.Clear();
            basic_numhrsTxtbox.Clear();
            basic_rateTxtbox.Clear();
            hono_netincomeTxtbox.Clear();
            hono_numhrsTxtbox.Clear();
            hono_rateTxtbox.Clear();
            other_netincomeTxtbox.Clear();
            other_numhrsTxtbox.Clear();
            other_rateTxtbox.Clear();
            net_incomeTxtbox.Clear();
            gross_incomeTxtbox.Clear();
            sss_contribTxtbox.Text = "0.00";
            pagibig_contribTxtbox.Text = "0.00";
            philhealth_contribTxtbox.Text = "0.00";
            tax_contribTxtbox.Text = "0.00";
            sss_loanTxtbox.Text = "0.00";
            pagibig_loanTxtbox.Text = "0.00";
            FSD_depositTxtbox.Text = "0.00";
            FS_loanTxtbox.Text = "0.00";
            sal_loanTxtbox.Text = "0.00";
            others_loanCombo.SelectedItem = -1;
            otherLoanTxtbox.Text = "0.00";
            emp_nuTxtbox.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void basic_netincomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void hono_netincomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }

        private void other_netincomeTxtbox_TextChanged(object sender, EventArgs e)
        {

        }
        private void basic_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (basic_numhrsTxtbox.Text == "")
            {
                ;
            }
            else
            {

                try
                {
                    basic_numhrs = Double.Parse(basic_numhrsTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    basic_numhrsTxtbox.Clear();
                    basic_numhrsTxtbox.Focus();
                }
                basic_netincome = basic_numhrs * basic_rate;
                basic_netincomeTxtbox.Text = basic_netincome.ToString("n");
            }
        }

        private void basic_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (basic_rateTxtbox.Text == "")
            {
                ;
            }
            else
            {
                try
                {
                    basic_rate = Convert.ToDouble(basic_rateTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    basic_rateTxtbox.Clear();
                    basic_rateTxtbox.Focus();
                }
                basic_netincome = basic_numhrs * basic_rate;
                basic_netincomeTxtbox.Text = basic_netincome.ToString("n");
            }
        }

        private void hono_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (hono_rateTxtbox.Text == "")
            {
                ;
            }
            else
            {
                try
                {
                    hono_rate = Convert.ToDouble(hono_rateTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    hono_rateTxtbox.Clear();
                    hono_rateTxtbox.Focus();
                }
                hono_netincome = hono_numhrs * hono_rate;
                hono_netincomeTxtbox.Text = hono_netincome.ToString("n");
            }
        }

        private void other_rateTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (other_rateTxtbox.Text == "")
            {
                ;
            }
            else
            {
                try
                {
                    other_rate = Convert.ToDouble(other_rateTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    other_rateTxtbox.Clear();
                    other_rateTxtbox.Focus();

                }
                other_netincome = other_numhrs * other_rate;
                other_netincomeTxtbox.Text = other_netincome.ToString();
                grossincome = basic_netincome + hono_netincome + other_netincome;
                gross_incomeTxtbox.Text = grossincome.ToString("n");
            }
        }

        private void hono_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (hono_numhrsTxtbox.Text == "")
            {
                ;
            }
            else
            {
                try
                {
                    hono_numhrs = Convert.ToDouble(hono_numhrsTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    hono_numhrsTxtbox.Clear();
                    hono_numhrsTxtbox.Focus();
                }
                hono_netincome = hono_numhrs * hono_rate;
                hono_netincomeTxtbox.Text = hono_netincome.ToString("n");
            }
        }

        private void other_numhrsTxtbox_TextChanged(object sender, EventArgs e)
        {
            if (other_numhrsTxtbox.Text == "")
            {
                ;
            }
            else
            {
                try
                {
                    other_numhrs = Convert.ToDouble(other_numhrsTxtbox.Text);
                }
                catch (Exception)
                {
                    MessageBox.Show("Input is Invalid");
                    other_numhrsTxtbox.Clear();
                    other_numhrsTxtbox.Focus();

                }
                other_netincome = other_numhrs * other_rate;
                other_netincomeTxtbox.Text = other_netincome.ToString();
                grossincome = basic_netincome + hono_netincome + other_netincome;
                gross_incomeTxtbox.Text = grossincome.ToString("n");
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Activity5_PrintFrm print1 = new Activity5_PrintFrm();
            print1.priDisplayListbox.Items.AddRange(this.payslip_viewlistbox.Items);
            print1.Show();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            payslip_viewlistbox.Items.Clear();
            payslip_viewlistbox.Items.Add("Employee Number:         " + emp_nuTxtbox.Text);
            payslip_viewlistbox.Items.Add("Firstname:               " + firstnameTxtbox.Text);
            payslip_viewlistbox.Items.Add("Middlename:              " + middlenameTxtbox.Text);
            payslip_viewlistbox.Items.Add("Surname:                 " + surnameTxtbox.Text);
            payslip_viewlistbox.Items.Add("Designation:             " + desigTxtbox.Text);
            payslip_viewlistbox.Items.Add("Employee Status:         " + civilStatusTxtbox.Text);
            payslip_viewlistbox.Items.Add("Department:              " + DeptNameTxtbox.Text);
            payslip_viewlistbox.Items.Add("Pay Date:                " + paydateDatePicker.Text);
            payslip_viewlistbox.Items.Add("-----------------------------------------------------------------");
            payslip_viewlistbox.Items.Add("BP Num. of Hrs:          " + "P" + basic_numhrsTxtbox.Text);
            payslip_viewlistbox.Items.Add("BP Rate / HR.:           " + "P" + payslip_viewlistbox.Text);
            payslip_viewlistbox.Items.Add("Basic Pay Income:        " + "P" + basic_netincomeTxtbox.Text);
            payslip_viewlistbox.Items.Add("");
            payslip_viewlistbox.Items.Add("HI Num. of Hrs:          " + "P" + hono_numhrsTxtbox.Text);
            payslip_viewlistbox.Items.Add("HI Rate / HR.:           " + "P" + hono_rateTxtbox.Text);
            payslip_viewlistbox.Items.Add("Honorarium Income:       " + "P" + hono_netincomeTxtbox.Text);
            payslip_viewlistbox.Items.Add("");
            payslip_viewlistbox.Items.Add("OTI Num. of Hrs:         " + "P" + other_numhrsTxtbox.Text);
            payslip_viewlistbox.Items.Add("OTI Rate / HR.:          " + "P" + other_rateTxtbox.Text);
            payslip_viewlistbox.Items.Add("Other Income:            " + "P" + other_netincomeTxtbox.Text);
            payslip_viewlistbox.Items.Add("----------------------------------------------------------------");
            payslip_viewlistbox.Items.Add("SSS Contribution:        " + "P" + sss_contribTxtbox.Text);
            payslip_viewlistbox.Items.Add("Philhealth Contribution: " + "P" + philhealth_contribTxtbox.Text);
            payslip_viewlistbox.Items.Add("Pagibig Contribution:    " + "P" + pagibig_contribTxtbox.Text);
            payslip_viewlistbox.Items.Add("Tax Contribution:        " + "P" + tax_contribTxtbox.Text);
            payslip_viewlistbox.Items.Add("SSS Loan:                " + "P" + sss_loanTxtbox.Text);
            payslip_viewlistbox.Items.Add("Pagibig Loan:            " + "P" + pagibig_loanTxtbox.Text);
            payslip_viewlistbox.Items.Add("Faculty Savings Deposit: " + "P" + FSD_depositTxtbox.Text);
            payslip_viewlistbox.Items.Add("Faculty Savings Loan:    " + "P" + FS_loanTxtbox.Text);
            payslip_viewlistbox.Items.Add("Salary Loan:             " + "P" + sal_loanTxtbox.Text);
            payslip_viewlistbox.Items.Add("Other Loan:              " + "P" + otherLoanTxtbox.Text);
            payslip_viewlistbox.Items.Add("----------------------------------------------------------------");
            payslip_viewlistbox.Items.Add("Total Deduction:         " + "P" + total_deducTxtbox.Text);
            payslip_viewlistbox.Items.Add("Gross Income:            " + "P" + gross_incomeTxtbox.Text);
            payslip_viewlistbox.Items.Add("Next Income:             " + "P" + net_incomeTxtbox.Text);
        }

        private void payslip_viewListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private Double sss_loan = 0.00,
            pagibig_loan = 0.00,
            salary_loan = 0.00,
            salary_savings = 0.00,
            faculty_sav_loan = 0.00,
            other_deduction = 0.00,
            total_deduction = 0.00,
            total_contrib = 0.00,
            total_loan = 0.00;

        private bool TxtboxCheckEmpty(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    if (string.IsNullOrWhiteSpace(textBox.Text))
                    {
                        textBox.Focus();
                        MessageBox.Show("There are 1 or more fields that are empty.");
                        return true;
                    }
                }
            }
            return false;
        }
        private bool TxtboxCheckWrongValue(GroupBox groupBox)
        {
            foreach (Control control in groupBox.Controls)
            {
                if (control is System.Windows.Forms.TextBox textBox)
                {
                    double result;
                    if (double.TryParse(textBox.Text, out result))
                    {
                        ;
                    }
                    else
                    {
                        textBox.Focus();
                        MessageBox.Show("There are 1 or more fields that have invalid input.");
                        return true;
                    }
                }
            }
            return false;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            grossincome = basic_netincome + hono_netincome + other_netincome;
            gross_incomeTxtbox.Text = grossincome.ToString("n2");
        
            if (grossincome <= 0)
            {
                sss_contrib = 0;
                philhealth_contrib = 0;
                pagibig_contrib = 0;
                tax_contrib = 0;
            }
            else
            {
                if (grossincome < 5250)
                {
                    sss_contrib = 250.00;
                }
                else if (grossincome >= 34750)
                {
                    sss_contrib = 1750.00;
                }
                else
                {
                    double step = Math.Floor((grossincome - 5250) / 500);
                    double msc = 5500 + (step * 500);
                    sss_contrib = msc * 0.05;
                }
        
                if (grossincome <= 10000)
                {
                    philhealth_contrib = 250.00;
                }
                else if (grossincome >= 100000)
                {
                    philhealth_contrib = 2500.00;
                }
                else
                {
                    philhealth_contrib = (grossincome * 0.05) / 2;
                }
        
                pagibig_contrib = (grossincome > 10000) ? 200.00 : (grossincome * 0.02);
                double monthlyTaxable = grossincome - (sss_contrib + philhealth_contrib + pagibig_contrib);
                double annualTaxable = monthlyTaxable * 12;
                double annualTax = 0;
        
                if (annualTaxable <= 250000)
                {
                    annualTax = 0;
                }
                else if (annualTaxable <= 400000)
                {
                    annualTax = (annualTaxable - 250000) * 0.15;
                }
                else if (annualTaxable <= 800000)
                {
                    annualTax = 22500 + ((annualTaxable - 400000) * 0.20);
                }
                else if (annualTaxable <= 2000000)
                {
                    annualTax = 102500 + ((annualTaxable - 800000) * 0.25);
                }
                else if (annualTaxable <= 8000000)
                {
                    annualTax = 402500 + ((annualTaxable - 2000000) * 0.30);
                }
                else
                {
                    annualTax = 2202500 + ((annualTaxable - 8000000) * 0.35);
                }
                tax_contrib = annualTax / 12;
            }
            sss_contribTxtbox.Text = sss_contrib.ToString("n2");
            philhealth_contribTxtbox.Text = philhealth_contrib.ToString("n2");
            pagibig_contribTxtbox.Text = pagibig_contrib.ToString("n2");
            tax_contribTxtbox.Text = tax_contrib.ToString("n2");
        
            try
            {
                sss_loan = string.IsNullOrWhiteSpace(sss_loanTxtbox.Text) ? 0 : Convert.ToDouble(sss_loanTxtbox.Text);
                pagibig_loan = string.IsNullOrWhiteSpace(pagibig_loanTxtbox.Text) ? 0 : Convert.ToDouble(pagibig_loanTxtbox.Text);
                salary_loan = string.IsNullOrWhiteSpace(sal_loanTxtbox.Text) ? 0 : Convert.ToDouble(sal_loanTxtbox.Text);
                faculty_sav_loan = string.IsNullOrWhiteSpace(FS_loanTxtbox.Text) ? 0 : Convert.ToDouble(FS_loanTxtbox.Text);
                salary_savings = string.IsNullOrWhiteSpace(FSD_depositTxtbox.Text) ? 0 : Convert.ToDouble(FSD_depositTxtbox.Text);
                other_deduction = string.IsNullOrWhiteSpace(otherLoanTxtbox.Text) ? 0 : Convert.ToDouble(otherLoanTxtbox.Text);
            }
            catch (Exception)
            {
                if (TxtboxCheckEmpty(this.groupBox6) || TxtboxCheckWrongValue(this.groupBox6))
                {
                    return; 
                }
            }
        
            total_contrib = sss_contrib + pagibig_contrib + philhealth_contrib + tax_contrib;
            total_loan = sss_loan + pagibig_loan + salary_loan + faculty_sav_loan + salary_savings + other_deduction;
            total_deduction = total_contrib + total_loan;
            total_deducTxtbox.Text = total_deduction.ToString("n2");
            netincome = grossincome - total_deduction;
            net_incomeTxtbox.Text = netincome.ToString("n2");
        }
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            basic_netincomeTxtbox.Enabled = false;
            hono_netincomeTxtbox.Enabled = false;
            other_netincomeTxtbox.Enabled = false;
            net_incomeTxtbox.Enabled = false;
            gross_incomeTxtbox.Enabled = false;
            total_deducTxtbox.Enabled = false;
            sss_contribTxtbox.ReadOnly = true;
            pagibig_contribTxtbox.ReadOnly = true;
            philhealth_contribTxtbox.ReadOnly = true;
            tax_contribTxtbox.ReadOnly = true;
            sss_contribTxtbox.Text = "0.00";
            pagibig_contribTxtbox.Text = "0.00";
            philhealth_contribTxtbox.Text = "0.00";
            tax_contribTxtbox.Text = "0.00";
            sss_loanTxtbox.Text = "0.00";
            pagibig_loanTxtbox.Text = "0.00";
            FSD_depositTxtbox.Text = "0.00";
            FS_loanTxtbox.Text = "0.00";
            sal_loanTxtbox.Text = "0.00";
            otherLoanTxtbox.Text = "0.00";
            others_loanCombo.Text = "Select other deduction";
            others_loanCombo.Items.Add("Other 1");
            others_loanCombo.Items.Add("Other 2");
            others_loanCombo.Items.Add("Other 3");
            others_loanCombo.Items.Add("Other 4");
            picpathTxtbox.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void groupBox6_Enter(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image File │ *.gif; *.jpg; *.png; *.bmp";
            openFileDialog.Title = "Select Employee Picture";
            openFileDialog.ShowDialog();
            picpath = openFileDialog.FileName;
            picpathTxtbox.Text = picpath;
            pictureBox1.Image = Image.FromFile(openFileDialog.FileName);
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
