namespace Scientific_calculator
{
    partial class Front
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Front));
            panel1 = new Panel();
            LblWhoAmI = new Label();
            label9 = new Label();
            panel3 = new Panel();
            LblSkewnessValue = new Label();
            label13 = new Label();
            LblSkewness = new Label();
            label10 = new Label();
            LblStandardDeviation = new Label();
            label8 = new Label();
            LblAnswer = new Label();
            LblVariance = new Label();
            label5 = new Label();
            LblMode = new Label();
            label7 = new Label();
            LblMedian = new Label();
            label6 = new Label();
            LblMean = new Label();
            label3 = new Label();
            panel2 = new Panel();
            LblSum = new Label();
            BtnClear = new Button();
            label11 = new Label();
            panel4 = new Panel();
            BtnSkewness = new Button();
            BtnStandardDeviation = new Button();
            BtnVariance = new Button();
            BtnMode = new Button();
            BtnMedian = new Button();
            BtnCalcMean = new Button();
            label4 = new Label();
            label1 = new Label();
            TxtNumberOfValues = new TextBox();
            LblValueNo = new Label();
            TxtValue = new TextBox();
            label2 = new Label();
            toolTip1 = new ToolTip(components);
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.Transparent;
            panel1.Controls.Add(LblWhoAmI);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(624, 451);
            panel1.TabIndex = 0;
            // 
            // LblWhoAmI
            // 
            LblWhoAmI.AutoSize = true;
            LblWhoAmI.Font = new Font("Ink Free", 11.9999981F, FontStyle.Bold);
            LblWhoAmI.ForeColor = SystemColors.ControlLight;
            LblWhoAmI.Location = new Point(124, 195);
            LblWhoAmI.Name = "LblWhoAmI";
            LblWhoAmI.Size = new Size(84, 20);
            LblWhoAmI.TabIndex = 9;
            LblWhoAmI.Text = "Rookie_xR";
            toolTip1.SetToolTip(LblWhoAmI, "itz me");
            LblWhoAmI.Click += LblWhoAmI_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Ink Free", 11.9999981F, FontStyle.Bold);
            label9.ForeColor = SystemColors.ControlLight;
            label9.Location = new Point(33, 195);
            label9.Name = "label9";
            label9.Size = new Size(93, 20);
            label9.TabIndex = 8;
            label9.Text = "Created by";
            // 
            // panel3
            // 
            panel3.Controls.Add(LblSkewnessValue);
            panel3.Controls.Add(label13);
            panel3.Controls.Add(LblSkewness);
            panel3.Controls.Add(label10);
            panel3.Controls.Add(LblStandardDeviation);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(LblAnswer);
            panel3.Controls.Add(LblVariance);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(LblMode);
            panel3.Controls.Add(label7);
            panel3.Controls.Add(LblMedian);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(LblMean);
            panel3.Controls.Add(label3);
            panel3.Location = new Point(12, 24);
            panel3.Name = "panel3";
            panel3.Size = new Size(600, 160);
            panel3.TabIndex = 7;
            // 
            // LblSkewnessValue
            // 
            LblSkewnessValue.AutoSize = true;
            LblSkewnessValue.Location = new Point(147, 110);
            LblSkewnessValue.Name = "LblSkewnessValue";
            LblSkewnessValue.Size = new Size(0, 21);
            LblSkewnessValue.TabIndex = 15;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(5, 110);
            label13.Name = "label13";
            label13.Size = new Size(136, 21);
            label13.TabIndex = 14;
            label13.Text = "Skewness value:";
            // 
            // LblSkewness
            // 
            LblSkewness.AutoSize = true;
            LblSkewness.Location = new Point(120, 131);
            LblSkewness.Name = "LblSkewness";
            LblSkewness.Size = new Size(0, 21);
            LblSkewness.TabIndex = 13;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(26, 131);
            label10.Name = "label10";
            label10.Size = new Size(88, 21);
            label10.TabIndex = 12;
            label10.Text = "Skewness:";
            // 
            // LblStandardDeviation
            // 
            LblStandardDeviation.AutoSize = true;
            LblStandardDeviation.Location = new Point(176, 89);
            LblStandardDeviation.Name = "LblStandardDeviation";
            LblStandardDeviation.Size = new Size(0, 21);
            LblStandardDeviation.TabIndex = 11;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(5, 89);
            label8.Name = "label8";
            label8.Size = new Size(164, 21);
            label8.TabIndex = 10;
            label8.Text = "Standard Deviation:";
            // 
            // LblAnswer
            // 
            LblAnswer.AutoSize = true;
            LblAnswer.Font = new Font("Century Gothic", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            LblAnswer.Location = new Point(445, 125);
            LblAnswer.Name = "LblAnswer";
            LblAnswer.Size = new Size(26, 30);
            LblAnswer.TabIndex = 2;
            LblAnswer.Text = "0";
            LblAnswer.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LblVariance
            // 
            LblVariance.AutoSize = true;
            LblVariance.Location = new Point(97, 68);
            LblVariance.Name = "LblVariance";
            LblVariance.Size = new Size(0, 21);
            LblVariance.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(5, 68);
            label5.Name = "label5";
            label5.Size = new Size(86, 21);
            label5.TabIndex = 8;
            label5.Text = "Variance:";
            // 
            // LblMode
            // 
            LblMode.AutoSize = true;
            LblMode.Location = new Point(70, 47);
            LblMode.Name = "LblMode";
            LblMode.Size = new Size(0, 21);
            LblMode.TabIndex = 6;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(5, 47);
            label7.Name = "label7";
            label7.Size = new Size(59, 21);
            label7.TabIndex = 5;
            label7.Text = "Mode:";
            // 
            // LblMedian
            // 
            LblMedian.AutoSize = true;
            LblMedian.Location = new Point(85, 26);
            LblMedian.Name = "LblMedian";
            LblMedian.Size = new Size(0, 21);
            LblMedian.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(5, 26);
            label6.Name = "label6";
            label6.Size = new Size(74, 21);
            label6.TabIndex = 3;
            label6.Text = "Median:";
            // 
            // LblMean
            // 
            LblMean.AutoSize = true;
            LblMean.Location = new Point(70, 5);
            LblMean.Name = "LblMean";
            LblMean.Size = new Size(0, 21);
            LblMean.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(5, 5);
            label3.Name = "label3";
            label3.Size = new Size(59, 21);
            label3.TabIndex = 0;
            label3.Text = "Mean:";
            // 
            // panel2
            // 
            panel2.Controls.Add(LblSum);
            panel2.Controls.Add(BtnClear);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(label1);
            panel2.Controls.Add(TxtNumberOfValues);
            panel2.Controls.Add(LblValueNo);
            panel2.Controls.Add(TxtValue);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(12, 226);
            panel2.Name = "panel2";
            panel2.Size = new Size(600, 213);
            panel2.TabIndex = 6;
            // 
            // LblSum
            // 
            LblSum.AutoSize = true;
            LblSum.Location = new Point(424, 54);
            LblSum.Name = "LblSum";
            LblSum.Size = new Size(0, 21);
            LblSum.TabIndex = 13;
            // 
            // BtnClear
            // 
            BtnClear.Location = new Point(510, 15);
            BtnClear.Name = "BtnClear";
            BtnClear.Size = new Size(75, 30);
            BtnClear.TabIndex = 8;
            BtnClear.Text = "Clear";
            toolTip1.SetToolTip(BtnClear, "Clear current data.");
            BtnClear.UseVisualStyleBackColor = true;
            BtnClear.Click += BtnClear_Click;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(371, 54);
            label11.Name = "label11";
            label11.Size = new Size(47, 21);
            label11.TabIndex = 12;
            label11.Text = "Sum:";
            // 
            // panel4
            // 
            panel4.Controls.Add(BtnSkewness);
            panel4.Controls.Add(BtnStandardDeviation);
            panel4.Controls.Add(BtnVariance);
            panel4.Controls.Add(BtnMode);
            panel4.Controls.Add(BtnMedian);
            panel4.Controls.Add(BtnCalcMean);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(3, 86);
            panel4.Name = "panel4";
            panel4.Size = new Size(594, 123);
            panel4.TabIndex = 6;
            // 
            // BtnSkewness
            // 
            BtnSkewness.Location = new Point(39, 77);
            BtnSkewness.Name = "BtnSkewness";
            BtnSkewness.Size = new Size(242, 38);
            BtnSkewness.TabIndex = 10;
            BtnSkewness.Text = "Skewness of the dataset";
            toolTip1.SetToolTip(BtnSkewness, "Find the skewness of dataset");
            BtnSkewness.UseVisualStyleBackColor = true;
            BtnSkewness.Click += BtnSkewness_Click;
            // 
            // BtnStandardDeviation
            // 
            BtnStandardDeviation.Location = new Point(383, 33);
            BtnStandardDeviation.Name = "BtnStandardDeviation";
            BtnStandardDeviation.Size = new Size(170, 38);
            BtnStandardDeviation.TabIndex = 9;
            BtnStandardDeviation.Text = "Standard Deviation";
            toolTip1.SetToolTip(BtnStandardDeviation, "Find the standard deviation.");
            BtnStandardDeviation.UseVisualStyleBackColor = true;
            BtnStandardDeviation.Click += BtnStandardDeviation_Click;
            // 
            // BtnVariance
            // 
            BtnVariance.Location = new Point(287, 33);
            BtnVariance.Name = "BtnVariance";
            BtnVariance.Size = new Size(90, 38);
            BtnVariance.TabIndex = 8;
            BtnVariance.Text = "Variance";
            toolTip1.SetToolTip(BtnVariance, "Calculate the Variance.");
            BtnVariance.UseVisualStyleBackColor = true;
            BtnVariance.Click += BtnVariance_Click;
            // 
            // BtnMode
            // 
            BtnMode.Location = new Point(206, 33);
            BtnMode.Name = "BtnMode";
            BtnMode.Size = new Size(75, 38);
            BtnMode.TabIndex = 7;
            BtnMode.Text = "Mode";
            toolTip1.SetToolTip(BtnMode, "Calculate the Mode.");
            BtnMode.UseVisualStyleBackColor = true;
            BtnMode.Click += BtnMode_Click;
            // 
            // BtnMedian
            // 
            BtnMedian.Location = new Point(120, 33);
            BtnMedian.Name = "BtnMedian";
            BtnMedian.Size = new Size(80, 38);
            BtnMedian.TabIndex = 6;
            BtnMedian.Text = "Median";
            toolTip1.SetToolTip(BtnMedian, "Calculate the median.");
            BtnMedian.UseVisualStyleBackColor = true;
            BtnMedian.Click += BtnMedian_Click;
            // 
            // BtnCalcMean
            // 
            BtnCalcMean.Location = new Point(39, 33);
            BtnCalcMean.Name = "BtnCalcMean";
            BtnCalcMean.Size = new Size(75, 38);
            BtnCalcMean.TabIndex = 5;
            BtnCalcMean.Text = "Mean";
            toolTip1.SetToolTip(BtnCalcMean, "Calculate Mean.");
            BtnCalcMean.UseVisualStyleBackColor = true;
            BtnCalcMean.Click += BtnCalcMean_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(17, 9);
            label4.Name = "label4";
            label4.Size = new Size(120, 21);
            label4.TabIndex = 2;
            label4.Text = "Calculate the;";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(20, 21);
            label1.Name = "label1";
            label1.Size = new Size(155, 21);
            label1.TabIndex = 1;
            label1.Text = "Number of values: ";
            // 
            // TxtNumberOfValues
            // 
            TxtNumberOfValues.Location = new Point(181, 18);
            TxtNumberOfValues.Name = "TxtNumberOfValues";
            TxtNumberOfValues.Size = new Size(147, 27);
            TxtNumberOfValues.TabIndex = 0;
            TxtNumberOfValues.Text = "0";
            TxtNumberOfValues.TextAlign = HorizontalAlignment.Right;
            toolTip1.SetToolTip(TxtNumberOfValues, "How many values in your dataset that need to do calculations.");
            TxtNumberOfValues.MouseClick += TxtNumberOfValues_MouseClick;
            // 
            // LblValueNo
            // 
            LblValueNo.AutoSize = true;
            LblValueNo.Location = new Point(90, 54);
            LblValueNo.Name = "LblValueNo";
            LblValueNo.Size = new Size(0, 21);
            LblValueNo.TabIndex = 4;
            // 
            // TxtValue
            // 
            TxtValue.Location = new Point(181, 51);
            TxtValue.Name = "TxtValue";
            TxtValue.Size = new Size(147, 27);
            TxtValue.TabIndex = 2;
            TxtValue.Text = "0";
            TxtValue.TextAlign = HorizontalAlignment.Right;
            toolTip1.SetToolTip(TxtValue, "Enter each value.");
            TxtValue.MouseClick += TxtValue_MouseClick;
            TxtValue.KeyDown += TxtValue_KeyDown;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(20, 54);
            label2.Name = "label2";
            label2.Size = new Size(64, 21);
            label2.TabIndex = 3;
            label2.Text = "Value: ";
            // 
            // Front
            // 
            AutoScaleDimensions = new SizeF(9F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(624, 451);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Margin = new Padding(4);
            Name = "Front";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Calculator for Statistics";
            TransparencyKey = Color.LightGray;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label2;
        private TextBox TxtValue;
        private Label label1;
        private TextBox TxtNumberOfValues;
        private Label LblValueNo;
        private Panel panel3;
        private Label LblMean;
        private Label label3;
        private Panel panel2;
        private Button BtnCalcMean;
        private Panel panel4;
        private Button BtnMode;
        private Button BtnMedian;
        private Label label4;
        private Label LblAnswer;
        private Button BtnClear;
        private Label LblMedian;
        private Label label6;
        private Label LblMode;
        private Label label7;
        private Label LblVariance;
        private Label label5;
        private Button BtnVariance;
        private Label label8;
        private Button BtnStandardDeviation;
        private Label LblStandardDeviation;
        private ToolTip toolTip1;
        private Label LblWhoAmI;
        private Label label9;
        private Label LblSum;
        private Label label11;
        private Button BtnSkewness;
        private Label LblSkewnessValue;
        private Label label13;
        private Label LblSkewness;
        private Label label10;
    }
}