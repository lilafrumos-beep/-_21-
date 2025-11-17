using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Лилия_21ИС
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // описываем переменные
            int x, y, c;

            // пытаемся преобразовать строку из textBox1.Text в целое число
            bool rez1 = int.TryParse(textBox1.Text, out x);
            if (rez1 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox1.Text + "!");
                return; // заканчиваем работу метода
            }

            // пытаемся преобразовать строку из textBox2.Text в целое число
            bool rez2 = int.TryParse(textBox2.Text, out y); // исправлено: было 'b', должно быть 'y'
            if (rez2 == false) // если возникла ошибка преобразования
            {
                // то выводим сообщение и заканчиваем работу метода
                MessageBox.Show("Неверный формат числа " + textBox2.Text + "!");
                return; // заканчиваем работу метода
            }

            c = x + y;
            string cStr = c.ToString();
            label4.Text = cStr;
            // return; // этот return не обязателен, так как метод и так завершится
        }
    }
}
