namespace ToDoList2
{
    partial class AddDoneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddDoneForm));
            this.task_label = new System.Windows.Forms.Label();
            this.ok_add_btn = new System.Windows.Forms.Button();
            this.addtask_btn = new System.Windows.Forms.Button();
            this.task_combo_box = new System.Windows.Forms.ComboBox();
            this.result_add_done_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // task_label
            // 
            this.task_label.AutoSize = true;
            this.task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_label.Location = new System.Drawing.Point(17, 13);
            this.task_label.Name = "task_label";
            this.task_label.Size = new System.Drawing.Size(56, 25);
            this.task_label.TabIndex = 2;
            this.task_label.Text = "Task";
            // 
            // ok_add_btn
            // 
            this.ok_add_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_add_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_add_btn.Location = new System.Drawing.Point(435, 49);
            this.ok_add_btn.Name = "ok_add_btn";
            this.ok_add_btn.Size = new System.Drawing.Size(150, 36);
            this.ok_add_btn.TabIndex = 9;
            this.ok_add_btn.Text = "Ok";
            this.ok_add_btn.UseVisualStyleBackColor = true;
            this.ok_add_btn.Click += new System.EventHandler(this.ok_add_btn_Click);
            // 
            // addtask_btn
            // 
            this.addtask_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addtask_btn.Location = new System.Drawing.Point(435, 7);
            this.addtask_btn.Name = "addtask_btn";
            this.addtask_btn.Size = new System.Drawing.Size(150, 36);
            this.addtask_btn.TabIndex = 10;
            this.addtask_btn.Text = "Add Task";
            this.addtask_btn.UseVisualStyleBackColor = true;
            this.addtask_btn.Click += new System.EventHandler(this.addtask_btn_Click);
            // 
            // task_combo_box
            // 
            this.task_combo_box.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.task_combo_box.FormattingEnabled = true;
            this.task_combo_box.Location = new System.Drawing.Point(79, 13);
            this.task_combo_box.Name = "task_combo_box";
            this.task_combo_box.Size = new System.Drawing.Size(350, 28);
            this.task_combo_box.TabIndex = 12;
            // 
            // result_add_done_label
            // 
            this.result_add_done_label.AutoSize = true;
            this.result_add_done_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_add_done_label.Location = new System.Drawing.Point(17, 60);
            this.result_add_done_label.Name = "result_add_done_label";
            this.result_add_done_label.Size = new System.Drawing.Size(27, 25);
            this.result_add_done_label.TabIndex = 13;
            this.result_add_done_label.Text = "   ";
            // 
            // AddDoneForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_add_btn;
            this.ClientSize = new System.Drawing.Size(603, 94);
            this.Controls.Add(this.result_add_done_label);
            this.Controls.Add(this.task_combo_box);
            this.Controls.Add(this.addtask_btn);
            this.Controls.Add(this.ok_add_btn);
            this.Controls.Add(this.task_label);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "AddDoneForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "AddDoneForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AddDoneForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label task_label;
        private System.Windows.Forms.Button ok_add_btn;
        private System.Windows.Forms.Button addtask_btn;
        private System.Windows.Forms.ComboBox task_combo_box;
        private System.Windows.Forms.Label result_add_done_label;
    }
}