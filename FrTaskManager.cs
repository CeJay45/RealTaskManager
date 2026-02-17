using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RealTaskManager.Properties;
using System.IO;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace RealTaskManager
{
    public partial class FrTaskManager : Form
    {
        

        public static FrTaskManager _instance;
        public static FrTaskManager Instance2;
        
        public FlowLayoutPanel _flowBoi;
        public bool autoSave;
        string _path;
        public List<string> taskListName = new List<string>();
        public bool LoadFinish = false;
        public List<string> FinishedTasks = new List<string>();

        public FrTaskManager()
        {


            _path = Application.UserAppDataPath;
            _path = Path.Combine(_path, "saveFile.txt");
            
            InitializeComponent();
            _instance = this;
            _flowBoi = flowLayoutPanel1;
            autoSave = Properties.Settings.Default.Autosavestate;
            autoSaveToolStripMenuItem.Checked = Properties.Settings.Default.Autosavestate;
            Loadcontent();




        }





        private void taskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            TaskBuilder Obfor = new TaskBuilder();
            Obfor.Show();

        }

        public void ManualSave()
        {
            using (StreamWriter sw = new StreamWriter(_path))
            {
                var serializedObject = JsonConvert.SerializeObject(taskListName);



                sw.Write(serializedObject);










            }
        }



        private void Loadcontent()
        {
            string content;
            using (StreamReader sr = new StreamReader(_path))
            {
                content = sr.ReadToEnd();

            }
            taskListName = Newtonsoft.Json.JsonConvert.DeserializeObject<List<string>>(content);
            int i = 0;
            while (i < taskListName.Count)
            {
                
                flowLayoutPanel1.Controls.Add(new task(taskListName[i]));
                i++;
            
            
            }
            LoadFinish = true;
        }
        private void autoSaveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManualSave();
            autoSave = !autoSave;
            autoSaveToolStripMenuItem.Checked = autoSave;
            Properties.Settings.Default.Autosavestate = autoSave;
            Properties.Settings.Default.Save();
        }

        private void saveToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ManualSave();
        }
    }
}
