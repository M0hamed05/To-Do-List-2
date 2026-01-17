using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class EditForm : Form
    {
        public EditForm()
        {
            InitializeComponent();
            get_categories_for_combobox();
            old_task_combobox.DataSource = ToDoBLL.get_tasks_only();

        }

        private bool edit_taskdone = false;
        private bool edit_categorydone = false;

        private void get_categories_for_combobox()
        {
            //List<string> categories_combobox = ToDoBLL.get_categories();//by this you remove it form the location,in some way maybe insecure
            //List<string> categories_combobox = new List<string>();
            //categories_combobox = ToDoBLL.get_categories(); // dude still may affect the refernce

            List<string> categories_combobox = new List<string>(ToDoBLL.get_categories());//have a good day

            categories_combobox.Remove("None");

            old_category_combobox.DataSource = null;//more secured
            old_category_combobox.DataSource = categories_combobox;
        }

        private void edit_task_btn_Click(object sender, EventArgs e)
        {
            if(old_task_combobox.Text == edit_task_textbox.Text)
            {
                result_edit_label.Text = "No change to save!";
                return;
            }

            if (ToDoBLL.edit_task(old_task_combobox.Text, edit_task_textbox.Text))
            {
                result_edit_label.Text = "Task Edited Successfully!";
                old_task_combobox.DataSource = null;//more secured
                old_task_combobox.DataSource = ToDoBLL.get_tasks_only();
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                edit_taskdone = true;
            }
            else
            {
                result_edit_label.Text = "Error Editing the task!";
                edit_taskdone = false;
            }

        }

        private void edit_category_btn_click(object sender, EventArgs e)
        {
            if(old_category_combobox.Text == edit_category_textbox.Text)
            {
                result_edit_label.Text = "No change to save!";
                return;
            }

            if (ToDoBLL.edit_category(old_category_combobox.Text,edit_category_textbox.Text))
            {

                result_edit_label.Text = "category Edited successfully!";
                get_categories_for_combobox();
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                edit_categorydone = true;
            }
            else
            {
                result_edit_label.Text = "Error Editing the category!";
                edit_categorydone = false;
            }

        }

        private void Ok_edit_btn_Click(object sender, EventArgs e)
        {
            if (!edit_taskdone && !string.IsNullOrWhiteSpace(edit_task_textbox.Text))//instead of !=null
            {
                if ((MessageBox.Show("Nothing saved!\nDo you want to Edit the task?", "Info",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)) == DialogResult.Yes)
                {
                    if (ToDoBLL.edit_task(old_task_combobox.Text, edit_task_textbox.Text))
                    {
                        ((todoform)Application.OpenForms["todoform"]).refersh_all();
                        MessageBox.Show("Task Edited Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error Editing the task!");
                    }
                }
            }

            if (!edit_categorydone && !string.IsNullOrWhiteSpace(edit_category_textbox.Text))//instead of !=null
            {
                if ((MessageBox.Show("Nothing saved!\nDo you want to Edit the Category?", "Info",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)) == DialogResult.Yes)
                {
                    if (ToDoBLL.edit_category(old_category_combobox.Text, edit_category_textbox.Text))
                    {
                        MessageBox.Show("Category Edited Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error Editing the Category!");
                    }
                }
            }
            this.Close();

        }

        private void EditForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (edit_task_textbox.Focused) edit_task_btn.PerformClick();

                else if (edit_category_textbox.Focused) edit_category_btn.PerformClick();
                e.SuppressKeyPress = true;//disable sound
            }
        }
    }
}
