using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class AddDoneForm : Form
    {
        public AddDoneForm()
        {
            InitializeComponent();
            get_tasks_for_combobox();
        }
        private void get_tasks_for_combobox()
        {
            List<string> tasks_combobox = new List<string>(ToDoBLL.get_tasks_only());

            task_combo_box.DataSource = null;
            task_combo_box.DataSource = tasks_combobox;
        }

        private void addtask_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(task_combo_box.Text))
            {
                result_add_done_label.Text = "No task to add!";
            }

            if (ToDoBLLDone.move_task_to_done_table(task_combo_box.Text))
            {
                result_add_done_label.Text = "Task Added Successfully!";
                get_tasks_for_combobox();

                //do the refersh here
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                ((DoneForm)Application.OpenForms["DoneForm"]).refersh_all();
            }
            else
            {
                result_add_done_label.Text = "Error adding the task!";

            }
        }

        private void ok_add_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void AddDoneForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (task_combo_box.Focused) addtask_btn.PerformClick();

            e.SuppressKeyPress = true;//disable sound
        }
    }
}
