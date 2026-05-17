using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MDI_pdf_ornekler_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            IsMdiContainer = true;//bu formun ana form olduğunu belirttik
      
        }
        //dropdownitems menüde belirli bir kategoriye tıklandığında o kategorinin altındaki örnekler listelenecek
        //this.formadı.shortcutkeys=keys.control | keys.s; //örneğin ctrl+s kısayolunu atar

        private void Form1_Load(object sender, EventArgs e)
        {
            ToolStripMenuItem yardimenusu = new ToolStripMenuItem("&Yardım");
            //& kullanrak direkt shortcut olarak y tuşunu atadık o yüzden tekrar....yardimenusu.ShortcutKeys = Keys.Alt | Keys.Y; yapmaya gerek yok

            ToolStripMenuItem hakkimdakismi =new ToolStripMenuItem("Hakkımda");
            // manuel olarak tuşıu atamak istediğimiz için başına & koymadık
            hakkimdakismi.ShortcutKeys = Keys.F1;

            yardimenusu.DropDownItems.Add(hakkimdakismi);
            menuStrip1.Items.Add(yardimenusu);

            hakkimdakismi.Click += Hakkimdakismi_Click;

        }
        private void Hakkimdakismi_Click(object sender, EventArgs e)
        {
            MessageBox.Show("MDI Menü Uygulaması");
        }
    }
}
