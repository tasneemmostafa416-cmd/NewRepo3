using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
          
            // فحص وسيلة الدفع واللغة
            if ( Program .SelectedLanguage  == "Arabic")
            {
                if (radioCash.Checked)
                {
                    MessageBox.Show("تم اختيار الدفع نقداً. يرجى التوجه لمكتب الاستقبال لدفع الرسوم.");
                }
                else // يعني اختار فيزا
                {
                    MessageBox.Show("تم الدفع بنجاح عن طريق الفيزا. شكراً لك!");
                }
            }
            else // لو اللغة إنجليزية أو أي لغة تانية (تقدري تكرري نفس الفكرة لباقي اللغات)
            {
                if (radioCash.Checked)
                {
                    MessageBox.Show("Cash payment selected. Please proceed to the reception.");
                }
                else
                {
                    MessageBox.Show("Payment Successful via Visa. Thank you!");
                }
            }
        }

          
           
        
        
        private void radioVisa_CheckedChanged(object sender, EventArgs e)
        {
            if (radioVisa.Checked)
            {
                lblPrice.Text = "420"; // سعر الفيزا (مثلاً زيادة 20 جنيه مصاريف)
            }
        }



        private void radioCash_CheckedChanged(object sender, EventArgs e)
        {
            if (radioCash.Checked)
            {
                lblPrice.Text = "400"; // سعر الكاش مثلاً
            }
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string lang = Program.SelectedLanguage;

            if (lang == "English")
            {
                lblPrice.Text = "Amount:"; radioCash.Text = "Cash"; radioVisa.Text = "Visa Card"; btnPay.Text = "Pay"; this.Text = "Payment";
            }
            else if (lang == "Turkish")
            {
                lblPrice.Text = "Tutar:"; radioCash.Text = "Nakit"; radioVisa.Text = "Kredi Kartı"; btnPay.Text = "Öde"; this.Text = "Ödeme";
            }
            else if (lang == "French")
            {
                lblPrice.Text = "Montant:"; radioCash.Text = "Espèces"; radioVisa.Text = "Carte Visa"; btnPay.Text = "Payer"; this.Text = "Paiement";
            }
            else if (lang == "Italian")
            {
                lblPrice.Text = "Importo:"; radioCash.Text = "Contanti"; radioVisa.Text = "Carta Visa"; btnPay.Text = "Paga"; this.Text = "Pagamento";
            }
            else if (lang == "Spanish")
            {
                lblPrice.Text = "Monto:"; radioCash.Text = "Efectivo"; radioVisa.Text = "Tarjeta Visa"; btnPay.Text = "Pagar"; this.Text = "Pago";
            }
            else // العربي
            {
                lblPrice.Text = "المبلغ:"; radioCash.Text = "كاش"; radioVisa.Text = "فيزا"; btnPay.Text = "دفع"; this.Text = "الدفع";
            }
        }

        private void radioVisa_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private void lblPrice_Click(object sender, EventArgs e)
        {

        }

        private void radioCash_CheckedChanged_1(object sender, EventArgs e)
        {

        }
    }
}
