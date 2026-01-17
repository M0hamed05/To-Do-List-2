using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class DeleteDoneForm : Form
    {
        public DeleteDoneForm()
        {
            InitializeComponent();
            get_tasks_for_combobox();
        }

        private void get_tasks_for_combobox()
        {
            List<string> tasks_combobox = new List<string>(ToDoBLLDone.get_done_tasks_only());

            task_combo_box.DataSource = null;
            task_combo_box.DataSource = tasks_combobox;
        }

        private void deletetask_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(task_combo_box.Text))
            {
                result_delete_label.Text = "No task to Delete!";
            }

            if (ToDoBLLDone.delete_done_task(task_combo_box.Text))
            {
                result_delete_label.Text = "Task Deleted Successfully!";
                get_tasks_for_combobox();

                //do the refersh here
                ((DoneForm)Application.OpenForms["DoneForm"]).refersh_all();
            }
            else
            {
                result_delete_label.Text = "Error Deleting the task!";

            }
        }

        private void ok_delete_btn_Click(object sender, EventArgs e)
        {
           Close();
        }

        private void DeleteDoneForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (task_combo_box.Focused) deletetask_btn.PerformClick();
            e.SuppressKeyPress = true;//disable sound
        }
    }
}
