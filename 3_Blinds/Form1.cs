namespace _3_Blinds
{
    public partial class frmBlinds : Form
    {
        public frmBlinds()
        {
            InitializeComponent();
        }
        private void buttonCalc_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxWidth.Text) ||
                string.IsNullOrWhiteSpace(textBoxHeight.Text))
            {
                MessageBox.Show("Ѕудь ласка, введ≥ть ширину та висоту.");
                return;
            }

            double width, height;

            if (!double.TryParse(textBoxWidth.Text, out width) ||
                !double.TryParse(textBoxHeight.Text, out height))
            {
                MessageBox.Show("¬вед≥ть коректн≥ числов≥ значенн€.");
                return;
            }

            double widthM = width / 100.0;
            double heightM = height / 100.0;
            double area = widthM * heightM;

            double pricePerM2;
            if (radButtonAluminum.Checked)
                pricePerM2 = 400;
            else
                pricePerM2 = 190;

            double cost = area * pricePerM2;

            labelCostValue.Text = cost.ToString("F2") + " грн.";
        }

        private void buttonExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
