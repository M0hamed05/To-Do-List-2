using System;
using System.Windows.Forms;
using ToDoBussinessLayer;

namespace ToDoList2
{
    public partial class DoneForm : Form
    {
        public void refersh_all()
        {
            donetask_dgv.DataSource = ToDoBLLDone.get_done_tasks_table();
            if (donetask_dgv.Columns.Count > 0)
            {
                donetask_dgv.Columns["DoneTaskID"].Visible = false;
                donetask_dgv.Columns["TaskID"].Visible = false;

                donetask_dgv.Columns["Task"].FillWeight = 300;
            }
        }

        public DoneForm()
        {
            InitializeComponent();
            refersh_all();
        }

        private void add_btn_Click(object sender, EventArgs e)
        {
            AddDoneForm addDoneForm = new AddDoneForm();
            addDoneForm.ShowDialog();
            //refersh will done after action
        }


        private void delete_btn_Click(object sender, EventArgs e)
        {
            DeleteDoneForm deleteDoneForm = new DeleteDoneForm();
            deleteDoneForm.ShowDialog();
            //refersh will done after action

        }

        private void ok_done_btn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void DoneForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Control && Form.ActiveForm is todoform)
            {
                switch (e.KeyCode)
                {
                    case Keys.A: add_btn.PerformClick(); break;
                    case Keys.D: delete_btn.PerformClick(); break;
                }
            }
        }
    }
}
