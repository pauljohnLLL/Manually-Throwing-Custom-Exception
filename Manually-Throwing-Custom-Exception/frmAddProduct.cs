using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Manually_Throwing_Custom_Exception
{
    public partial class frmAddProduct : Form
    {
        private string _ProductName, _Category, _MfgDate, _ExpDate, _Description;
        private int _Quantity;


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
        private string Product_Name(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new StringFormatException("Product name cannot be empty.");
            return name;
        }

        private int Quantity(string qty)
        {
            if (!int.TryParse(qty, out int result))
                throw new NumberFormatException("Quantity must be a valid number.");
            return result;
        }

        private double SellingPrice(string price)
        {
            if (!double.TryParse(price, out double result))
                throw new CurrencyFormatException("Selling Price must be a valid number.");
            return result;
        }
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            try
            {         
                _ProductName = Product_Name(txtProductName.Text);
                _Category = cbCategory.Text;
                _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
                _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
                _Description = richTxtDescription.Text;
                _Quantity = Quantity(txtQuantity.Text);
                _SellPrice = SellingPrice(txtSellPrice.Text);
            
                showProductList.Add(new ProductClass(
                    _ProductName, _Category, _MfgDate, _ExpDate,
                    _SellPrice, _Quantity, _Description
                ));

                gridViewProductList.DataSource = null;
                gridViewProductList.DataSource = showProductList;
            }
            catch (StringFormatException ex)
            {
                MessageBox.Show(ex.Message, "String Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (NumberFormatException ex)
            {
                MessageBox.Show(ex.Message, "Number Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (CurrencyFormatException ex)
            {
                MessageBox.Show(ex.Message, "Currency Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
               
                txtProductName.Clear();
                txtQuantity.Clear();
                txtSellPrice.Clear();
                richTxtDescription.Clear();
                cbCategory.SelectedIndex = -1;
                txtProductName.Focus();
            }
        }
        

        private double _SellPrice;       
        private BindingList<ProductClass> showProductList;

        public frmAddProduct()
        {
            InitializeComponent();
            showProductList = new BindingList<ProductClass>();
            gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridViewProductList.DataSource = showProductList;
        }

        private void frmAddProduct_Load(object sender, EventArgs e)
        {
            string[] ListOfProductCategory = {
                "Beverages",
                "Bread/Bakery",
                "Canned/Jarred Goods",
                "Dairy",
                "Frozen Goods",
                "Meat",
                "Personal Care",
                "Other"
            };

            foreach (string category in ListOfProductCategory)
            {
                cbCategory.Items.Add(category);
            }
        }

    }
    
}
