using System;
using System.Collections.Generic;

using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class MarkAsDoneForm : Form
    {
        public MarkAsDoneForm()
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

        private void done_btn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(task_combo_box.Text))
            {
                result_done_label.Text = "No task to Done!";
            }
            
            if (ToDoBLL.update_case(task_combo_box.Text))
            {
                result_done_label.Text = "Well done!";
                get_tasks_for_combobox();

                //do the refersh here
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
            }
            else
            {
                result_done_label.Text = "Error!";

            }

            if(move_task_checkbox.Checked)
            {
                if (ToDoBLLDone.move_task_to_done_table(task_combo_box.Text))
                {
                    get_tasks_for_combobox();

                    //do the refersh here
                    ((todoform)Application.OpenForms["todoform"]).refersh_all();
                }
                else
                {
                    result_done_label.Text = "Error!";

                }
            }
        }

        private void ok_done_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MarkAsDoneForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (task_combo_box.Focused) done_btn.PerformClick();
                e.SuppressKeyPress = true;//disable sound
            }

        }
    }
}
