namespace ToDoList2
{
    partial class EditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditForm));
            this.edit_category_textbox = new System.Windows.Forms.TextBox();
            this.edit_category_btn = new System.Windows.Forms.Button();
            this.edit_task_btn = new System.Windows.Forms.Button();
            this.old_category_label = new System.Windows.Forms.Label();
            this.old_category_combobox = new System.Windows.Forms.ComboBox();
            this.edit_task_textbox = new System.Windows.Forms.TextBox();
            this.old_task_label = new System.Windows.Forms.Label();
            this.old_task_combobox = new System.Windows.Forms.ComboBox();
            this.Ok_edit_btn = new System.Windows.Forms.Button();
            this.result_edit_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // edit_category_textbox
            // 
            this.edit_category_textbox.Location = new System.Drawing.Point(296, 6);
            this.edit_category_textbox.Name = "edit_category_textbox";
            this.edit_category_textbox.Size = new System.Drawing.Size(180, 26);
            this.edit_category_textbox.TabIndex = 5;
            // 
            // edit_category_btn
            // 
            this.edit_category_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edit_category_btn.Location = new System.Drawing.Point(482, 6);
            this.edit_category_btn.Name = "edit_category_btn";
            this.edit_category_btn.Size = new System.Drawing.Size(150, 34);
            this.edit_category_btn.TabIndex = 6;
            this.edit_category_btn.Text = "Apply Edit";
            this.edit_category_btn.UseVisualStyleBackColor = true;
            this.edit_category_btn.Click += new System.EventHandler(this.edit_category_btn_click);
            // 
            // edit_task_btn
            // 
            this.edit_task_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.edit_task_btn.Location = new System.Drawing.Point(482, 78);
            this.edit_task_btn.Name = "edit_task_btn";
            this.edit_task_btn.Size = new System.Drawing.Size(150, 36);
            this.edit_task_btn.TabIndex = 12;
            this.edit_task_btn.Text = "Apply Edit";
            this.edit_task_btn.UseVisualStyleBackColor = true;
            this.edit_task_btn.Click += new System.EventHandler(this.edit_task_btn_Click);
            // 
            // old_category_label
            // 
            this.old_category_label.AutoSize = true;
            this.old_category_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.old_category_label.Location = new System.Drawing.Point(12, 9);
            this.old_category_label.Name = "old_category_label";
            this.old_category_label.Size = new System.Drawing.Size(92, 25);
            this.old_category_label.TabIndex = 11;
            this.old_category_label.Text = "Category";
            // 
            // old_category_combobox
            // 
            this.old_category_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.old_category_combobox.FormattingEnabled = true;
            this.old_category_combobox.Location = new System.Drawing.Point(110, 6);
            this.old_category_combobox.Name = "old_category_combobox";
            this.old_category_combobox.Size = new System.Drawing.Size(180, 28);
            this.old_category_combobox.TabIndex = 10;
            // 
            // edit_task_textbox
            // 
            this.edit_task_textbox.Location = new System.Drawing.Point(110, 78);
            this.edit_task_textbox.Name = "edit_task_textbox";
            this.edit_task_textbox.Size = new System.Drawing.Size(366, 26);
            this.edit_task_textbox.TabIndex = 9;
            // 
            // old_task_label
            // 
            this.old_task_label.AutoSize = true;
            this.old_task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.old_task_label.Location = new System.Drawing.Point(12, 46);
            this.old_task_label.Name = "old_task_label";
            this.old_task_label.Size = new System.Drawing.Size(56, 25);
            this.old_task_label.TabIndex = 8;
            this.old_task_label.Text = "Task";
            // 
            // old_task_combobox
            // 
            this.old_task_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.old_task_combobox.FormattingEnabled = true;
            this.old_task_combobox.Location = new System.Drawing.Point(110, 44);
            this.old_task_combobox.Name = "old_task_combobox";
            this.old_task_combobox.Size = new System.Drawing.Size(366, 28);
            this.old_task_combobox.TabIndex = 13;
            // 
            // Ok_edit_btn
            // 
            this.Ok_edit_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.Ok_edit_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Ok_edit_btn.Location = new System.Drawing.Point(482, 121);
            this.Ok_edit_btn.Name = "Ok_edit_btn";
            this.Ok_edit_btn.Size = new System.Drawing.Size(150, 36);
            this.Ok_edit_btn.TabIndex = 14;
            this.Ok_edit_btn.Text = "Ok";
            this.Ok_edit_btn.UseVisualStyleBackColor = true;
            this.Ok_edit_btn.Click += new System.EventHandler(this.Ok_edit_btn_Click);
            // 
            // result_edit_label
            // 
            this.result_edit_label.AutoSize = true;
            this.result_edit_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_edit_label.Location = new System.Drawing.Point(105, 127);
            this.result_edit_label.Name = "result_edit_label";
            this.result_edit_label.Size = new System.Drawing.Size(27, 25);
            this.result_edit_label.TabIndex = 15;
            this.result_edit_label.Text = "   ";
            // 
            // EditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.Ok_edit_btn;
            this.ClientSize = new System.Drawing.Size(653, 169);
            this.Controls.Add(this.result_edit_label);
            this.Controls.Add(this.Ok_edit_btn);
            this.Controls.Add(this.old_task_combobox);
            this.Controls.Add(this.edit_task_btn);
            this.Controls.Add(this.old_category_label);
            this.Controls.Add(this.old_category_combobox);
            this.Controls.Add(this.edit_task_textbox);
            this.Controls.Add(this.old_task_label);
            this.Controls.Add(this.edit_category_btn);
            this.Controls.Add(this.edit_category_textbox);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "EditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "EditForm";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.EditForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox edit_category_textbox;
        private System.Windows.Forms.Button edit_category_btn;
        private System.Windows.Forms.Button edit_task_btn;
        private System.Windows.Forms.Label old_category_label;
        private System.Windows.Forms.ComboBox old_category_combobox;
        private System.Windows.Forms.TextBox edit_task_textbox;
        private System.Windows.Forms.Label old_task_label;
        private System.Windows.Forms.ComboBox old_task_combobox;
        private System.Windows.Forms.Button Ok_edit_btn;
        private System.Windows.Forms.Label result_edit_label;
    }
}