using System;
using System.Collections.Generic;
using System.Data;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class todoform : Form
    {

        public void refersh_all()
        {
            List<string> categories = new List<string>(ToDoBLL.get_categories());
            categories.Insert(0, "All");
            category_filter_combobox.DataSource = categories;

            view_combobox.DataSource = ToDoBLL.get_views();
            tasks_dgv.DataSource = ToDoBLL.get_tasks(view_combobox.Text);
        }

        private void format_view()
        {
            if (tasks_dgv.Columns.Count == 0) return;

            if (view_combobox.Text == "Full")
            {
                tasks_dgv.Columns["TaskID"].Visible = false;

                tasks_dgv.Columns["Task"].DisplayIndex = 1;

                tasks_dgv.Columns["Category"].DisplayIndex = 2;
                tasks_dgv.Columns["Category"].Width = 60;

                tasks_dgv.Columns["Start Date"].DisplayIndex = 3;
                tasks_dgv.Columns["Start Date"].Width = 60;

                tasks_dgv.Columns["Case"].DisplayIndex = 4;
                tasks_dgv.Columns["Case"].Width = 60;
            }
            else
            {
                tasks_dgv.Columns["Task"].FillWeight = 60;
                tasks_dgv.Columns["Category"].FillWeight = 20;
                tasks_dgv.Columns["Case"].FillWeight = 20;
            }
        }

        bool panel_hided = false;

        public todoform()
        {
            InitializeComponent();
            refersh_all();
            format_view();

            change_cursor();
            tooltip_apply();
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            AddForm addform = new AddForm();
            addform.ShowDialog();
            //refersh_all();
        }

        private void edit_btn_Click(object sender, EventArgs e)
        {
            EditForm editform = new EditForm();
            editform.ShowDialog();
            //refersh_all();
        }

        private void delete_btn_Click(object sender, EventArgs e)
        {
            DeleteForm delteForm = new DeleteForm();
            delteForm.ShowDialog();
            //refersh_all();
        }

        private void done_table_btn_Click(object sender, EventArgs e)
        {
            DoneForm doneform = new DoneForm();
            //doneform.Show(this);//makes this owenr
            doneform.Show();
            //refersh will be done after actions in case there are no action
        }

        private void view_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            tasks_dgv.DataSource = ToDoBLL.get_tasks(view_combobox.Text, category_filter_combobox.Text);
            format_view();
        }

        private void category_filter_combobox_SelectedIndexChanged(object sender, EventArgs e)
        {
            //didnt add datasorce = null because not prefered here dgv it self creates new table
            tasks_dgv.DataSource = ToDoBLL.get_tasks(view_combobox.Text, category_filter_combobox.Text);
            format_view();
        }

        private void mark_as_done_btn_Click(object sender, EventArgs e)
        {
            MarkAsDoneForm markAsDoneForm = new MarkAsDoneForm();
            markAsDoneForm.Show();
        }

        private void logout_btn_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to close this?", "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
                == DialogResult.Yes)
                this.Close();
        }

        private void hide_panel_btn_Click(object sender, EventArgs e)
        {
            buttons_panel.Visible = panel_hided;
            panel_hided = !buttons_panel.Visible;
            hide_panel_btn.Text = buttons_panel.Visible ? "Hide Panel" : "Show Panel";

        }

        private void todoform_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && Form.ActiveForm is todoform)
            {
                switch (e.KeyCode)
                {
                    case Keys.A: add_btn.PerformClick(); break;
                    case Keys.E: edit_btn.PerformClick(); break;
                    case Keys.D: delete_btn.PerformClick(); break;
                    case Keys.T: done_table_btn.PerformClick(); break;
                    case Keys.M: mark_as_done_btn.PerformClick(); break;
                    case Keys.V: view_combobox.Focus(); break;
                    case Keys.C: category_filter_combobox.Focus(); break;
                    case Keys.H: hide_panel_btn.PerformClick(); break;
                }
            }
        }

        private void change_cursor()
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button) ctrl.Cursor = Cursors.Hand;
            }

            foreach (Control ctrl in this.buttons_panel.Controls)
            {
                if (ctrl is Button) ctrl.Cursor = Cursors.Hand;
            }

        }

        private void tooltip_apply()
        {
            Dictionary<Control, string> toolTipsDictonary = new Dictionary<Control, string>
            {
                { this.add_btn, "add task or cateogry (Ctrl + A)" },
                { this.edit_btn, "Edit task or categor (Ctrl + E)"},
                { this.delete_btn, "Delete task or category (Ctrl + D)" },
                {this.done_table_btn, "Done table (Ctrl + T)" },
                {this.mark_as_done_btn, "Set task as done (Ctrl + M)" },
                {this.hide_panel_btn, "Hide button or show them (Ctrl + H)" },
                {this.category_filter_combobox, "Group tasks by categories (Ctrl + C)" },
                { this.view_combobox, "Short or Fullview (Ctrl + V)" }
            };

            foreach (var ctrl in toolTipsDictonary)
            {
                toolTip1.SetToolTip(ctrl.Key, ctrl.Value);
            }
        }
    }
}

