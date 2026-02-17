using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAB_2
{
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();

            FormBorderStyle = FormBorderStyle.None;
            MaximumSize = new Size(500, 500);
            MinimumSize = new Size(500, 500);

            TransparencyKey = Color.Gold;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Form6_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.Clear(Color.Gold);
            e.Graphics.FillPolygon(Brushes.Gainsboro, new PointF[]
            {
                new PointF(this.ClientRectangle.Width *1/3, 0),    
                new PointF(this.ClientRectangle.Width * 2/3, 0),   
                new PointF(this.ClientRectangle.Width ,this.ClientRectangle.Height*1/3),   
                new PointF(this.ClientRectangle.Width ,this.ClientRectangle.Height* 2/3),   
                new PointF(this.ClientRectangle.Width* 2/3,ClientRectangle.Height),  
                new PointF(this.ClientRectangle.Width *1/3, ClientRectangle.Height),  
                new PointF(0, this.ClientRectangle.Width *2/3),    
                new PointF(0, this.ClientRectangle.Width *1/3)     
            });

            Font f = new Font(Font.Name, 25);
            e.Graphics.DrawString("Восьмиугольник", f, Brushes.Blue, 40,
               (ClientRectangle.Height / 2) - (f.Height / 2));
        }
    }
}
