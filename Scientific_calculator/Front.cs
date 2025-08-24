using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Scientific_calculator
{
    public partial class Front : Form
    {
        public Front()
        {
            InitializeComponent();
        }

        private int size = 0;
        private double sum = 0;
        private double mean = 0;
        private double median = 0;
        private int currentIndex = 0;

        private void TxtValue_MouseClick(object sender, MouseEventArgs e)
        {
            try
            {
                size = Convert.ToInt32(TxtNumberOfValues.Text);
                currentIndex = 0;
                sum = 0;
                dataSet.Clear();
                LblValueNo.Text = "Value #0";

                LblAnswer.Text = 0.ToString();
                TxtValue.Text = string.Empty;
                currentIndex = 0;
                LblMean.Text = "Didn't calculate yet.";
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter a valid number for the size.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TxtNumberOfValues_MouseClick(object sender, MouseEventArgs e)
        {
            TxtNumberOfValues.Text = string.Empty;
        }

        private void TxtValue_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (currentIndex < size)
                {
                    try
                    {
                        double xValue = Convert.ToDouble(TxtValue.Text);
                        sum += xValue;
                        dataSet.Add(xValue);
                        currentIndex++;

                        LblValueNo.Text = $"Value #{currentIndex}";

                        TxtValue.Text = string.Empty;

                        if (currentIndex == size)
                        {
                            MessageBox.Show($"Input complete! Total sum: {sum}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LblSum.Text = sum.ToString();
                        }
                    }
                    catch (FormatException)
                    {
                        MessageBox.Show("Please enter a valid number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("All values have already been entered.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void Calc_Mean()
        {
            mean = sum / size;
            LblMean.Text = mean.ToString();
            LblAnswer.Text = $"{mean:F2}";
        }


        private readonly List<double> dataSet = [];
        private void Calc_Median()
        {
            if (dataSet.Count == 0)
            {
                MessageBox.Show("No data available to calculate median.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            dataSet.Sort();

            int size = dataSet.Count;

            if (size % 2 == 1)
            {
                median = dataSet[size / 2];
            }
            else
            {
                median = (dataSet[(size / 2) - 1] + dataSet[size / 2]) / 2.0;
            }
            LblMedian.Text = median.ToString();
            LblAnswer.Text = $"{median}";
        }

        private void Calc_Mode()
        {
            if (dataSet.Count == 0)
            {
                LblMode.Text = "No data to calculate mode.";
                return;
            }

            var groupedData = dataSet.GroupBy(x => x)
                                     .OrderByDescending(g => g.Count())
                                     .ToList();

            int maxFrequency = groupedData.First().Count();

            var modes = groupedData.Where(g => g.Count() == maxFrequency)
                                   .Select(g => g.Key)
                                   .ToList();

            bool noMode = groupedData.All(g => g.Count() == maxFrequency);

            if (noMode)
            {
                LblMode.Text = "No mode: All values occur equally.";
                LblAnswer.Text = "No Mode.";
                return;
            }

            if (modes.Count > 1)
            {
                LblMode.Text = $"{string.Join(", ", modes)} (Frequency: {maxFrequency})";
                LblAnswer.Text = $"{string.Join(", ", modes)} (Frequency: {maxFrequency}:F2)";
            }
            else
            {
                LblMode.Text = $"{modes.First()} (Frequency: {maxFrequency})";
                LblAnswer.Text = $"{modes.First()} (Frequency: {maxFrequency}:F2)";
            }
        }

        private void Calc_Variance()
        {
            if (dataSet.Count < 2)
            {
                LblVariance.Text = "Not enough data to calculate variance (at least 2 values required).";
                return;
            }

            double mean = dataSet.Average();

            double sumOfSquares = dataSet.Sum(x => Math.Pow(x - mean, 2));

            double sampleVariance = sumOfSquares / (dataSet.Count - 1);

            LblVariance.Text = $"{sampleVariance:F2}";
            LblAnswer.Text = $"{sampleVariance:F2}";
        }

        private void Calc_StandardDeviation()
        {
            if (dataSet.Count < 2)
            {
                LblStandardDeviation.Text = "Not enough data to calculate standard deviation (at least 2 values required).";
                return;
            }

            double mean = dataSet.Average();

            double sumOfSquares = dataSet.Sum(x => Math.Pow(x - mean, 2));

            double sampleVariance = sumOfSquares / (dataSet.Count - 1);

            double standardDeviation = Math.Sqrt(sampleVariance);

            LblStandardDeviation.Text = $"{standardDeviation:F2}";
            LblAnswer.Text = $"{standardDeviation:F2}";
        }

        private void Calc_Skewness()
        {
            if (dataSet.Count < 3)
            {
                LblSkewness.Text = "Not enough data to calculate skewness (at least 3 values required).";
                return;
            }

            double mean = dataSet.Average();

            double sumOfSquares = dataSet.Sum(x => Math.Pow(x - mean, 2));
            double standardDeviation = Math.Sqrt(sumOfSquares / (dataSet.Count - 1));

            double skewness = dataSet
                .Sum(x => Math.Pow((x - mean) / standardDeviation, 3))
                * (dataSet.Count / ((dataSet.Count - 1.0) * (dataSet.Count - 2.0)));

            LblSkewnessValue.Text = $"{skewness:F2}";
            if (skewness > 0)
            {
                LblSkewness.Text = "Positive";
                LblAnswer.Text = "Positive";
            }
            else if (skewness < 0)
            {
                LblSkewness.Text = "Negetive";
                LblAnswer.Text = "Negetive";
            }
            else
            {
                LblSkewness.Text = "Symmetric";
                LblAnswer.Text = "Symmetric";
            }
        }


        private void BtnClear_Click(object sender, EventArgs e)
        {
            currentIndex = 0;
            sum = 0;
            LblValueNo.Text = "Value #0";
            LblAnswer.Text = "0";
            TxtValue.Text = "0";
            TxtNumberOfValues.Text = "0";
            LblMean.Text = "0";
            LblMedian.Text = "0";
            LblMode.Text = "0";
            LblVariance.Text = "0";
            LblStandardDeviation.Text = "0";
            LblSum.Text = "0";
            LblSkewness.Text = "Symmetric";
            LblSkewnessValue.Text = "0";

        }


        private void BtnCalcMean_Click(object sender, EventArgs e)
        {
            Calc_Mean();
        }

        private void BtnMedian_Click(object sender, EventArgs e)
        {
            Calc_Median();
        }

        private void BtnMode_Click(object sender, EventArgs e)
        {
            Calc_Mode();
        }

        private void BtnVariance_Click(object sender, EventArgs e)
        {
            Calc_Variance();
        }

        private void BtnStandardDeviation_Click(object sender, EventArgs e)
        {
            Calc_StandardDeviation();
        }
        
        private void BtnSkewness_Click(object sender, EventArgs e)
        {
            Calc_Skewness();
        }

        private void LblWhoAmI_Click(object sender, EventArgs e)
        {
            string url = "https://www.instagram.com/itz_rookie_xr";
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
    }
}
