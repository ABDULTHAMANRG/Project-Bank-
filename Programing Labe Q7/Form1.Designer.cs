namespace Programing_Labe_Q7
{
    partial class Form1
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox_principal = new System.Windows.Forms.TextBox();
            this.textBox_time = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox_rate = new System.Windows.Forms.TextBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton_FixedDeposit = new System.Windows.Forms.RadioButton();
            this.radioButton_RecurringDeposit = new System.Windows.Forms.RadioButton();
            this.checkBox_SeniorCitizen = new System.Windows.Forms.CheckBox();
            this.button_Calculate = new System.Windows.Forms.Button();
            this.button_Clear = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.textBox_Profit = new System.Windows.Forms.TextBox();
            this.textBox_Amount = new System.Windows.Forms.TextBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 14F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(312, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(160, 29);
            this.label1.TabIndex = 0;
            this.label1.Text = "Samba Bank";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label2.Location = new System.Drawing.Point(34, 102);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(80, 23);
            this.label2.TabIndex = 1;
            this.label2.Text = "Principal";
            // 
            // textBox_principal
            // 
            this.textBox_principal.Location = new System.Drawing.Point(121, 100);
            this.textBox_principal.Name = "textBox_principal";
            this.textBox_principal.Size = new System.Drawing.Size(209, 24);
            this.textBox_principal.TabIndex = 2;
            // 
            // textBox_time
            // 
            this.textBox_time.Location = new System.Drawing.Point(478, 102);
            this.textBox_time.Name = "textBox_time";
            this.textBox_time.Size = new System.Drawing.Size(209, 24);
            this.textBox_time.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label3.Location = new System.Drawing.Point(421, 102);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 23);
            this.label3.TabIndex = 4;
            this.label3.Text = "Time";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label4.Location = new System.Drawing.Point(38, 164);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(48, 23);
            this.label4.TabIndex = 5;
            this.label4.Text = "Rate";
            // 
            // textBox_rate
            // 
            this.textBox_rate.Location = new System.Drawing.Point(121, 162);
            this.textBox_rate.Name = "textBox_rate";
            this.textBox_rate.ReadOnly = true;
            this.textBox_rate.Size = new System.Drawing.Size(209, 24);
            this.textBox_rate.TabIndex = 6;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton_RecurringDeposit);
            this.groupBox1.Controls.Add(this.radioButton_FixedDeposit);
            this.groupBox1.Font = new System.Drawing.Font("Tahoma", 11F);
            this.groupBox1.Location = new System.Drawing.Point(425, 162);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(213, 113);
            this.groupBox1.TabIndex = 7;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Account Type";
            // 
            // radioButton_FixedDeposit
            // 
            this.radioButton_FixedDeposit.AutoSize = true;
            this.radioButton_FixedDeposit.Location = new System.Drawing.Point(22, 23);
            this.radioButton_FixedDeposit.Name = "radioButton_FixedDeposit";
            this.radioButton_FixedDeposit.Size = new System.Drawing.Size(143, 27);
            this.radioButton_FixedDeposit.TabIndex = 0;
            this.radioButton_FixedDeposit.TabStop = true;
            this.radioButton_FixedDeposit.Text = "Fixed Deposit";
            this.radioButton_FixedDeposit.UseVisualStyleBackColor = true;
            // 
            // radioButton_RecurringDeposit
            // 
            this.radioButton_RecurringDeposit.AutoSize = true;
            this.radioButton_RecurringDeposit.Location = new System.Drawing.Point(22, 63);
            this.radioButton_RecurringDeposit.Name = "radioButton_RecurringDeposit";
            this.radioButton_RecurringDeposit.Size = new System.Drawing.Size(181, 27);
            this.radioButton_RecurringDeposit.TabIndex = 1;
            this.radioButton_RecurringDeposit.TabStop = true;
            this.radioButton_RecurringDeposit.Text = "Recurring Deposit";
            this.radioButton_RecurringDeposit.UseVisualStyleBackColor = true;
            // 
            // checkBox_SeniorCitizen
            // 
            this.checkBox_SeniorCitizen.AutoSize = true;
            this.checkBox_SeniorCitizen.Location = new System.Drawing.Point(61, 225);
            this.checkBox_SeniorCitizen.Name = "checkBox_SeniorCitizen";
            this.checkBox_SeniorCitizen.Size = new System.Drawing.Size(111, 21);
            this.checkBox_SeniorCitizen.TabIndex = 8;
            this.checkBox_SeniorCitizen.Text = "Senior Citizen";
            this.checkBox_SeniorCitizen.UseVisualStyleBackColor = true;
            // 
            // button_Calculate
            // 
            this.button_Calculate.Font = new System.Drawing.Font("Tahoma", 10F);
            this.button_Calculate.Location = new System.Drawing.Point(61, 277);
            this.button_Calculate.Name = "button_Calculate";
            this.button_Calculate.Size = new System.Drawing.Size(111, 31);
            this.button_Calculate.TabIndex = 9;
            this.button_Calculate.Text = "Calculate";
            this.button_Calculate.UseVisualStyleBackColor = true;
            this.button_Calculate.Click += new System.EventHandler(this.button_Calculate_Click);
            // 
            // button_Clear
            // 
            this.button_Clear.Font = new System.Drawing.Font("Tahoma", 10F);
            this.button_Clear.Location = new System.Drawing.Point(219, 277);
            this.button_Clear.Name = "button_Clear";
            this.button_Clear.Size = new System.Drawing.Size(111, 31);
            this.button_Clear.TabIndex = 10;
            this.button_Clear.Text = "Clear";
            this.button_Clear.UseVisualStyleBackColor = true;
            this.button_Clear.Click += new System.EventHandler(this.button_Clear_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label5.Location = new System.Drawing.Point(117, 356);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(53, 23);
            this.label5.TabIndex = 11;
            this.label5.Text = "Profit";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Tahoma", 11F);
            this.label6.Location = new System.Drawing.Point(421, 356);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 23);
            this.label6.TabIndex = 12;
            this.label6.Text = "Amount";
            // 
            // textBox_Profit
            // 
            this.textBox_Profit.Location = new System.Drawing.Point(176, 358);
            this.textBox_Profit.Name = "textBox_Profit";
            this.textBox_Profit.ReadOnly = true;
            this.textBox_Profit.Size = new System.Drawing.Size(209, 24);
            this.textBox_Profit.TabIndex = 13;
            // 
            // textBox_Amount
            // 
            this.textBox_Amount.Location = new System.Drawing.Point(502, 358);
            this.textBox_Amount.Name = "textBox_Amount";
            this.textBox_Amount.ReadOnly = true;
            this.textBox_Amount.Size = new System.Drawing.Size(209, 24);
            this.textBox_Amount.TabIndex = 14;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.textBox_Amount);
            this.Controls.Add(this.textBox_Profit);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.button_Clear);
            this.Controls.Add(this.button_Calculate);
            this.Controls.Add(this.checkBox_SeniorCitizen);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.textBox_rate);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.textBox_time);
            this.Controls.Add(this.textBox_principal);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox_principal;
        private System.Windows.Forms.TextBox textBox_time;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox_rate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton_RecurringDeposit;
        private System.Windows.Forms.RadioButton radioButton_FixedDeposit;
        private System.Windows.Forms.CheckBox checkBox_SeniorCitizen;
        private System.Windows.Forms.Button button_Calculate;
        private System.Windows.Forms.Button button_Clear;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox textBox_Profit;
        private System.Windows.Forms.TextBox textBox_Amount;
    }
}

