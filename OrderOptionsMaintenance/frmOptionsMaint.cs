using System;
using System.Windows.Forms;
using OrderOptionsMaintenance.Models.Datalayer;

namespace OrderOptionsMaintenance
{
    public partial class frmOptionsMaint : Form
    {
        // Class-level DB context instance
        private readonly MMABooksContext _context;

        public frmOptionsMaint()
        {
            InitializeComponent();

            // initialize context and ensure it is disposed when the form closes
            _context = new MMABooksContext();
            this.FormClosed += FrmOptionsMaint_FormClosed;
        }

        private void FrmOptionsMaint_FormClosed(object? sender, FormClosedEventArgs e)
        {
            _context?.Dispose();
        }

        private void frmOptionsMaint_Load(object sender, EventArgs e)
        {
            var selectedOptions = _context.OrderOptions.Find(1);
            var options = new Options
            {
                SalesTaxRate = selectedOptions.SalesTaxRate,
                ShipFirstBook = selectedOptions.FirstBookShipCharge,
                ShipAddlBook = selectedOptions.AdditionalBookShipCharge
            };

            txtSalesTax.Text = options.SalesTaxRate.ToString("0.00");
            txtShipFirstBook.Text = options.ShipFirstBook.ToString("0.00");
            txtShipAddlBook.Text = options.ShipAddlBook.ToString("0.00");
        }

        class Options
        {
            public decimal SalesTaxRate { get; set; }
            public decimal ShipFirstBook { get; set; }
            public decimal ShipAddlBook { get; set; }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (IsValidData())
            {
                var options = new Options
                {
                    SalesTaxRate = decimal.Parse(txtSalesTax.Text),
                    ShipFirstBook = decimal.Parse(txtShipFirstBook.Text),
                    ShipAddlBook = decimal.Parse(txtShipAddlBook.Text)
                };

                var selectedOptions = _context.OrderOptions.Find(1);

                selectedOptions.SalesTaxRate = options.SalesTaxRate;
                selectedOptions.FirstBookShipCharge = options.ShipFirstBook;
                selectedOptions.AdditionalBookShipCharge = options.ShipAddlBook;

                _context.Update(selectedOptions);
            }
            
            _context.SaveChanges();

            MessageBox.Show("Options saved successfully.", "Success");
        }

        private bool IsValidData()
        {
            bool success = true;
            string errorMessage = "";

            errorMessage += Validator.IsPresent(txtSalesTax.Text, "Sales tax rate");
            errorMessage += Validator.IsDecimal(txtSalesTax.Text, "Sales tax rate");
            errorMessage += Validator.IsPresent(txtShipFirstBook.Text, "First book shipping charge");
            errorMessage += Validator.IsDecimal(txtShipFirstBook.Text, "First book shipping charge");
            errorMessage += Validator.IsPresent(txtShipAddlBook.Text, "Add\'l book shipping charge");
            errorMessage += Validator.IsDecimal(txtShipAddlBook.Text, "Add\'l book shipping charge");

            if (errorMessage != "")
            {
                success = false;
                MessageBox.Show(errorMessage, "Entry Error");
            }
            return success;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}