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
    public partial class task : UserControl
    {
        public static task instance;
        public string Name;
        bool inUse = true;
        public task(string textInhalt)
        {
            
            InitializeComponent();
            label1.Text = textInhalt;
            instance = this;    
            Name = textInhalt;
            if (FrTaskManager._instance.LoadFinish == true)
            {
                FrTaskManager._instance.taskListName.Add(this.Name);

                if (FrTaskManager._instance.autoSave == true)
                {
                    FrTaskManager._instance.ManualSave();
                }
            }
        }

        private void Finished_Click(object sender, EventArgs e)
        {
            FrTaskManager._instance._flowBoi.Controls.Remove(this);

            FrTaskManager._instance.FinishedTasks.Add(this.Name);
            FrTaskManager._instance.taskListName.Remove(this.Name);
            if (inUse == false)

            inUse = false;
            if (FrTaskManager._instance.autoSave == true)
            {
                FrTaskManager._instance.ManualSave();
            }
        }
    }
}
