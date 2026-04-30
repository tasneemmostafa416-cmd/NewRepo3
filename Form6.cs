using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace WinFormsApp4
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }
        private void button1_Click(object sender, EventArgs e)
        {
          
            // 1. إظهار البانل الخاص بالعظام
            panel1.Visible = true;
            panel1.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox1.Items.Clear();
            comboBox8.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label1.Text = "قسم جراحة العظام والكسور";
                    label2.Text = "سعر الكشف: 400 ج.م";
                    button7.Text = "تأكيد الحجز";
                    comboBox1.Items.Add("د. أحمد عزام (استشاري عظام)");
                    comboBox1.Items.Add("د. إبراهيم الجنزوري (إصابات ملاعب)");
                    comboBox8.Items.Add("10:00 صباحاً");
                    comboBox8.Items.Add("02:00 ظهراً");
                    comboBox8.Items.Add("06:00 مساءً");
                    break;

                case "English":
                    label1.Text = "Orthopedics Department";
                    label2.Text = "Price: 400 EGP";
                    button7.Text = "Confirm Booking";
                    comboBox1.Items.Add("Dr. Ahmed Azzam (Consultant)");
                    comboBox1.Items.Add("Dr. Ibrahim El-Ganzoury (Sports Injuries)");
                    comboBox8.Items.Add("10:00 AM");
                    comboBox8.Items.Add("02:00 PM");
                    comboBox8.Items.Add("06:00 PM");
                    break;

                case "French":
                    label1.Text = "Département d'Orthopédie";
                    label2.Text = "Prix: 400 EGP";
                    button7.Text = "Confirmer";
                    comboBox1.Items.Add("Dr. Ahmed Azzam");
                    comboBox8.Items.Add("10:00");
                    comboBox8.Items.Add("14:00");
                    break;

                case "Turkish":
                    label1.Text = "Ortopedi ve Travmatoloji";
                    label2.Text = "Fiyat: 400 EGP";
                    button7.Text = "Onayla";
                    comboBox1.Items.Add("Dr. Ahmed Azzam");
                    comboBox8.Items.Add("10:00 ÖÖ");
                    comboBox8.Items.Add("14:00 ÖS");
                    break;

                case "Spanish":
                    label1.Text = "Departamento de Ortopedia";
                    label2.Text = "Precio: 400 EGP";
                    button7.Text = "Confirmar";
                    comboBox1.Items.Add("Dr. Ahmed Azzam");
                    comboBox8.Items.Add("10:00 AM");
                    comboBox8.Items.Add("02:00 PM");
                    break;

                case "Italian":
                    label1.Text = "Reparto di Ortopedia";
                    label2.Text = "Prezzo: 400 EGP";
                    button7.Text = "Conferma";
                    comboBox1.Items.Add("Dr. Ahmed Azzam");
                    comboBox8.Items.Add("10:00 AM");
                    comboBox8.Items.Add("14:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox8.Items.Count > 0) comboBox8.SelectedIndex = 0;
        }
        
       
         
            
           


        private void button2_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem != null)
            {
                // نفتح شاشة الدفع اللي إنتِ عاملاها أصلاً
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار الدكتور أولاً");
            }
        }


        private void button3_Click(object sender, EventArgs e) // زرار الرمد الأساسي
        {
          
            // 1. إنشاء نسخة من الفورم الأولى للأقسام
            // استبدلي Form5 باسم الفورم الأولى الحقيقي عندك
            Form2 firstSections = new Form2();

            // 2. إظهار الفورم الأولى
            firstSections.Show();

            // 3. إغلاق أو إخفاء الفورم الحالية (اللي إنتِ واقفة عليها)
            this.Hide();
        }
        

        private void button4_Click(object sender, EventArgs e)
        {
       
            // 1. إظهار البانل الخاص بالعيون
            panel4.Visible = true;
            panel4.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox2.Items.Clear(); // دكاترة العيون
            comboBox9.Items.Clear(); // مواعيد العيون

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label3.Text = "قسم طب وجراحة العيون";
                    label4.Text = "سعر الكشف: 450 ج.م";
                    button5.Text = "تأكيد الحجز";
                    comboBox2.Items.Add("د. حازم ياسين (استشاري جراحة العيون)");
                    comboBox2.Items.Add("د. شريف كمال (ليزيك ومياه بيضاء)");
                    comboBox9.Items.Add("09:00 صباحاً");
                    comboBox9.Items.Add("01:00 ظهراً");
                    comboBox9.Items.Add("05:00 مساءً");
                    break;

                case "English":
                    label7.Text = "Ophthalmology Department";
                    label8.Text = "Price: 450 EGP";
                    button5.Text = "Confirm Booking";
                    comboBox2.Items.Add("Dr. Hazem Yassin (Consultant)");
                    comboBox2.Items.Add("Dr. Sherif Kamal (Lasik Specialist)");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("01:00 PM");
                    comboBox9.Items.Add("05:00 PM");
                    break;

                case "French":
                    label7.Text = "Département d'Ophtalmologie";
                    label8.Text = "Prix: 450 EGP";
                    button5.Text = "Confirmer";
                    comboBox2.Items.Add("Dr. Hazem Yassin");
                    comboBox2.Items.Add("Dr. Sherif Kamal");
                    comboBox9.Items.Add("09:00");
                    comboBox9.Items.Add("13:00");
                    comboBox9.Items.Add("17:00");
                    break;

                case "Turkish":
                    label7.Text = "Göz Hastalıkları Bölümü";
                    label7.Text = "Fiyat: 450 EGP";
                    button5.Text = "Onayla";
                    comboBox2.Items.Add("Dr. Hazem Yassin");
                    comboBox2.Items.Add("Dr. Sherif Kamal");
                    comboBox9.Items.Add("09:00 ÖÖ");
                    comboBox9.Items.Add("13:00 ÖS");
                    comboBox9.Items.Add("17:00 ÖS");
                    break;

                case "Spanish":
                    label7.Text = "Departamento de Oftalmología";
                    label8.Text = "Precio: 450 EGP";
                    button5.Text = "Confirmar";
                    comboBox2.Items.Add("Dr. Hazem Yassin");
                    comboBox2.Items.Add("Dr. Sherif Kamal");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("01:00 PM");
                    comboBox9.Items.Add("05:00 PM");
                    break;

                case "Italian":
                    label7.Text = "Reparto di Oftalmologia";
                    label8.Text = "Prezzo: 450 EGP";
                    button5.Text = "Conferma";
                    comboBox2.Items.Add("Dr. Hazem Yassin");
                    comboBox2.Items.Add("Dr. Sherif Kamal");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("13:00 PM");
                    comboBox9.Items.Add("17:00 PM");
                    break;
            }

            // ضبط الاختيار التلقائي
            if (comboBox7.Items.Count > 0) comboBox7.SelectedIndex = 0;
            if (comboBox8.Items.Count > 0) comboBox8.SelectedIndex = 0;
        }
        
        
        

           
        private void button5_Click(object sender, EventArgs e)
        {

            if (comboBox2.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار دكتور العيون أولاً");
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {

          
            // 1. إظهار البانل الخاص بالأنف والأذن
            panel3.Visible = true;
            panel3.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox3.Items.Clear();
            comboBox11.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label5.Text = "قسم الأنف والأذن والحنجرة";
                    label6.Text = "سعر الكشف: 380 ج.م";
                    button7.Text = "تأكيد الحجز";
                    comboBox3.Items.Add("د. سامح زكي (استشاري مناظير وجيوب أنفية)");
                    comboBox3.Items.Add("د. رنا القاضي (أخصائي جراحة أذن)");
                    comboBox11.Items.Add("09:30 صباحاً");
                    comboBox11.Items.Add("01:30 ظهراً");
                    comboBox11.Items.Add("05:30 مساءً");
                    break;

                case "English":
                    label5.Text = "Ear, Nose, and Throat (ENT)";
                    label6.Text = "Price: 380 EGP";
                    button7.Text = "Confirm Booking";
                    comboBox3.Items.Add("Dr. Sameh Zaki (ENT Consultant)");
                    comboBox3.Items.Add("Dr. Rana El-Kady (Ear Specialist)");
                    comboBox11.Items.Add("09:30 AM");
                    comboBox11.Items.Add("01:30 PM");
                    comboBox11.Items.Add("05:30 PM");
                    break;

                case "French":
                    label5.Text = "Oto-Rhino-Laryngologie (ORL)";
                    label6.Text = "Prix: 380 EGP";
                    button7.Text = "Confirmer";
                    comboBox3.Items.Add("Dr. Sameh Zaki");
                    comboBox11.Items.Add("09:30");
                    comboBox11.Items.Add("13:30");
                    break;

                case "Turkish":
                    label5.Text = "Kulak Burun Boğaz (KBB)";
                    label6.Text = "Fiyat: 380 EGP";
                    button7.Text = "Onayla";
                    comboBox3.Items.Add("Dr. Sameh Zaki");
                    comboBox11.Items.Add("09:30 ÖÖ");
                    comboBox11.Items.Add("13:30 ÖS");
                    break;

                case "Spanish":
                    label5.Text = "Otorrinolaringología (ORL)";
                    label6.Text = "Precio: 380 EGP";
                    button7.Text = "Confirmar";
                    comboBox3.Items.Add("Dr. Sameh Zaki");
                    comboBox11.Items.Add("09:30 AM");
                    comboBox11.Items.Add("01:30 PM");
                    break;

                case "Italian":
                    label5.Text = "Otorinolaringoiatria (ORL)";
                    label6.Text = "Prezzo: 380 EGP";
                    button7.Text = "Conferma";
                    comboBox3.Items.Add("Dr. Sameh Zaki");
                    comboBox11.Items.Add("09:30 AM");
                    comboBox11.Items.Add("13:30 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
            if (comboBox11.Items.Count > 0) comboBox11.SelectedIndex = 0;
        }
        

        private void button7_Click(object sender, EventArgs e)
        {


            if (comboBox3.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار الدكتور أولاً");
            }
        }



        private void button8_Click(object sender, EventArgs e) // زرار الجلدية الأساسي
        {
          
            // 1. إظهار البانل الخاص بالجلدية
            panel2.Visible = true;
            panel2.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox4.Items.Clear();
            comboBox10.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label3.Text = "قسم الأمراض الجلدية والليزر";
                    label4.Text = "سعر الكشف: 350 ج.م";
                    button5.Text = "تأكيد الحجز";
                    comboBox4.Items.Add("د. حنان الكردي (استشاري جلدية وتجميل)");
                    comboBox4.Items.Add("د. ياسر المنصوري (أخصائي علاج بالليزر)");
                    comboBox10.Items.Add("12:00 ظهراً");
                    comboBox10.Items.Add("04:00 عصراً");
                    comboBox10 .Items.Add("08:00 مساءً");
                    break;

                case "English":
                    label3.Text = "Dermatology & Laser Department";
                    label4.Text = "Price: 350 EGP";
                    button5.Text = "Confirm Booking";
                    comboBox4.Items.Add("Dr. Hanan El-Kordi (Consultant)");
                    comboBox4.Items.Add("Dr. Yasser El-Mansouri (Laser Specialist)");
                    comboBox10.Items.Add("12:00 PM");
                    comboBox10.Items.Add("04:00 PM");
                    comboBox10.Items.Add("08:00 PM");
                    break;

                case "French":
                    label3.Text = "Département de Dermatologie";
                    label4.Text = "Prix: 350 EGP";
                    button5.Text = "Confirmer";
                    comboBox4.Items.Add("Dr. Hanan El-Kordi");
                    comboBox10.Items.Add("12:00");
                    comboBox10.Items.Add("16:00");
                    break;

                case "Turkish":
                    label3.Text = "Dermatoloji (Cildiye) Bölümü";
                    label4.Text = "Fiyat: 350 EGP";
                    button5.Text = "Onayla";
                    comboBox4.Items.Add("Dr. Hanan El-Kordi");
                    comboBox10.Items.Add("12:00 ÖS");
                    comboBox10.Items.Add("16:00 ÖS");
                    break;

                case "Spanish":
                    label3.Text = "Departamento de Dermatología";
                    label4.Text = "Precio: 350 EGP";
                    button5.Text = "Confirmar";
                    comboBox4.Items.Add("Dr. Hanan El-Kordi");
                    comboBox10.Items.Add("12:00 PM");
                    comboBox10.Items.Add("04:00 PM");
                    break;

                case "Italian":
                    label3.Text = "Reparto di Dermatologia";
                    label4.Text = "Prezzo: 350 EGP";
                    button5.Text = "Conferma";
                    comboBox4.Items.Add("Dr. Hanan El-Kordi");
                    comboBox10.Items.Add("12:00 PM");
                    comboBox10.Items.Add("16:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox4.Items.Count > 0) comboBox4.SelectedIndex = 0;
            if (comboBox10.Items.Count > 0) comboBox10.SelectedIndex = 0;
        }
        

        private void button9_Click(object sender, EventArgs e)
        {

            if (comboBox4.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار دكتور الجلدية أولاً");
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {

           
            // 1. إظهار البانل الخاص بالقلب
            panel5.Visible = true;
            panel5.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox5.Items.Clear();
            comboBox12.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label9.Text = "قسم أمراض القلب والأوعية الدموية";
                    label10.Text = "سعر الكشف: 550 ج.م";
                    button11.Text = "تأكيد الحجز";
                    comboBox5.Items.Add("د. مجدي يعقوب (استشاري جراحة القلب)");
                    comboBox5.Items.Add("د. أحمد سامي (أخصائي قسطرة القلب)");
                    comboBox12.Items.Add("08:00 صباحاً");
                    comboBox12.Items.Add("12:00 ظهراً");
                    comboBox12.Items.Add("06:00 مساءً");
                    break;

                case "English":
                    label9.Text = "Cardiology Department";
                    label10.Text = "Price: 550 EGP";
                    button11.Text = "Confirm Booking";
                    comboBox5.Items.Add("Dr. Magdi Yacoub (Heart Surgeon)");
                    comboBox5.Items.Add("Dr. Ahmed Sami (Cardiologist)");
                    comboBox12.Items.Add("08:00 AM");
                    comboBox12.Items.Add("12:00 PM");
                    comboBox12.Items.Add("06:00 PM");
                    break;

                case "French":
                    label9.Text = "Département de Cardiologie";
                    label10.Text = "Prix: 550 EGP";
                    button11.Text = "Confirmer";
                    comboBox5.Items.Add("Dr. Magdi Yacoub");
                    comboBox12.Items.Add("08:00");
                    comboBox12.Items.Add("18:00");
                    break;

                case "Turkish":
                    label9.Text = "Kardiyoloji Bölümü";
                    label10.Text = "Fiyat: 550 EGP";
                    button11.Text = "Onayla";
                    comboBox5.Items.Add("Dr. Magdi Yacoub");
                    comboBox12.Items.Add("08:00 ÖÖ");
                    comboBox12.Items.Add("18:00 ÖS");
                    break;

                case "Spanish":
                    label9.Text = "Departamento de Cardiología";
                    label10.Text = "Precio: 550 EGP";
                    button11.Text = "Confirmar";
                    comboBox5.Items.Add("Dr. Magdi Yacoub");
                    comboBox12.Items.Add("08:00 AM");
                    comboBox12.Items.Add("06:00 PM");
                    break;

                case "Italian":
                    label9.Text = "Reparto di Cardiologia";
                    label10.Text = "Prezzo: 550 EGP";
                    button11.Text = "Conferma";
                    comboBox5.Items.Add("Dr. Magdi Yacoub");
                    comboBox12.Items.Add("08:00 AM");
                    comboBox12.Items.Add("18:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox5.Items.Count > 0) comboBox5.SelectedIndex = 0;
            if (comboBox12.Items.Count > 0) comboBox12.SelectedIndex = 0;
        }
        

        private void button11_Click(object sender, EventArgs e)
        {

            if (comboBox5.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار دكتور القلب أولاً");
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {

          
            // 1. إظهار البانل الخاص بالأعصاب
            panel6.Visible = true;
            panel6.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox6.Items.Clear();
            comboBox13.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label11.Text = "قسم جراحة المخ والأعصاب";
                    label12.Text = "سعر الكشف: 650 ج.م";
                    button13.Text = "تأكيد الحجز";
                    comboBox6.Items.Add("د. مجدي قابيل (استشاري جراحة المخ)");
                    comboBox6.Items.Add("د. ريهام علام (أخصائي أمراض أعصاب)");
                    comboBox13.Items.Add("09:00 صباحاً");
                    comboBox13.Items.Add("01:00 ظهراً");
                    comboBox13.Items.Add("05:00 مساءً");
                    break;

                case "English":
                    label11.Text = "Neurology Department";
                    label12.Text = "Price: 650 EGP";
                    button13.Text = "Confirm Booking";
                    comboBox6.Items.Add("Dr. Magdi Qabil (Brain Surgeon)");
                    comboBox6.Items.Add("Dr. Reham Allam (Neurologist)");
                    comboBox13.Items.Add("09:00 AM");
                    comboBox13.Items.Add("01:00 PM");
                    comboBox13.Items.Add("05:00 PM");
                    break;

                case "French":
                    label11.Text = "Département de Neurologie";
                    label12.Text = "Prix: 650 EGP";
                    button13.Text = "Confirmer";
                    comboBox6.Items.Add("Dr. Magdi Qabil");
                    comboBox13.Items.Add("09:00");
                    comboBox13.Items.Add("13:00");
                    break;

                case "Turkish":
                    label11.Text = "Nöroloji Bölümü";
                    label12.Text = "Fiyat: 650 EGP";
                    button13.Text = "Onayla";
                    comboBox6.Items.Add("Dr. Magdi Qabil");
                    comboBox13.Items.Add("09:00 ÖÖ");
                    comboBox13.Items.Add("13:00 ÖS");
                    break;

                case "Spanish":
                    label11.Text = "Departamento de Neurología";
                    label12.Text = "Precio: 650 EGP";
                    button13.Text = "Confirmar";
                    comboBox6.Items.Add("Dr. Magdi Qabil");
                    comboBox13.Items.Add("09:00 AM");
                    comboBox13.Items.Add("01:00 PM");
                    break;

                case "Italian":
                    label11.Text = "Reparto di Neurologia";
                    label12.Text = "Prezzo: 650 EGP";
                    button13.Text = "Conferma";
                    comboBox6.Items.Add("Dr. Magdi Qabil");
                    comboBox13.Items.Add("09:00 AM");
                    comboBox13.Items.Add("01:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox6.Items.Count > 0) comboBox6.SelectedIndex = 0;
            if (comboBox13.Items.Count > 0) comboBox13.SelectedIndex = 0;
        }
        

        private void button13_Click(object sender, EventArgs e)
        {

            if (comboBox6.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار دكتور المخ والأعصاب أولاً");
            }
        }

        private void button14_Click(object sender, EventArgs e)
        {

          
            // 1. إظهار البانل الخاص بالعلاج النفسي
            panel7.Visible = true;
            panel7.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox7.Items.Clear();
            comboBox14.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label13.Text = "قسم الطب النفسي وعلاج السلوك";
                    label14.Text = "سعر الجلسة: 700 ج.م";
                    button15.Text = "تأكيد الحجز";
                    comboBox7.Items.Add("د. يحيى الرخاوي (استشاري الطب النفسي)");
                    comboBox7.Items.Add("د. عادل صادق (أخصائي العلاج السلوكي)");
                    comboBox14.Items.Add("10:00 صباحاً");
                    comboBox14.Items.Add("02:00 ظهراً");
                    comboBox14.Items.Add("07:00 مساءً");
                    break;

                case "English":
                    label13.Text = "Psychiatry & Behavioral Therapy";
                    label14.Text = "Session Price: 700 EGP";
                    button15.Text = "Confirm Booking";
                    comboBox7.Items.Add("Dr. Yahya El-Rakhawy (Consultant)");
                    comboBox7.Items.Add("Dr. Adel Sadek (Behavioral Specialist)");
                    comboBox14.Items.Add("10:00 AM");
                    comboBox14.Items.Add("02:00 PM");
                    comboBox14.Items.Add("07:00 PM");
                    break;

                case "French":
                    label13.Text = "Département de Psychiatrie";
                    label14.Text = "Prix: 700 EGP";
                    button15.Text = "Confirmer";
                    comboBox7.Items.Add("Dr. Yahya El-Rakhawy");
                    comboBox14.Items.Add("10:00");
                    comboBox14.Items.Add("14:00");
                    break;

                case "Turkish":
                    label13.Text = "Psikiyatri Bölümü";
                    label14.Text = "Fiyat: 700 EGP";
                    button15.Text = "Onayla";
                    comboBox7.Items.Add("Dr. Yahya El-Rakhawy");
                    comboBox14.Items.Add("10:00 ÖÖ");
                    comboBox14.Items.Add("14:00 ÖS");
                    break;

                case "Spanish":
                    label13.Text = "Departamento de Psiquiatría";
                    label14.Text = "Precio: 700 EGP";
                    button15.Text = "Confirmar";
                    comboBox7.Items.Add("Dr. Yahya El-Rakhawy");
                    comboBox14.Items.Add("10:00 AM");
                    comboBox14.Items.Add("02:00 PM");
                    break;

                case "Italian":
                    label13.Text = "Reparto di Psichiatria";
                    label14.Text = "Prezzo: 700 EGP";
                    button15.Text = "Conferma";
                    comboBox7.Items.Add("Dr. Yahya El-Rakhawy");
                    comboBox14.Items.Add("10:00 AM");
                    comboBox14.Items.Add("14:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox7.Items.Count > 0) comboBox7.SelectedIndex = 0;
            if (comboBox14.Items.Count > 0) comboBox14.SelectedIndex = 0;
        }
        
        private void button15_Click(object sender, EventArgs e)
        {

            if (comboBox7.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار الدكتور أولاً");
            }
        }

      
    }










}
