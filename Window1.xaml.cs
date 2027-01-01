using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using VMS.TPS.Common.Model.API;
using VMS.TPS.Common.Model.Types;

namespace PlanSum2Plan
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Window1 : Window
    {
        public ScriptContext scriptcontext;


        public Window1(ScriptContext scriptcontext)
        {
            InitializeComponent();
            this.scriptcontext = scriptcontext;
            AddComboList();
        }

        public class ComboboxItem
        {
            public string Text { get; set; }
            public object Value { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }

        private void AddComboList()
        {
            List<string> plansums = new List<string>() { };
            foreach (var ps in this.scriptcontext.PlanSumsInScope)
            {
                ComboboxItem item = new ComboboxItem();
                item.Text = ps.Course.Id + "\\" + ps.Id;
                List<string> vals = new List<string>() { };
                vals.Add(ps.Course.Id);
                vals.Add(ps.Id);
                item.Value = vals;
                this.comboBox1.Items.Add(item);
            }
            this.comboBox1.SelectedIndex = 0;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            CreatePlan();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void IsNameAvailable(object sender, TextChangedEventArgs e)
        {
            string currentName = this.TextBox1.Text;
            List<string> PlanNames = CollectPlanNames();

            if (PlanNames.Contains(currentName) || currentName.Length > 13 || currentName.Length < 1)
            {
                this.LabelSuccess.Content = "\u274C";
                this.LabelSuccess.Foreground = Brushes.Red;
                this.OKButton.IsEnabled = false;
            }
            else
            {
                this.LabelSuccess.Content = "\u2714";
                this.LabelSuccess.Foreground = Brushes.Green;
                this.OKButton.IsEnabled = true;
            }
        }

        private List<string> CollectPlanNames()
        {
            List<string> plannames = new List<string>() { };
            List<string> plansumname = (List<string>)((ComboboxItem)this.comboBox1.SelectedValue).Value;
            var plansum = this.scriptcontext.PlanSumsInScope.Single(ps => ps.Id == plansumname.ElementAt(1) & ps.Course.Id == plansumname.ElementAt(0));

            foreach (var plan in plansum.Course.PlanSetups)
            {
                plannames.Add(plan.Id);
            }
            return plannames;
        }

        private void CreatePlan()
        {
            List<string> plansumname = (List<string>)((ComboboxItem)this.comboBox1.SelectedValue).Value;
            var plansum = this.scriptcontext.PlanSumsInScope.Single(ps => (ps.Id == plansumname.ElementAt(1) & ps.Course.Id == plansumname.ElementAt(0)));

            ExternalPlanSetup planWithStrSet = (ExternalPlanSetup)plansum.PlanSetups.First(); // only for use with construction method

            ExternalPlanSetup tempPlan = (ExternalPlanSetup)null;
            try
            {
                tempPlan = plansum.Course.AddExternalPlanSetupAsVerificationPlan(plansum.StructureSet, planWithStrSet);

            }
            catch (Exception e)
            {
                MessageBox.Show("Cannot create plan " + this.TextBox1.Text + ".\n\n" + e.StackTrace, "Error");
                return;
            }

            double doseTextbox = ConvertTextToDouble(this.TextBox3.Text);
            if (Double.IsNaN(doseTextbox))
            {
                MessageBox.Show("Illegal dose per fraction.", "Error");
                return;
            }

            double numFractions = ConvertTextToDouble(this.TextBox2.Text);
            if (Double.IsNaN(numFractions))
            {
                MessageBox.Show("Illegal number of fractions.", "Error");
                return;
            }

            try
            {
                TransferDose(tempPlan, plansum);
            }
            catch (Exception f)
            {
                MessageBox.Show(f.Message + "\n" + f.StackTrace, "Error");
            }
            ExternalPlanSetup newPlan = (ExternalPlanSetup)plansum.Course.CopyPlanSetup(tempPlan);

            // Calculate dose difference to check consistency
            VVector maxPointPlanSum = plansum.Dose.DoseMax3DLocation;

            VVector originPlanSum = plansum.Dose.Origin;
            VVector originNewPlan = newPlan.Dose.Origin;

            DoseValue doseValueMaxPlanSum = plansum.Dose.GetDoseToPoint(maxPointPlanSum);
            DoseValue doseValueMaxNewPlan = newPlan.Dose.GetDoseToPoint(maxPointPlanSum);
            double doseMaxPlanSum = doseValueMaxPlanSum.Dose;
            double doseMaxNewPlan = doseValueMaxNewPlan.Dose;
            DoseValue.DoseUnit doseMaxPlanSumUnit = doseValueMaxPlanSum.Unit;
            DoseValue.DoseUnit doseMaxNewPlanUnit = doseValueMaxNewPlan.Unit;

            double sizePlanSum = plansum.Dose.XSize * plansum.Dose.YSize * plansum.Dose.ZSize;
            double sizeNewPlan = newPlan.Dose.XSize * newPlan.Dose.YSize * newPlan.Dose.ZSize;

            if (doseMaxNewPlanUnit == DoseValue.DoseUnit.Percent)
            {
                doseMaxNewPlan = doseMaxNewPlan * newPlan.TotalDose.Dose / 100.0;
            }

            // try to delete temporary plan
            if (plansum.Course.CanRemovePlanSetup(tempPlan))
            {
                plansum.Course.RemovePlanSetup(tempPlan);
            }
            // Set the name of the new plan
            newPlan.Id = this.TextBox1.Text;

            MessageBox.Show("The selected PlanSum was converted into a verification plan.\n\n" +
                "Max dose in PlanSum: " + doseMaxPlanSum + " " + doseMaxPlanSumUnit + "\n" +
                "Dose at the same point in the new plan: " + doseMaxNewPlan + " " + doseMaxPlanSumUnit + "\n" +
                "Dose origin error: " + (originNewPlan - originPlanSum).Length + " mm \n" +
                "Difference in number of voxels: " + (sizeNewPlan - sizePlanSum).ToString() + ".", "Message");
            this.Close();

        }

        private void TransferDose(ExternalPlanSetup newPlan, PlanSum plansum)
        {
            //int fractions = 1;
            double doseTextbox = ConvertTextToDouble(this.TextBox3.Text);
            int numFractions = (int)ConvertTextToDouble(this.TextBox2.Text);

            //DoseValue dosePerFraction = plansum.Dose.DoseMax3D;
            DoseValue dosePerFraction = new DoseValue(doseTextbox, DoseValue.DoseUnit.cGy);
            double treatPercentage = 1;

            newPlan.SetPrescription(numFractions, dosePerFraction, treatPercentage);

            newPlan.PlanNormalizationValue = 100;

            EvaluationDose evalDose = newPlan.CopyEvaluationDose(plansum.Dose);

            double maxNewDoseVal = GetMaxDoseVal(evalDose, newPlan);
            double maxOldDoseVal = GetMaxDosePlanSumVal(plansum.Dose);

            int[,,] doseMatrix = GetDoseVoxelsFromDose(evalDose);

            double scaling = maxOldDoseVal / maxNewDoseVal;

            int Xsize = evalDose.XSize;
            int Ysize = evalDose.YSize;
            int Zsize = evalDose.ZSize;

            for (int k = 0; k < Zsize; k++)
            {
                int[,] plane = new int[Xsize, Ysize];
                for (int i = 0; i < Xsize; i++)
                {
                    for (int j = 0; j < Ysize; j++)
                    {
                        plane[i, j] = (int)(doseMatrix[k, i, j] * scaling);
                    }
                }
                evalDose.SetVoxels(k, plane);
            }
        }

        public double GetMaxDoseVal(Dose dose, ExternalPlanSetup plan)
        {
            DoseValue maxDose = dose.DoseMax3D;
            double maxDoseVal = maxDose.Dose;

            if (maxDose.IsRelativeDoseValue)
            {
                if (plan.TotalDose.Unit == DoseValue.DoseUnit.cGy)
                {
                    maxDoseVal = maxDoseVal * plan.TotalDose.Dose / 10000.0;
                }
                else
                {
                    maxDoseVal = maxDoseVal * plan.TotalDose.Dose / 100.0;
                }
            }

            if (maxDose.Unit == DoseValue.DoseUnit.cGy)
            {
                maxDoseVal = maxDoseVal / 100.0;
            }
            return maxDoseVal;
        }

        public double GetMaxDosePlanSumVal(Dose dose)
        {
            DoseValue maxDose = dose.DoseMax3D;
            double maxDoseVal = maxDose.Dose;

            if (maxDose.Unit == DoseValue.DoseUnit.cGy)
            {
                maxDoseVal = maxDoseVal / 100.0;
            }
            return maxDoseVal;
        }


        public int[,,] GetDoseVoxelsFromDose(Dose dose)
        {
            int Xsize = dose.XSize;
            int Ysize = dose.YSize;
            int Zsize = dose.ZSize;

            int[,,] doseMatrix = new int[Zsize, Xsize, Ysize];

            // Get whole dose matrix from context
            for (int k = 0; k < Zsize; k++)
            {
                int[,] plane = new int[Xsize, Ysize];
                dose.GetVoxels(k, plane);

                for (int i = 0; i < Xsize; i++)
                {
                    for (int j = 0; j < Ysize; j++)
                    {
                        doseMatrix[k, i, j] = plane[i, j];
                    }
                }
            }
            return doseMatrix;
        }

        private double ConvertTextToDouble(string text)
        {
            if (Double.TryParse(text, out double result))
            {
                return result;
            }
            else
            {
                return Double.NaN;
            }
        }
    }

}
