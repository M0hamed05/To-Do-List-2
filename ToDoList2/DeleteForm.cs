using System;
using System.Collections.Generic;
using System.Windows.Forms;
using ToDoBussinessLayer;
namespace ToDoList2
{
    public partial class DeleteForm : Form
    {
        public DeleteForm()
        {
            InitializeComponent();
            get_categories_for_combobox();
            get_tasks_for_combobox();
        }


        private void get_categories_for_combobox()
        {
            //List<string> categories_combobox = ToDoBLL.get_categories();//by this you remove it form the location,in some way maybe insecure
            //List<string> categories_combobox = new List<string>();
            //categories_combobox = ToDoBLL.get_categories(); // dude still may affect the refernce

            List<string> categories_combobox = new List<string>(ToDoBLL.get_categories());//have a good day

            categories_combobox.Remove("None");

            category_combobox.DataSource = null;//more secured
            category_combobox.DataSource = categories_combobox;
        }

        private void get_tasks_for_combobox()
        {
            List<string> tasks_combobox = new List<string>(ToDoBLL.get_tasks_only());//have a good day

            delete_task_combo_box.DataSource = null;
            delete_task_combo_box.DataSource = tasks_combobox;
        }

        private bool delete_taskdone = false;
        private bool delete_categorydone = false;

        private void delete_category_btn_Click(object sender, EventArgs e)
        {
            if (ToDoBLL.delete_category(category_combobox.Text))
            {
                result_delete_label.Text = "Category Deleted Successfully!";
                get_categories_for_combobox();
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                delete_categorydone = true;
            }
            else
            {
                result_delete_label.Text = "Error Deleting Category!";
                delete_categorydone = false;
            }
        }

        private void delete_task_btn_Click(object sender, EventArgs e)
        {
            if (ToDoBLL.delete_task(delete_task_combo_box.Text))
            {
                result_delete_label.Text = "Task Deleted Successfully!";
                get_tasks_for_combobox();
                ((todoform)Application.OpenForms["todoform"]).refersh_all();


                delete_taskdone = true;
            }
            else
            {
                result_delete_label.Text = "Error Deleting Task!";
                delete_taskdone = false;
            }
        }

        private void ok_delete_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DeleteForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (delete_task_combo_box.Focused) delete_task_btn.PerformClick();

                else if (category_combobox.Focused) delete_category_btn.PerformClick();
                e.SuppressKeyPress = true;//disable sound
            }
        }
    }
}
