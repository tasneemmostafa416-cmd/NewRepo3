using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WinFormsApp4
{

    public partial class Form1 : Form
    {




        public Form1()
        {
            InitializeComponent();
        }



        private void btnNext_Click(object sender, EventArgs e)
        {
            // 1. إنشاء نسخة من الشاشة التالية (افترضنا إن اسمها Form2)
            Form2 nextForm = new Form2();

            // 2. إخفاء الشاشة الحالية (شاشة البيانات)
            this.Hide();

            // 3. إظهار الشاشة الجديدة
            nextForm.Show();

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }


        private void Form1_Load(object sender, EventArgs e)
        {
            string lang = Program.SelectedLanguage;

            if (lang == "English")
            {
                label1.Text = "Full Name:"; label2.Text = "Age:"; label3.Text = "Phone:"; btnNext.Text = "Next"; this.Text = "Data Entry";
            }
            else if (lang == "Turkish")
            {
                label1.Text = "Ad Soyad:"; label2.Text = "Yaş:";label3.Text = "telefon"; btnNext.Text = "İleri"; this.Text = "Veri Girişi";
            }
            else if (lang == "French")
            {
                label1.Text = "Nom Complet:"; label2.Text = "Âge:"; label3.Text = "Telephone"; btnNext.Text = "Suivant"; this.Text = "Saisie des données";
            }
            else if (lang == "Italian")
            {
                label1.Text = "Nome Completo:"; label2.Text = "Età:";label3.Text = "telefono"; btnNext.Text = "Avanti"; this.Text = "Inserimento Dati";
            }
            else if (lang == "Spanish")
            {
                label1.Text = "Nombre Completo:"; label2.Text = "Edad:";label3.Text = "telefono"; btnNext.Text = "Siguiente"; this.Text = "Entrada de datos";
            }
            else
            { // العربية
                label1.Text = "الاسم بالكامل:"; label2.Text = "السن:";label3.Text = "التلفون:"; btnNext.Text = "التالي"; ; this.Text = "تسجيل البيانات";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }

}




    


  
    
    


