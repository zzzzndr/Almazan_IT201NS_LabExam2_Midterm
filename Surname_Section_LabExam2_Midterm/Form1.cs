using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Surname_Section_LabExam2_Midterm
{
    public partial class Form1 : Form
    {
        double totalAmount = 0;
        string receiptHeader = "\t   ------WELCOME TO 4JEE FOOD INCORPORATED------\n\n";

        public Form1()
        {
            InitializeComponent();

            txtReceipt.Text = receiptHeader;
            txtAmount.Enabled = false;
        }

        private void AddItem(string itemName, double price)
        {
            if (cmbOrderType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Type of Order first!", "Notice");
                return;
            }
            // Added Reference to ask for Quantity before adding item to receipt
            string input = Microsoft.VisualBasic.Interaction.InputBox($"How many {itemName}? (₱{price} each) ", "Quantity", "1");

            if (int.TryParse(input, out int quantity) && quantity > 0)
            {
                if (txtReceipt.Text == receiptHeader)
                {
                    txtReceipt.AppendText($"\t\tORDER TYPE: {cmbOrderType.Text}\r\n");
                    txtReceipt.AppendText("------------------------------------------------------------------\r\n\n");
                }
                double subtotal = price * quantity;
                totalAmount += subtotal;

                string itemLine = $"{itemName} x{quantity}".PadRight(50);
                string priceLine = "₱" + subtotal.ToString("N2");


                txtReceipt.AppendText($"{itemLine}{priceLine}\r\n");

                txtTotal.Text = totalAmount.ToString("N2");
                txtAmount.Enabled = true;
            }
        }

        private void AddDrink(string drinkName, double smallPrice, double mediumPrice, double largePrice)
        {
            if (cmbOrderType.SelectedIndex == -1)
            {
                MessageBox.Show("Please select Type of Order first!", "Notice");
                return;
            }
            // Added Reference to ask for Size selection before Quantity
            string sizeInput = Microsoft.VisualBasic.Interaction.InputBox(
                "Choose Size:\n1 - Small\n2 - Medium\n3 - Large", "Select Size", "1");

            double selectedPrice = 0;
            string sizeLabel = "";

            switch (sizeInput)
            {
                case "1":
                    selectedPrice = smallPrice;
                    sizeLabel = "(S)";
                    break;
                case "2":
                    selectedPrice = mediumPrice;
                    sizeLabel = "(M)";
                    break;
                case "3":
                    selectedPrice = largePrice;
                    sizeLabel = "(L)";
                    break;
                default:
                    MessageBox.Show("Invalid Selection");
                    return;
            }

            // Added Reference to ask for Quantity after Size selection
            string qtyInput = Microsoft.VisualBasic.Interaction.InputBox($"How many {sizeLabel} {drinkName}? (₱{selectedPrice} each)", "Quantity", "1");

            if (int.TryParse(qtyInput, out int quantity) && quantity > 0)
            {
                if (txtReceipt.Text == receiptHeader)
                {
                    txtReceipt.AppendText($"\t\tORDER TYPE: {cmbOrderType.Text}\r\n");
                    txtReceipt.AppendText("------------------------------------------------------------------\r\n\n");
                }
                double subtotal = selectedPrice * quantity;
                totalAmount += subtotal;

                string itemLine = $"{drinkName}{sizeLabel} x{quantity}".PadRight(50);
                string priceLine = "₱" + subtotal.ToString("N2");


                txtReceipt.AppendText($"{itemLine}{priceLine}");
                txtTotal.Text = totalAmount.ToString("N2");
                txtAmount.Enabled = true;
            }
        }



        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AddItem("bottled Water", 25.00);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            AddItem("Soda", 40.00);
        }

        private void btnRoyal_Click(object sender, EventArgs e)
        {
            AddItem("Iced Tea", 30.00);
        }

        private void btnSpaghetti_Click(object sender, EventArgs e)
        {
            AddItem("Sandwich", 85.00);
        }

        private void btnChicken_Click(object sender, EventArgs e)
        {
            AddItem("Salad Platter", 299.00);
        }

        private void btnBurger_Click(object sender, EventArgs e)
        {
            AddItem("Party Burgers", 599.00);
        }

        private void btnTapa_Click(object sender, EventArgs e)
        {
            AddItem("Pancit", 199.00);

        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            totalAmount = 0;
            txtReceipt.Text = receiptHeader;
            txtTotal.Text = "0.00";
            txtAmount.Clear();
            txtChange.Text = "0.00";
            cmbOrderType.SelectedIndex = -1;
            txtAmount.Enabled = false;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            //Input validation
            if (double.TryParse(txtAmount.Text, out double paid))
            {
                if (paid >= totalAmount)
                {
                    double change = paid - totalAmount;
                    txtChange.Text = change.ToString("N2");
                }
                else
                {
                    MessageBox.Show("Insufficient Payment!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid payment amount!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;

            }


            // Check if there are items ordered before printing
            if (txtReceipt.Text == receiptHeader)
            {
                MessageBox.Show("No items ordered to print!", "Notice");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAmount.Text))
            {
                MessageBox.Show("Please enter a valid payment amount before printing!", "Notice");
                return;
            }




            string finalReceipt = txtReceipt.Text +
                                  "\n\"------------------------------------------------------------------" +
                                  $"\nTOTAL: \t\t ₱{txtTotal.Text}" +
                                  $"\nPAID: \t\t ₱{txtAmount.Text}" +
                                  $"\nCHANGE: \t ₱{txtChange.Text}" +
                                  "\n\n THANK YOU FOR EATING WITH US!";

            MessageBox.Show(finalReceipt, "Printing Receipt...");

            btnReset_Click(sender, e);
        }
    }
    
}
