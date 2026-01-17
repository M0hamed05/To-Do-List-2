using System;
using System.Linq;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class AddForm : Form
    {
        public AddForm()
        {
            InitializeComponent();
            category_add_combobox.DataSource = ToDoBLL.get_categories();
            
        }

        private bool addtaskdone = false;
        private bool addcategorydone = false;

        private void addtask_btn_Click(object sender, EventArgs e)
        {

            if (ToDoBLL.add_task(task_textbox.Text, category_add_combobox.Text))
            {
                result_add_label.Text = "Task Added Successfully!";
                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                addtaskdone = true;
            }
            else
            {
                result_add_label.Text = "Error Adding the task!";
                addtaskdone = false;
            }
        }

        private void add_category_btn_Click(object sender, EventArgs e)
        {
            if (ToDoBLL.add_category(category_textbox.Text))
            {
                result_add_label.Text = "Category Added Successfully!";
                category_add_combobox.DataSource = null;
                category_add_combobox.DataSource = ToDoBLL.get_categories();

                ((todoform)Application.OpenForms["todoform"]).refersh_all();
                addcategorydone = true;
            }
            else
            {
                result_add_label.Text = "Error Adding the Category!";
                addcategorydone = false;
            }
        }
        
        private void ok_add_btn_Click(object sender, EventArgs e)
        {
            if (!addtaskdone && !string.IsNullOrWhiteSpace(task_textbox.Text))//instead of !=null
            {
                if((MessageBox.Show("Nothing saved!\nDo you want to save the task?", "Info",
                    MessageBoxButtons.YesNo,MessageBoxIcon.Warning)) == DialogResult.Yes)
                {
                    if (ToDoBLL.add_task(task_textbox.Text, category_add_combobox.Text))
                    {
                        ((todoform)Application.OpenForms["todoform"]).refersh_all();
                        MessageBox.Show("Task Added Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error Adding the task!");
                    }
                }
            }

            if (!addcategorydone && !string.IsNullOrWhiteSpace(category_textbox.Text))//instead of !=null
            {
                if ((MessageBox.Show("Nothing saved!\nDo you want to save the Category?", "Info",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning)) == DialogResult.Yes)
                {
                    if (ToDoBLL.add_task(task_textbox.Text, category_add_combobox.Text))
                    {
                        MessageBox.Show("Category Added Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error Adding the Category!");
                    }
                }
            }
            //actiondone = false; no nned to this here because this.close() broke the object
            this.Close();
            
        }

        private void AddForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (category_textbox.Focused) add_category_btn.PerformClick();

                else if (task_textbox.Focused) add_task_btn.PerformClick();
                e.SuppressKeyPress = true;//disable sound
            }
        }
    }
}
