using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Device_Repair_Management_System
{
    public partial class Product : Form
    {
        public Product()
        {
            InitializeComponent();
            RegisterButtonLabelHandlers();
        }

        private void RegisterButtonLabelHandlers()
        {
            // Plus buttons → increase count
            var plusPairs = new[]
            {
                (Button: btnPlusDisplay,     Label: lblScreen),
                (Button: btnPlusSpeaker,     Label: lblSpeaker),
                (Button: btnPluslptpDisplay, Label: lblLptpDisplay),
                (Button: btnPlusMic,         Label: lblMic),
                (Button: btnPlusMotherboard, Label: lblMotherboard),
                (Button: btnPlusBattery,     Label: lblBattery),
                (Button: btnPlusStorage,     Label: lblStorage),
                (Button: btnPlusCamera,      Label: lblCamera)
            };

            foreach (var pair in plusPairs)
            {
                if (pair.Button == null || pair.Label == null) continue;
                pair.Button.Tag = pair.Label;
                pair.Button.Click -= btnPlus_Click;
                pair.Button.Click += btnPlus_Click;
            }

            // Minus buttons → decrease count
            var minusPairs = new[]
            {
                (Button: btnMinus,           Label: lblScreen),
                (Button: btnMinusSpeaker,    Label: lblSpeaker),
                (Button: btnMinuslptpDisplay,Label: lblLptpDisplay),
                (Button: btnMinusMic,        Label: lblMic),
                (Button: btnMinusMotherboard,Label: lblMotherboard),
                (Button: btnMinusBattery,    Label: lblBattery),
                (Button: btnMinusStorage,    Label: lblStorage),
                (Button: btnMinusCam,        Label: lblCamera)
            };

            foreach (var pair in minusPairs)
            {
                if (pair.Button == null || pair.Label == null) continue;
                pair.Button.Tag = pair.Label;
                pair.Button.Click -= Del_Click;
                pair.Button.Click += Del_Click;
            }
        }

        private void btnPlus_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;
            if (!(btn.Tag is Label lbl)) return;

            if (!int.TryParse(lbl.Text, out int quantity))
                quantity = 0;

            if (quantity < 100)   // reasonable upper limit
            {
                quantity++;
                lbl.Text = quantity.ToString();
                lbl.ForeColor = (quantity <= 5) ? Color.Red : Color.Black; // optional visual feedback
            }
        }

        private void Del_Click(object sender, EventArgs e)
        {
            if (!(sender is Button btn)) return;
            if (!(btn.Tag is Label lbl)) return;

            if (!int.TryParse(lbl.Text, out int quantity))
                quantity = 0;

            if (quantity > 0)
            {
                quantity--;
                lbl.Text = quantity.ToString();
                lbl.ForeColor = (quantity <= 5) ? Color.Red : Color.Black; // optional
            }
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            var productManager = new ProductManager();
            this.Hide();
            productManager.Show();
        }

        private void btnProceed_Click(object sender, EventArgs e)
        {
            // Mapping: label → fixed part code (only these 8 exist in this form)
            var partMapping = new Dictionary<Label, string>
    {
        { lblScreen,       "DISP"     },
        { lblSpeaker,      "SPKR"     },
        { lblLptpDisplay,  "LPT-DISP" },
        { lblMic,          "MIC"      },
        { lblMotherboard,  "MB"       },
        { lblBattery,      "BATT"     },
        { lblStorage,      "STOR"     },
        { lblCamera,       "CAM"      }
    };

            int successCount = 0;
            int totalAttempts = partMapping.Count;
            var errors = new List<string>();

            try
            {
                // Step 1: Update stock for each of the 8 fixed parts
                foreach (var entry in partMapping)
                {
                    Label lbl = entry.Key;
                    string partCode = entry.Value;

                    if (int.TryParse(lbl.Text, out int newStock))
                    {
                        // Use your DBHelper (or ProductDBHelper if you renamed it)
                        bool updated = ProductDBHelper.UpdatePartStock(partCode, newStock);
                        // bool updated = ProductDBHelper.UpdatePartStock(partCode, newStock);

                        if (updated)
                        {
                            successCount++;
                        }
                        else
                        {
                            errors.Add($"• {partCode} (no rows affected – part may not exist in database)");
                        }
                    }
                    else
                    {
                        errors.Add($"• {partCode} (invalid quantity: '{lbl.Text}')");
                    }
                }

                
                bool managerWasFound = false;

                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm is ProductManager managerForm)
                    {
                        
                        //managerForm.RefreshPartsGrid();
                         managerForm.LoadParts(); 

                        managerWasFound = true;
                        break;
                    }
                }

                // Optional: very light feedback if manager wasn't open
                if (!managerWasFound)
                {
                    // You can comment this out if you don't want any extra message
                    // MessageBox.Show("Tip: Open Product Manager to see the updated stock levels.", 
                    //     "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Save operation failed unexpectedly:\n\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}