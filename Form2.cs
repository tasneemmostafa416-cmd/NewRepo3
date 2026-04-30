using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace WinFormsApp4
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }


        private void buttonEmergency_Click(object sender, EventArgs e)
        {


            // 1. إظهار البانل الخاص بالطوارئ (تأكدي من رقم البانل عندك)
            pnlDetails.Visible = true;
            pnlDetails.BringToFront();

            // 2. مسح البيانات القديمة باستخدام الأسماء الجديدة
            cmbDoctors.Items.Clear(); // كومبو الدكاترة
            comboBox6.Items.Clear();    // كومبو المواعيد

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    lblDeptName.Text = "قسم الطوارئ";
                    lblprice .Text = "سعر الكشف: 500 ج.م";
                    button1.Text = "تأكيد دخول";
                    cmbDoctors.Items.Add("د. محمد إبراهيم (طبيب طوارئ)");
                    cmbDoctors.Items.Add("د. سارة محمود (إصابات حوادث)");
                    comboBox6.Items.Add("متاح الآن (فوري)");
                    comboBox6.Items.Add("خلال 15 دقيقة");
                    break;

                case "English":
                    lblDeptName.Text = "Emergency Department";
                    lblprice .Text = "Price: 500 EGP";
                    button1.Text = "Confirm Entry";
                    cmbDoctors.Items.Add("Dr. Mohamed Ibrahim (ER)");
                    cmbDoctors.Items.Add("Dr. Sara Mahmoud (Trauma)");
                    comboBox6.Items.Add("Available Now");
                    comboBox6.Items.Add("Within 15 mins");
                    break;

                case "French":
                    lblDeptName .Text = "Urgences";
                    lblprice .Text = "Prix: 500 EGP";
                    button1.Text = "Confirmer";
                    cmbDoctors.Items.Add("Dr. Mohamed Ibrahim");
                    comboBox6.Items.Add("Disponible maintenant");
                    break;

                case "Turkish":
                    lblDeptName .Text = "Acil Servis";
                    lblprice.Text = "Fiyat: 500 EGP";
                    button1.Text = "Onayla";
                    cmbDoctors.Items.Add("Dr. Mohamed Ibrahim");
                    comboBox6.Items.Add("Hemen müsait");
                    break;

                case "Spanish":
                    lblDeptName.Text = "Emergencias";
                    lblprice .Text = "Precio: 500 EGP";
                    button1.Text = "Confirmar";
                    cmbDoctors.Items.Add("Dr. Mohamed Ibrahim");
                    comboBox6.Items.Add("Disponible ahora");
                    break;

                case "Italian":
                    lblDeptName .Text = "Pronto Soccorso";
                    lblprice .Text = "Prezzo: 500 EGP";
                    button1.Text = "Conferma";
                    cmbDoctors.Items.Add("Dr. Mohamed Ibrahim");
                    comboBox6.Items.Add("Disponibile ora");
                    break;
            }

            // ضبط الاختيار التلقائي عشان ميبقاش فاضي
            if (cmbDoctors.Items.Count > 0) cmbDoctors.SelectedIndex = 0;
            if (comboBox6.Items.Count > 0) comboBox6.SelectedIndex = 0;
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // التأكد إن المريض اختار دكتور من القائمة
            if (cmbDoctors.SelectedItem != null)
            {
                // 1. فتح شاشة الدفع (تأكدي إن اسمها Form4 عندك)
                Form4 payment = new Form4();
                payment.Show();

                // 2. إخفاء الشاشة الحالية
                this.Hide();
            }
            else
            {
                // لو نسي يختار دكتور تظهرله رسالة
                MessageBox.Show("برجاء اختيار الطبيب أولاً قبل الانتقال للدفع");
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {

            // التأكد إن المريض اختار دكتور من القائمة
            if (cmbDoctors.SelectedItem != null)
            {
                // 1. فتح شاشة الدفع (تأكدي إن اسمها Form4 عندك)
                Form4 payment = new Form4();
                payment.Show();

                // 2. إخفاء الشاشة الحالية
                this.Hide();
            }
            else
            {
                // لو نسي يختار دكتور تظهرله رسالة
                MessageBox.Show("برجاء اختيار الطبيب أولاً قبل الانتقال للدفع");
            }
        }




        private void buttonICU_Click(object sender, EventArgs e)
        {
            // 1. إظهار البانل الخاص بالعناية المركزة
            btnICU_Click.Visible = true;
            btnICU_Click.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox1.Items.Clear(); // كومبو الدكاترة
            comboBox7.Items.Clear();       // كومبو المواعيد/الحالة

            // 3. فحص اللغة من Form5 وتغيير كل النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label5.Text = "قسم العناية المركزة";
                    label6.Text = "سعر اليوم: 2000 ج.م";
                    button4.Text = "تأكيد الحجز";
                    comboBox1.Items.Add("د. خالد صقر (استشاري عناية)");
                    comboBox1.Items.Add("د. منى توفيق (أخصائي رعاية مركبة)");
                    comboBox7.Items.Add("حجز فوري (سرير متاح)");
                    comboBox7.Items.Add("قائمة انتظار (خلال 24 ساعة)");
                    break;

                case "English":
                    label5.Text = "Intensive Care Unit (ICU)";
                    label6.Text = "Price/Day: 2000 EGP";
                    button4.Text = "Confirm Booking";
                    comboBox1.Items.Add("Dr. Khaled Sakr (Consultant)");
                    comboBox1.Items.Add("Dr. Mona Tawfik (Specialist)");
                    comboBox7.Items.Add("Immediate Booking");
                    comboBox7.Items.Add("Waiting List (24h)");
                    break;

                case "French":
                    label5.Text = "Unité de Soins Intensifs (USI)";
                    label6.Text = "Prix/Jour: 2000 EGP";
                    button4.Text = "Confirmer";
                    comboBox1.Items.Add("Dr. Khaled Sakr");
                    comboBox7.Items.Add("Réservation immédiate");
                    comboBox7.Items.Add("Liste d'attente");
                    break;

                case "Turkish":
                    label5.Text = "Yoğun Bakım Ünitesi (YBÜ)";
                    label6.Text = "Günlük Fiyat: 2000 EGP";
                    button4.Text = "Onayla";
                    comboBox1.Items.Add("Dr. Khaled Sakr");
                    comboBox7.Items.Add("Hemen Rezervasyon");
                    comboBox7.Items.Add("Bekleme Listesi");
                    break;

                case "Spanish":
                    label5.Text = "Unidad de Cuidados Intensivos (UCI)";
                    label6.Text = "Precio/Día: 2000 EGP";
                    button4.Text = "Confirmar";
                    comboBox1.Items.Add("Dr. Khaled Sakr");
                    comboBox7.Items.Add("Reserva inmediata");
                    comboBox7.Items.Add("Lista de espera");
                    break;

                case "Italian":
                    label5.Text = "Terapia Intensiva (TI)";
                    label6.Text = "Prezzo/Giorno: 2000 EGP";
                    button4.Text = "Conferma";
                    comboBox1.Items.Add("Dr. Khaled Sakr");
                    comboBox7.Items.Add("Prenotazione immediata");
                    comboBox7.Items.Add("Lista d'attesa");
                    break;
            }

            // ضبط الاختيار التلقائي
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            if (comboBox7.Items.Count > 0) comboBox7.SelectedIndex = 0;
        }


        private void button2_Click(object sender, EventArgs e)
        {



            if (comboBox1.SelectedItem != null)
            {
                // الانتقال لشاشة الدفع Form4
                Form4 payment = new Form4();
                payment.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("برجاء اختيار الطبيب أولاً");
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {

      
            // 1. إظهار البانل الخاص بالجراحة (تأكدي من رقم البانل عندك)
            panel2.Visible = true;
            panel2.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox2.Items.Clear();
            comboBox8.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage )
            {
                case "Arabic":
                    label3.Text = "قسم الجراحة العامة";
                    label4.Text = "سعر الكشف: 600 ج.م";
                    button4.Text = "تأكيد الحجز";
                    comboBox2.Items.Add("د. محمود حسن (استشاري جراحة عامة)");
                    comboBox2.Items.Add("د. علاء الدين (جراحة مناظير)");
                    comboBox8.Items.Add("11:00 صباحاً");
                    comboBox8.Items.Add("03:00 عصراً");
                    comboBox8.Items.Add("07:00 مساءً");
                    break;

                case "English":
                    label3.Text = "General Surgery Department";
                    label4.Text = "Price: 600 EGP";
                    button4.Text = "Confirm Booking";
                    comboBox2.Items.Add("Dr. Mahmoud Hassan (Consultant)");
                    comboBox2.Items.Add("Dr. Alaa El-Din (Laparoscopy)");
                    comboBox8.Items.Add("11:00 AM");
                    comboBox8.Items.Add("03:00 PM");
                    comboBox8.Items.Add("07:00 PM");
                    break;

                case "French":
                    label3.Text = "Département de Chirurgie";
                    label4  .Text = "Prix: 600 EGP";
                    button4.Text = "Confirmer";
                    comboBox2.Items.Add("Dr. Mahmoud Hassan");
                    comboBox8.Items.Add("11:00");
                    comboBox8.Items.Add("15:00");
                    break;

                case "Turkish":
                    label3.Text = "Genel Cerrahi Bölümü";
                    label4  .Text = "Fiyat: 600 EGP";
                    button4.Text = "Onayla";
                    comboBox2.Items.Add("Dr. Mahmoud Hassan");
                    comboBox8.Items.Add("11:00 ÖÖ");
                    comboBox8.Items.Add("15:00 ÖS");
                    break;

                case "Spanish":
                    label3.Text = "Departamento de Cirugía";
                    label4.Text = "Precio: 600 EGP";
                    button4.Text = "Confirmar";
                    comboBox2.Items.Add("Dr. Mahmoud Hassan");
                    comboBox8.Items.Add("11:00 AM");
                    comboBox8.Items.Add("03:00 PM");
                    break;

                case "Italian":
                    label3.Text = "Reparto di Chirurgia";
                    label4.Text = "Prezzo: 600 EGP";
                    button4.Text = "Conferma";
                    comboBox2.Items.Add("Dr. Mahmoud Hassan");
                    comboBox8.Items.Add("11:00 AM");
                    comboBox8.Items.Add("15:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox2.Items.Count > 0) comboBox2.SelectedIndex = 0;
            if (comboBox8.Items.Count > 0) comboBox8.SelectedIndex = 0;
        }
        

        private void button4_Click(object sender, EventArgs e)
        {


            // التأكد إن المريض اختار دكتور من comboBox2
            if (comboBox2.SelectedItem != null)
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

        private void button6_Click(object sender, EventArgs e)
        {

         
            // 1. إظهار البانل الخاص بالباطنة
            panel3.Visible = true;
            panel3.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox3.Items.Clear();
            comboBox9.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage )
            {
                case "Arabic":
                    label0.Text = "قسم الأمراض الباطنية";
                    label2.Text = "سعر الكشف: 350 ج.م";
                    button5.Text = "تأكيد الحجز";
                    comboBox3.Items.Add("د. هاني عارف (استشاري أمراض باطنة)");
                    comboBox3.Items.Add("د. سمية الغزالي (أخصائي كبد وجهاز هضمي)");
                    comboBox9.Items.Add("09:00 صباحاً");
                    comboBox9.Items.Add("12:00 ظهراً");
                    comboBox9.Items.Add("04:00 عصراً");
                    break;

                case "English":
                    label0.Text = "Internal Medicine Department";
                    label2.Text = "Price: 350 EGP";
                    button5.Text = "Confirm Booking";
                    comboBox3.Items.Add("Dr. Hani Aref (Consultant)");
                    comboBox3.Items.Add("Dr. Somaya El-Ghazali (Gastroenterologist)");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("12:00 PM");
                    comboBox9.Items.Add("04:00 PM");
                    break;

                case "French":
                    label0.Text = "Médecine Interne";
                    label2  .Text = "Prix: 350 EGP";
                    button5.Text = "Confirmer";
                    comboBox3.Items.Add("Dr. Hani Aref");
                    comboBox9.Items.Add("09:00");
                    comboBox9.Items.Add("12:00");
                    break;

                case "Turkish":
                    label0.Text = "İç Hastalıkları (Dahiliye)";
                    label2  .Text = "Fiyat: 350 EGP";
                    button5.Text = "Onayla";
                    comboBox3.Items.Add("Dr. Hani Aref");
                    comboBox9.Items.Add("09:00 ÖÖ");
                    comboBox9.Items.Add("12:00 ÖS");
                    break;

                case "Spanish":
                    label0.Text = "Medicina Interna";
                    label2.Text = "Precio: 350 EGP";
                    button5.Text = "Confirmar";
                    comboBox3.Items.Add("Dr. Hani Aref");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("12:00 PM");
                    break;

                case "Italian":
                    label0.Text = "Medicina Interna";
                    label2  .Text = "Prezzo: 350 EGP";
                    button5.Text = "Conferma";
                    comboBox3.Items.Add("Dr. Hani Aref");
                    comboBox9.Items.Add("09:00 AM");
                    comboBox9.Items.Add("12:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox3.Items.Count > 0) comboBox3.SelectedIndex = 0;
            if (comboBox9.Items.Count > 0) comboBox9.SelectedIndex = 0;
        }
        

        private void button5_Click(object sender, EventArgs e)
        {

            if (comboBox3.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("من فضلك اختر دكتور الباطنة أولاً");
            }
        }

        private void button7_Click(object sender, EventArgs e) // افترضت إنه زرار الأطفال الأساسي
        {
          
            // 1. إظهار البانل الخاص بالأطفال
            panel4.Visible = true;
            panel4.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox4.Items.Clear();
            comboBox10.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage )
            {
                case "Arabic":
                    label7.Text = "قسم طب الأطفال وحديثي الولادة";
                    label8.Text = "سعر الكشف: 300 ج.م";
                    button8.Text = "تأكيد الحجز";
                    comboBox4.Items.Add("د. أحمد شقير (استشاري طب أطفال)");
                    comboBox4.Items.Add("د. نهى الجندي (أخصائي حديثي الولادة)");
                    comboBox10.Items.Add("10:00 صباحاً");
                    comboBox10.Items.Add("02:00 ظهراً");
                    comboBox10.Items.Add("06:00 مساءً");
                    break;

                case "English":
                    label7.Text = "Pediatrics Department";
                    label8.Text = "Price: 300 EGP";
                    button8.Text = "Confirm Booking";
                    comboBox4.Items.Add("Dr. Ahmed Shokeir (Consultant)");
                    comboBox4.Items.Add("Dr. Noha El-Gendy (Neonatologist)");
                    comboBox10 .Items.Add("10:00 AM");
                    comboBox10.Items.Add("02:00 PM");
                    comboBox10.Items.Add("06:00 PM");
                    break;

                case "French":
                    label7.Text = "Département de Pédiatrie";
                    label8.Text = "Prix: 300 EGP";
                    button8.Text = "Confirmer";
                    comboBox4.Items.Add("Dr. Ahmed Shokeir");
                    comboBox10.Items.Add("10:00");
                    comboBox10.Items.Add("14:00");
                    break;

                case "Turkish":
                    label7.Text = "Çocuk Sağlığı ve Hastalıkları";
                    label8.Text = "Fiyat: 300 EGP";
                    button8.Text = "Onayla";
                    comboBox4.Items.Add("Dr. Ahmed Shokeir");
                    comboBox10.Items.Add("10:00 ÖÖ");
                    comboBox10.Items.Add("14:00 ÖS");
                    break;

                case "Spanish":
                    label7.Text = "Departamento de Pediatría";
                    label8.Text = "Precio: 300 EGP";
                    button8.Text = "Confirmar";
                    comboBox4.Items.Add("Dr. Ahmed Shokeir");
                    comboBox10.Items.Add("10:00 AM");
                    comboBox10.Items.Add("02:00 PM");
                    break;

                case "Italian":
                    label7.Text = "Reparto di Pediatria";
                    label8.Text = "Prezzo: 350 EGP";
                    button8.Text = "Conferma";
                    comboBox4.Items.Add("Dr. Ahmed Shokeir");
                    comboBox10.Items.Add("10:00 AM");
                    comboBox10.Items.Add("14:00 PM");
                    break;
            }

            // اختيار أول عنصر تلقائياً
            if (comboBox4.Items.Count > 0) comboBox4.SelectedIndex = 0;
            if (comboBox10.Items.Count > 0) comboBox10.SelectedIndex = 0;
        }
        

        private void button8_Click(object sender, EventArgs e) // زرار التأكيد داخل البانل
        {
            if (comboBox4.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("من فضلك اختر دكتور الأطفال أولاً");
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {

            // 1. إظهار البانل الخاص بالنساء والتوليد
            panel5.Visible = true;
            panel5.BringToFront();

            // 2. مسح البيانات القديمة
            comboBox11.Items.Clear();
            comboBox5.Items.Clear();

            // 3. فحص اللغة من Form5 وتغيير النصوص
            switch (Program.SelectedLanguage)
            {
                case "Arabic":
                    label9.Text = "قسم النساء والتوليد";
                    label10.Text = "سعر الكشف: 450 ج.م";
                    button10.Text = "تأكيد الحجز";
                    comboBox11.Items.Add("د. ليلى الشربيني (استشاري أمراض النساء)");
                    comboBox11.Items.Add("د. مريم يوسف (أخصائي الحقن المجهري)");
                    comboBox5.Items.Add("11:00 صباحاً");
                    comboBox5.Items.Add("03:00 عصراً");
                    comboBox5.Items.Add("08:00 مساءً");
                    break;

                case "English":
                    label9.Text = "Obstetrics & Gynecology (OB-GYN)";
                    label10.Text = "Price: 450 EGP";
                    button10.Text = "Confirm Booking";
                    comboBox11.Items.Add("Dr. Layla El-Sherbini (Consultant)");
                    comboBox11.Items.Add("Dr. Mariam Youssef (IVF Specialist)");
                    comboBox5.Items.Add("11:00 AM");
                    comboBox5.Items.Add("03:00 PM");
                    comboBox5.Items.Add("08:00 PM");
                    break;

                case "French":
                    label9.Text = "Gynécologie et Obstétrique";
                    label10.Text = "Prix: 450 EGP";
                    button10.Text = "Confirmer";
                    comboBox11.Items.Add("Dr. Layla El-Sherbini");
                    comboBox5.Items.Add("11:00");
                    comboBox5.Items.Add("15:00");
                    break;

                case "Turkish":
                    label9.Text = "Kadın Hastalıkları ve Doğum";
                    label10.Text = "Fiyat: 450 EGP";
                    button10.Text = "Onayla";
                    comboBox11.Items.Add("Dr. Layla El-Sherbini");
                    comboBox5.Items.Add("11:00 ÖÖ");
                    comboBox5.Items.Add("15:00 ÖS");
                    break;

                case "Spanish":
                    label9.Text = "Ginecología y Obstetricia";
                    label10.Text = "Precio: 450 EGP";
                    button10.Text = "Confirmar";
                    comboBox11.Items.Add("Dr. Layla El-Sherbini");
                    comboBox5.Items.Add("11:00 AM");
                    comboBox5.Items.Add("03:00 PM");
                    break;

                case "Italian":
                    label9.Text = "Ginecologia e Ostetricia";
                    label10.Text = "Prezzo: 450 EGP";
                    button10.Text = "Conferma";
                    comboBox11.Items.Add("Dr. Layla El-Sherbini");
                    comboBox5.Items.Add("11:00");
                    comboBox5.Items.Add("15:00");
                    break;

        } }

        private void button10_Click(object sender, EventArgs e)
        {
            if (comboBox5.SelectedItem != null)
            {
                Form4 f4 = new Form4();
                f4.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("من فضلك اختر الطبيبة أولاً");
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {

            // فتح الفورم الجديدة
            Form6 f3 = new Form6();
            f3.Show();

            // إخفاء الفورم الحالية (الزحمة)
            this.Hide();
        }

      
    }







}
