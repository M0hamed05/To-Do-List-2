namespace ToDoList2
{
    partial class DoneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DoneForm));
            this.donetask_dgv = new System.Windows.Forms.DataGridView();
            this.buttons_panel = new System.Windows.Forms.Panel();
            this.delete_btn = new System.Windows.Forms.Button();
            this.ok_done_btn = new System.Windows.Forms.Button();
            this.add_btn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.donetask_dgv)).BeginInit();
            this.buttons_panel.SuspendLayout();
            this.SuspendLayout();
            // 
            // donetask_dgv
            // 
            this.donetask_dgv.AllowUserToAddRows = false;
            this.donetask_dgv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.donetask_dgv.BackgroundColor = System.Drawing.Color.LightGray;
            this.donetask_dgv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.donetask_dgv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.donetask_dgv.Location = new System.Drawing.Point(200, 0);
            this.donetask_dgv.Name = "donetask_dgv";
            this.donetask_dgv.ReadOnly = true;
            this.donetask_dgv.RowHeadersVisible = false;
            this.donetask_dgv.RowHeadersWidth = 62;
            this.donetask_dgv.RowTemplate.Height = 28;
            this.donetask_dgv.Size = new System.Drawing.Size(578, 344);
            this.donetask_dgv.TabIndex = 4;
            // 
            // buttons_panel
            // 
            this.buttons_panel.Controls.Add(this.delete_btn);
            this.buttons_panel.Controls.Add(this.ok_done_btn);
            this.buttons_panel.Controls.Add(this.add_btn);
            this.buttons_panel.Dock = System.Windows.Forms.DockStyle.Left;
            this.buttons_panel.Location = new System.Drawing.Point(0, 0);
            this.buttons_panel.Name = "buttons_panel";
            this.buttons_panel.Size = new System.Drawing.Size(200, 344);
            this.buttons_panel.TabIndex = 3;
            // 
            // delete_btn
            // 
            this.delete_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.delete_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_btn.Location = new System.Drawing.Point(0, 75);
            this.delete_btn.Name = "delete_btn";
            this.delete_btn.Size = new System.Drawing.Size(200, 75);
            this.delete_btn.TabIndex = 3;
            this.delete_btn.Text = "Delete";
            this.delete_btn.UseVisualStyleBackColor = true;
            this.delete_btn.Click += new System.EventHandler(this.delete_btn_Click);
            // 
            // ok_done_btn
            // 
            this.ok_done_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_done_btn.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.ok_done_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_done_btn.Location = new System.Drawing.Point(0, 299);
            this.ok_done_btn.Name = "ok_done_btn";
            this.ok_done_btn.Size = new System.Drawing.Size(200, 45);
            this.ok_done_btn.TabIndex = 2;
            this.ok_done_btn.Text = "Ok";
            this.ok_done_btn.UseVisualStyleBackColor = true;
            this.ok_done_btn.Click += new System.EventHandler(this.ok_done_btn_Click);
            // 
            // add_btn
            // 
            this.add_btn.Dock = System.Windows.Forms.DockStyle.Top;
            this.add_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_btn.Location = new System.Drawing.Point(0, 0);
            this.add_btn.Name = "add_btn";
            this.add_btn.Size = new System.Drawing.Size(200, 75);
            this.add_btn.TabIndex = 0;
            this.add_btn.Text = "Add";
            this.add_btn.UseVisualStyleBackColor = true;
            this.add_btn.Click += new System.EventHandler(this.add_btn_Click);
            // 
            // DoneForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_done_btn;
            this.ClientSize = new System.Drawing.Size(778, 344);
            this.Controls.Add(this.donetask_dgv);
            this.Controls.Add(this.buttons_panel);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "DoneForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DoneForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DoneForm_KeyDown);
            ((System.ComponentModel.ISupportInitialize)(this.donetask_dgv)).EndInit();
            this.buttons_panel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView donetask_dgv;
        private System.Windows.Forms.Panel buttons_panel;
        private System.Windows.Forms.Button delete_btn;
        private System.Windows.Forms.Button ok_done_btn;
        private System.Windows.Forms.Button add_btn;
    }
}