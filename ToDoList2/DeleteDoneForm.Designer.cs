namespace ToDoList2
{
    partial class DeleteDoneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeleteDoneForm));
            this.task_combo_box = new System.Windows.Forms.ComboBox();
            this.deletetask_btn = new System.Windows.Forms.Button();
            this.ok_delete_btn = new System.Windows.Forms.Button();
            this.task_label = new System.Windows.Forms.Label();
            this.result_delete_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // task_combo_box
            // 
            this.task_combo_box.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.task_combo_box.FormattingEnabled = true;
            this.task_combo_box.Location = new System.Drawing.Point(69, 12);
            this.task_combo_box.Name = "task_combo_box";
            this.task_combo_box.Size = new System.Drawing.Size(350, 28);
            this.task_combo_box.TabIndex = 16;
            // 
            // deletetask_btn
            // 
            this.deletetask_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deletetask_btn.Location = new System.Drawing.Point(425, 6);
            this.deletetask_btn.Name = "deletetask_btn";
            this.deletetask_btn.Size = new System.Drawing.Size(150, 36);
            this.deletetask_btn.TabIndex = 15;
            this.deletetask_btn.Text = "Delete Task";
            this.deletetask_btn.UseVisualStyleBackColor = true;
            this.deletetask_btn.Click += new System.EventHandler(this.deletetask_btn_Click);
            // 
            // ok_delete_btn
            // 
            this.ok_delete_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_delete_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_delete_btn.Location = new System.Drawing.Point(425, 48);
            this.ok_delete_btn.Name = "ok_delete_btn";
            this.ok_delete_btn.Size = new System.Drawing.Size(150, 36);
            this.ok_delete_btn.TabIndex = 14;
            this.ok_delete_btn.Text = "Ok";
            this.ok_delete_btn.UseVisualStyleBackColor = true;
            this.ok_delete_btn.Click += new System.EventHandler(this.ok_delete_btn_Click);
            // 
            // task_label
            // 
            this.task_label.AutoSize = true;
            this.task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_label.Location = new System.Drawing.Point(7, 12);
            this.task_label.Name = "task_label";
            this.task_label.Size = new System.Drawing.Size(56, 25);
            this.task_label.TabIndex = 13;
            this.task_label.Text = "Task";
            // 
            // result_delete_label
            // 
            this.result_delete_label.AutoSize = true;
            this.result_delete_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_delete_label.Location = new System.Drawing.Point(12, 60);
            this.result_delete_label.Name = "result_delete_label";
            this.result_delete_label.Size = new System.Drawing.Size(27, 25);
            this.result_delete_label.TabIndex = 17;
            this.result_delete_label.Text = "   ";
            // 
            // DeleteDoneForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_delete_btn;
            this.ClientSize = new System.Drawing.Size(603, 94);
            this.Controls.Add(this.result_delete_label);
            this.Controls.Add(this.task_combo_box);
            this.Controls.Add(this.deletetask_btn);
            this.Controls.Add(this.ok_delete_btn);
            this.Controls.Add(this.task_label);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "DeleteDoneForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DeleteDoneForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DeleteDoneForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox task_combo_box;
        private System.Windows.Forms.Button deletetask_btn;
        private System.Windows.Forms.Button ok_delete_btn;
        private System.Windows.Forms.Label task_label;
        private System.Windows.Forms.Label result_delete_label;
    }
}