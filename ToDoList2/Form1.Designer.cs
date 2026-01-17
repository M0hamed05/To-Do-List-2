namespace ToDoList2
{
    partial class todoform
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(todoform));
            this.buttons_panel = new System.Windows.Forms.Panel();
            this.mark_as_done_btn = new System.Windows.Forms.Button();
            this.done_table_btn = new System.Windows.Forms.Button();
            this.delete_btn = new System.Windows.Forms.Button();
            this.exit_btn = new System.Windows.Forms.Button();
            this.edit_btn = new System.Windows.Forms.Button();
            this.add_btn = new System.Windows.Forms.Button();
            this.fliter_sort_groupbox = new System.Windows.Forms.GroupBox();
            this.category_filter_combobox = new System.Windows.Forms.ComboBox();
            this.category_fliter_label = new System.Windows.Forms.Label();
            this.view_combobox = new System.Windows.Forms.ComboBox();
            this.view_label = new System.Windows.Forms.Label();
            this.hide_panel_btn = new System.Windows.Forms.Button();
            this.tasks_dgv = new System.Windows.Forms.DataGridView();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.buttons_panel.SuspendLayout();
            this.fliter_sort_groupbox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tasks_dgv)).BeginInit();
            this.SuspendLayout();
            // 
            // buttons_panel
            // 
            this.buttons_panel.Controls.Add(this.mark_as_done_btn);
            this.buttons_panel.Controls.Add(this.done_table_btn);
            this.buttons_panel.Controls.Add(this.delete_btn);
            this.buttons_panel.Controls.Add(this.exit_btn);
            this.buttons_panel.Controls.Add(this.edit_btn);
            this.buttons_panel.Controls.Add(this.add_btn);
            this.buttons_panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.buttons_panel.Location = new System.Drawing.Point(0, 0);
            this.buttons_panel.Name = "buttons_panel";
            this.buttons_panel.Size = new System.Drawing.Size(200, 444);
            this.buttons_panel.TabIndex = 0;
            // 
            // mark_as_done_btn
            // 
            this.mark_as_done_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.mark_as_done_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mark_as_done_btn.Location = new System.Drawing.Point(0, 280);
            this.mark_as_done_btn.Name = "mark_as_done_btn";
            this.mark_as_done_btn.Size = new System.Drawing.Size(200, 60);
            this.mark_as_done_btn.TabIndex = 5;
            this.mark_as_done_btn.Text = "Mark As Done";
            this.mark_as_done_btn.UseVisualStyleBackColor = true;
            this.mark_as_done_btn.Click += new System.EventHandler(this.mark_as_done_btn_Click);
            // 
            // done_table_btn
            // 
            this.done_table_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.done_table_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.done_table_btn.Location = new System.Drawing.Point(0, 210);
            this.done_table_btn.Name = "done_table_btn";
            this.done_table_btn.Size = new System.Drawing.Size(200, 70);
            this.done_table_btn.TabIndex = 4;
            this.done_table_btn.Text = "Done Table";
            this.done_table_btn.UseVisualStyleBackColor = true;
            this.done_table_btn.Click += new System.EventHandler(this.done_table_btn_Click);
            // 
            // delete_btn
            // 
            this.delete_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.delete_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_btn.Location = new System.Drawing.Point(0, 140);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(200, 70);
            this.delete_btn.TabIndex = 3;
            this.delete_btn.Text = "Delete";
            this.delete_btn.UseVisualStyleBackColor = true;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click);
            // 
            // exit_btn
            // 
            this.exit_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.exit_btn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.exit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exit_btn.Location = new System.Drawing.Point(0, 399);
            this.exit_btn.Name = "exit_btn";
            this.exit_btn.Size = new System.Drawing.Size(200, 45);
            this.exit_btn.TabIndex = 2;
            this.exit_btn.Text = "Exit";
            this.exit_btn.UseVisualStyleBackColor = true;
            this.exit_btn.Click += new System.EventHandler(this.logout_btn_Click);
            // 
            // edit_btn
            // 
            this.edit_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.edit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edit_btn.Location = new System.Drawing.Point(0, 70);
            this.edit_btn.Name = "edit_btn";
            this.edit_btn.Size = new System.Drawing.Size(200, 70);
            this.edit_btn.TabIndex = 1;
            this.edit_btn.Text = "Edit";
            this.edit_btn.UseVisualStyleBackColor = true;
            this.edit_btn.Click += new System.EventHandler(this.edit_btn_Click);
            // 
            // add_btn
            // 
            this.add_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.add_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_btn.Location = new System.Drawing.Point(0, 0);
            this.add_btn.Name = "add_btn";
            this.add_btn.Size = new System.Drawing.Size(200, 70);
            this.add_btn.TabIndex = 0;
            this.add_btn.Text = "Add";
            this.add_btn.UseVisualStyleBackColor = true;
            this.add_btn.Click += new System.EventHandler(this.add_btn_Click);
            // 
            // fliter_sort_groupbox
            // 
            this.fliter_sort_groupbox.Controls.Add(this.category_filter_combobox);
            this.fliter_sort_groupbox.Controls.Add(this.category_fliter_label);
            this.fliter_sort_groupbox.Controls.Add(this.view_combobox);
            this.fliter_sort_groupbox.Controls.Add(this.view_label);
            this.fliter_sort_groupbox.Dock = System.Windows.Forms.DockStyle.Top;
            this.fliter_sort_groupbox.Location = new System.Drawing.Point(200, 0);
            this.fliter_sort_groupbox.Name = "fliter_sort_groupbox";
            this.fliter_sort_groupbox.Size = new System.Drawing.Size(678, 42);
            this.fliter_sort_groupbox.TabIndex = 2;
            this.fliter_sort_groupbox.TabStop = false;
            // 
            // category_filter_combobox
            // 
            this.category_filter_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.category_filter_combobox.FormattingEnabled = true;
            this.category_filter_combobox.Location = new System.Drawing.Point(271, 6);
            this.category_filter_combobox.Name = "category_filter_combobox";
            this.category_filter_combobox.Size = new System.Drawing.Size(100, 28);
            this.category_filter_combobox.TabIndex = 3;
            this.category_filter_combobox.SelectedIndexChanged += new System.EventHandler(this.category_filter_combobox_SelectedIndexChanged);
            // 
            // category_fliter_label
            // 
            this.category_fliter_label.AutoSize = true;
            this.category_fliter_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_fliter_label.Location = new System.Drawing.Point(173, 9);
            this.category_fliter_label.Name = "category_fliter_label";
            this.category_fliter_label.Size = new System.Drawing.Size(92, 25);
            this.category_fliter_label.TabIndex = 2;
            this.category_fliter_label.Text = "Category";
            // 
            // view_combobox
            // 
            this.view_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.view_combobox.FormattingEnabled = true;
            this.view_combobox.Location = new System.Drawing.Point(67, 6);
            this.view_combobox.Name = "view_combobox";
            this.view_combobox.Size = new System.Drawing.Size(83, 28);
            this.view_combobox.TabIndex = 1;
            this.view_combobox.SelectedIndexChanged += new System.EventHandler(this.view_combobox_SelectedIndexChanged);
            // 
            // view_label
            // 
            this.view_label.AutoSize = true;
            this.view_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.view_label.Location = new System.Drawing.Point(6, 9);
            this.view_label.Name = "view_label";
            this.view_label.Size = new System.Drawing.Size(55, 25);
            this.view_label.TabIndex = 0;
            this.view_label.Text = "View";
            // 
            // hide_panel_btn
            // 
            this.hide_panel_btn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.hide_panel_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hide_panel_btn.Location = new System.Drawing.Point(750, 6);
            this.hide_panel_btn.Name = "hide_panel_btn";
            this.hide_panel_btn.Size = new System.Drawing.Size(115, 30);
            this.hide_panel_btn.TabIndex = 4;
            this.hide_panel_btn.Text = "Hide Panel";
            this.hide_panel_btn.UseVisualStyleBackColor = true;
            this.hide_panel_btn.Click += new System.EventHandler(this.hide_panel_btn_Click);
            // 
            // tasks_dgv
            // 
            this.tasks_dgv.AllowUserToAddRows = false;
            this.tasks_dgv.AllowUserToDeleteRows = false;
            this.tasks_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.tasks_dgv.BackgroundColor = System.Drawing.Color.LightGray;
            this.tasks_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.tasks_dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tasks_dgv.Location = new System.Drawing.Point(200, 42);
            this.tasks_dgv.Name = "tasks_dgv";
            this.tasks_dgv.ReadOnly = true;
            this.tasks_dgv.RowHeadersVisible = false;
            this.tasks_dgv.RowHeadersWidth = 62;
            this.tasks_dgv.RowTemplate.Height = 28;
            this.tasks_dgv.Size = new System.Drawing.Size(678, 402);
            this.tasks_dgv.TabIndex = 3;
            // 
            // todoform
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.exit_btn;
            this.ClientSize = new System.Drawing.Size(878, 444);
            this.Controls.Add(this.tasks_dgv);
            this.Controls.Add(this.hide_panel_btn);
            this.Controls.Add(this.fliter_sort_groupbox);
            this.Controls.Add(this.buttons_panel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "todoform";
            this.Text = "To Do List";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.todoform_KeyDown);
            this.buttons_panel.ResumeLayout(false);
            this.fliter_sort_groupbox.ResumeLayout(false);
            this.fliter_sort_groupbox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tasks_dgv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel buttons_panel;
        private System.Windows.Forms.Button edit_btn;
        private System.Windows.Forms.Button add_btn;
        private System.Windows.Forms.Button exit_btn;
        private System.Windows.Forms.Button delete_btn;
        private System.Windows.Forms.GroupBox fliter_sort_groupbox;
        private System.Windows.Forms.Button done_table_btn;
        private System.Windows.Forms.DataGridView tasks_dgv;
        private System.Windows.Forms.Label view_label;
        private System.Windows.Forms.ComboBox view_combobox;
        private System.Windows.Forms.ComboBox category_filter_combobox;
        private System.Windows.Forms.Label category_fliter_label;
        private System.Windows.Forms.Button mark_as_done_btn;
        private System.Windows.Forms.Button hide_panel_btn;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}

