using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace RealTaskManager
{
    public partial class TaskBuilder : Form
    {
        
        public TaskBuilder()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
            FrTaskManager._instance._flowBoi.Controls.Add(new task(textBox1.Text));
            
            textBox1.Text = string.Empty;
            
        }
    }
}
