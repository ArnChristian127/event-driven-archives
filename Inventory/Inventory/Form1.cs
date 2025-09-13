//coded by Arn Christian S. Rosales
//Add Product

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace Inventory
{
    //create custom exception
    public class NumberFormatException: Exception
    {
        public NumberFormatException(string message): base(message) { }
    }
    public class StringFormatException : Exception
    {
        public StringFormatException(string message) : base(message) { }
    }
    public class CurrencyFormatException : Exception
    {
        public CurrencyFormatException(string message) : base(message) { }
    }
    public partial class frmAddProduct : Form
    {
        private string _ProductName;
        private string _Category;
        private string _MfgDate;
        private string _ExpDate;
        private string _Description;
        private int _Quantity;
        private double _SellPrice;
        public BindingSource showProductList;
        public frmAddProduct()
        {
            InitializeComponent();
            showProductList = new BindingSource();
        }
        public string Product_Name(string name)
        {
            try
            {
                //check if expression is match to the list
                if (!Regex.IsMatch(name, @"^[a-zA-Z]+$"))
                    //throw an error instead
                    throw new StringFormatException("StringFormatException: Must only contain, letters instead numbers.");
                return name;
            }
            catch (StringFormatException e)
            {
                MessageBox.Show(e.Message);
            }
            return null;
        }
        public int Quantity(string qty)
        {
            try
            {
                //check if expression is match to the list
                if (!Regex.IsMatch(qty, @"^[0-9]"))
                    //throw an error instead
                    throw new NumberFormatException("NumberFormatException: Must be numeric, instead letters.");
                return Convert.ToInt32(qty);
            }
            catch (NumberFormatException e)
            {
                MessageBox.Show(e.Message);
            }
            return 0;
        }
        public double SellingPrice(string price)
        {
            try
            {
                //check if expression is match to the list
                if (!Regex.IsMatch(price.ToString(), @"^(\d*\.)?\d+$"))
                    throw new CurrencyFormatException("CurrencyFormatException: Must be valid number, instead characters.");
                return Convert.ToDouble(price);
            }
            catch (CurrencyFormatException e)
            {
                MessageBox.Show(e.Message);
            }
            return 0;
        }
        //combo list for categories
        private void frmAddProduct_Load(object sender, EventArgs e)
        {
            string[] categories = {
                "Beverages",
                "Bread/Bakery",
                "Canned/Jarred Goods",
                "Dairy",
                "Frozen Goods",
                "Meat",
                "Personal Care",
                "Other"
            };
            foreach (string category in categories)
            {
                cbCategory.Items.Add(category);
            }
        }
        //change event if the button was clicked
        private void btnAddProduct_Click(object sender, EventArgs e)
        {
            _ProductName = Product_Name(txtProductName.Text);
            _Category = cbCategory.Text;
            _MfgDate = dtPickerMfgDate.Value.ToString("yyyy-MM-dd");
            _ExpDate = dtPickerExpDate.Value.ToString("yyyy-MM-dd");
            _Description = richTxtDescription.Text;
            _Quantity = Quantity(txtQuantity.Text);
            _SellPrice = SellingPrice(txtSellPrice.Text);
            showProductList.Add(new ProductClass(_ProductName, _Category, _MfgDate,
            _ExpDate, _SellPrice, _Quantity, _Description));
            gridViewProductList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridViewProductList.DataSource = showProductList;
        }
    }
}
