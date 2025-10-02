using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing;

namespace forms2
{
    public class Mainform : Form
    {
        Button firstbutton = new Button();
        TextBox firstBox = new TextBox();
        TextBox secondBox = new TextBox();

        public Mainform()
        {
            this.Text = "Prijava";
            this.Size = new System.Drawing.Size(640, 480);
            firstbutton.Text = "Prijava";
            firstbutton.Location = new System.Drawing.Point(100, 100);
            firstBox.Location = new System.Drawing.Point(20, 20);
            firstBox.Text = "Upiši korisničko ime: ";
            secondBox.Location = new System.Drawing.Point(20, 60);
            secondBox.Text = "Upiši lozinku:";
            this.Controls.Add(firstbutton);
            this.Controls.Add(firstBox);
            this.Controls.Add(secondBox);

            firstbutton.Click += firstbutton_Click;
        }

        private void firstbutton_Click(object sender, EventArgs e)
        {
            if (firstBox.Text == "marko.vukas4" && secondBox.Text == "1111")
            {
                MessageBox.Show("Prijava uspješna!!");
            }
            else
            {
                MessageBox.Show("Prijava nije uspješna??");
            
            }
        }
    }
}