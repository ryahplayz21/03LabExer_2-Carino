using _03LabExer_2.Class;
using System.Text.RegularExpressions;

namespace _03LabExer_2
{
    public partial class frmAddProduct : System.Windows.Forms.Form
    {
        
        BindingSource showProductList = new BindingSource();
        public frmAddProduct()
        {
            InitializeComponent();
            string[] ListOfProductCategory = {
                "Beverages", "Bread/Bakery", "Canned/Jarred Goods",
        "Dairy", "Frozen Goods", "Meat",
        "Personal Care", "Other"
    };

            foreach (string category in ListOfProductCategory)
            {
                cbCategory.Items.Add(category);
            }

            gridViewProductList.DataSource = showProductList;
        } 
     

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string ProductName = txtProduct.Text;
                string Category = cbCategory.Text;
                string MfgDate = dtMfg.Value.ToString("yyyy-MM-dd");
                string ExpDate = dtExp.Value.ToString("yyyy-MM-dd");
                string Description = RtDescription.Text.Trim();

                int QuantityVal;
                if (!int.TryParse(txtQty.Text.Trim(), out QuantityVal))
                {
                    throw new StringFormatException("Please Quantity Must be Valid!");
                }
                double PriceVal;
                if (!double.TryParse(txtSell.Text.Trim(), out PriceVal))
                {
                    throw new StringFormatException("Please Price Must be Valid!");
                }
                if (string.IsNullOrEmpty(Category))
                    throw new StringFormatException("Please select a category!");

                showProductList.Add(new ProductClass(
                    ProductName, Category, MfgDate, ExpDate, PriceVal, QuantityVal, Description
                ));

                gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            catch (NumberFormatException ex)
            {
                MessageBox.Show(ex.Message, "Number Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message, "Currency Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message, "String Format Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                
                txtProduct.Clear();
                txtQty.Clear();
                txtSell.Clear();
                cbCategory.SelectedIndex = -1;
                RtDescription.Clear();
            }
        }
    

        private void cbCategory_SelectedIndexChanged(object sender, EventArgs e)
        {
           string[] ListOfProductCategory = {
                "Beverages", "Bread/Bakery", "Canned/Jarred Goods", 
        "Dairy", "Frozen Goods", "Meat", 
        "Personal Care", "Other"
    }   ;

            foreach (string category in ListOfProductCategory)
            {
                cbCategory.Items.Add(category);
            }
        }
        public class NumberFormatException : Exception
        {
            public NumberFormatException(string message) : base(message) { }
        }

        public class StringFormatException : Exception
        {
            public StringFormatException(string message) : base(message) { }
        }

        public class CurrencyFormatException : Exception
        {
            public CurrencyFormatException(string message) : base(message) { }
        }

    }
}

