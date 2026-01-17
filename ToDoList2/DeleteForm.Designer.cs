namespace ToDoList2
{
    partial class DeleteForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DeleteForm));
            this.delete_category_btn = new System.Windows.Forms.Button();
            this.category_label = new System.Windows.Forms.Label();
            this.category_combobox = new System.Windows.Forms.ComboBox();
            this.delete_task_btn = new System.Windows.Forms.Button();
            this.task_label = new System.Windows.Forms.Label();
            this.delete_task_combo_box = new System.Windows.Forms.ComboBox();
            this.ok_delete_btn = new System.Windows.Forms.Button();
            this.result_delete_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // delete_category_btn
            // 
            this.delete_category_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_category_btn.Location = new System.Drawing.Point(294, 54);
            this.delete_category_btn.Name = "delete_category_btn";
            this.delete_category_btn.Size = new System.Drawing.Size(170, 36);
            this.delete_category_btn.TabIndex = 10;
            this.delete_category_btn.Text = "Delete Category";
            this.delete_category_btn.UseVisualStyleBackColor = true;
            this.delete_category_btn.Click += new System.EventHandler(this.delete_category_btn_Click);
            // 
            // category_label
            // 
            this.category_label.AutoSize = true;
            this.category_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_label.Location = new System.Drawing.Point(10, 60);
            this.category_label.Name = "category_label";
            this.category_label.Size = new System.Drawing.Size(92, 25);
            this.category_label.TabIndex = 9;
            this.category_label.Text = "Category";
            // 
            // category_combobox
            // 
            this.category_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.category_combobox.FormattingEnabled = true;
            this.category_combobox.Location = new System.Drawing.Point(108, 57);
            this.category_combobox.Name = "category_combobox";
            this.category_combobox.Size = new System.Drawing.Size(180, 28);
            this.category_combobox.TabIndex = 8;
            // 
            // delete_task_btn
            // 
            this.delete_task_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.delete_task_btn.Location = new System.Drawing.Point(479, 8);
            this.delete_task_btn.Name = "delete_task_btn";
            this.delete_task_btn.Size = new System.Drawing.Size(170, 38);
            this.delete_task_btn.TabIndex = 13;
            this.delete_task_btn.Text = "Delete Task";
            this.delete_task_btn.UseVisualStyleBackColor = true;
            this.delete_task_btn.Click += new System.EventHandler(this.delete_task_btn_Click);
            // 
            // task_label
            // 
            this.task_label.AutoSize = true;
            this.task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_label.Location = new System.Drawing.Point(10, 15);
            this.task_label.Name = "task_label";
            this.task_label.Size = new System.Drawing.Size(56, 25);
            this.task_label.TabIndex = 12;
            this.task_label.Text = "Task";
            // 
            // delete_task_combo_box
            // 
            this.delete_task_combo_box.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.delete_task_combo_box.FormattingEnabled = true;
            this.delete_task_combo_box.Location = new System.Drawing.Point(108, 12);
            this.delete_task_combo_box.Name = "delete_task_combo_box";
            this.delete_task_combo_box.Size = new System.Drawing.Size(350, 28);
            this.delete_task_combo_box.TabIndex = 11;
            // 
            // ok_delete_btn
            // 
            this.ok_delete_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_delete_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_delete_btn.Location = new System.Drawing.Point(479, 52);
            this.ok_delete_btn.Name = "ok_delete_btn";
            this.ok_delete_btn.Size = new System.Drawing.Size(170, 36);
            this.ok_delete_btn.TabIndex = 14;
            this.ok_delete_btn.Text = "Ok";
            this.ok_delete_btn.UseVisualStyleBackColor = true;
            this.ok_delete_btn.Click += new System.EventHandler(this.ok_delete_btn_Click);
            // 
            // result_delete_label
            // 
            this.result_delete_label.AutoSize = true;
            this.result_delete_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_delete_label.Location = new System.Drawing.Point(10, 107);
            this.result_delete_label.Name = "result_delete_label";
            this.result_delete_label.Size = new System.Drawing.Size(32, 25);
            this.result_delete_label.TabIndex = 15;
            this.result_delete_label.Text = "    ";
            // 
            // DeleteForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_delete_btn;
            this.ClientSize = new System.Drawing.Size(678, 150);
            this.Controls.Add(this.result_delete_label);
            this.Controls.Add(this.ok_delete_btn);
            this.Controls.Add(this.delete_task_btn);
            this.Controls.Add(this.task_label);
            this.Controls.Add(this.delete_task_combo_box);
            this.Controls.Add(this.delete_category_btn);
            this.Controls.Add(this.category_label);
            this.Controls.Add(this.category_combobox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "DeleteForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "DelteForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.DeleteForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button delete_category_btn;
        private System.Windows.Forms.Label category_label;
        private System.Windows.Forms.ComboBox category_combobox;
        private System.Windows.Forms.Button delete_task_btn;
        private System.Windows.Forms.Label task_label;
        private System.Windows.Forms.ComboBox delete_task_combo_box;
        private System.Windows.Forms.Button ok_delete_btn;
        private System.Windows.Forms.Label result_delete_label;
    }
}