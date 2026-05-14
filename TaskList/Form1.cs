using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskList
{
    public partial class Form1 : Form
    {
        DBDataContext DBdc = new DBDataContext();
        public Form1()
        {
            InitializeComponent();
            getTask();
        }

        private void getTask()
        {
            flowLayoutPanelTasks.Controls.Clear();
            foreach (Task t in DBdc.Tasks)
            {
                CheckBox checkBox = new CheckBox();
                checkBox.AutoSize = true;
                checkBox.Text = t.Name;
                if(t.FinishDate != null)
                {
                    checkBox.Text += $"{((DateTime)t.FinishDate).ToShortDateString()}";
                }
                checkBox.Checked = t.Done;

                checkBox.CheckedChanged += CheckBox_CheckedChanged;

                checkBox.Tag = t; 

                flowLayoutPanelTasks.Controls.Add(checkBox);
            }
            
        }

        private void CheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if(sender is CheckBox)
            {
                CheckBox checkBox = sender as CheckBox;
                

                if (checkBox.Tag is Task)
                {
                    Task t = checkBox.Tag as Task;
                    t.Done = checkBox.Checked;
                    if(t.Done)
                    {
                        t.FinishDate = DateTime.Now;
                    }
                    else
                    {
                        t.FinishDate = null;
                    }
                    DBdc.SubmitChanges();
                }
            }
            getTask();
            
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            Task newTask = new Task();
            newTask.Name = textBoxName.Text;
            textBoxName.Text = "";
            newTask.Done = false;
            newTask.FinishDate = null;

            DBdc.Tasks.InsertOnSubmit(newTask);
            DBdc.SubmitChanges();
            getTask();
        }
    }
}
