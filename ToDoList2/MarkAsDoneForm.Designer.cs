namespace ToDoList2
{
    partial class MarkAsDoneForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MarkAsDoneForm));
            this.result_done_label = new System.Windows.Forms.Label();
            this.task_combo_box = new System.Windows.Forms.ComboBox();
            this.done_btn = new System.Windows.Forms.Button();
            this.ok_done_btn = new System.Windows.Forms.Button();
            this.task_label = new System.Windows.Forms.Label();
            this.move_task_checkbox = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // result_done_label
            // 
            this.result_done_label.AutoSize = true;
            this.result_done_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_done_label.Location = new System.Drawing.Point(15, 59);
            this.result_done_label.Name = "result_done_label";
            this.result_done_label.Size = new System.Drawing.Size(27, 25);
            this.result_done_label.TabIndex = 18;
            this.result_done_label.Text = "   ";
            // 
            // task_combo_box
            // 
            this.task_combo_box.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.task_combo_box.FormattingEnabled = true;
            this.task_combo_box.Location = new System.Drawing.Point(77, 12);
            this.task_combo_box.Name = "task_combo_box";
            this.task_combo_box.Size = new System.Drawing.Size(350, 28);
            this.task_combo_box.TabIndex = 17;
            // 
            // done_btn
            // 
            this.done_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.done_btn.Location = new System.Drawing.Point(433, 6);
            this.done_btn.Name = "done_btn";
            this.done_btn.Size = new System.Drawing.Size(150, 36);
            this.done_btn.TabIndex = 16;
            this.done_btn.Text = "Done";
            this.done_btn.UseVisualStyleBackColor = true;
            this.done_btn.Click += new System.EventHandler(this.done_btn_Click);
            // 
            // ok_done_btn
            // 
            this.ok_done_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_done_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_done_btn.Location = new System.Drawing.Point(433, 48);
            this.ok_done_btn.Name = "ok_done_btn";
            this.ok_done_btn.Size = new System.Drawing.Size(150, 36);
            this.ok_done_btn.TabIndex = 15;
            this.ok_done_btn.Text = "Ok";
            this.ok_done_btn.UseVisualStyleBackColor = true;
            this.ok_done_btn.Click += new System.EventHandler(this.ok_done_btn_Click);
            // 
            // task_label
            // 
            this.task_label.AutoSize = true;
            this.task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_label.Location = new System.Drawing.Point(15, 12);
            this.task_label.Name = "task_label";
            this.task_label.Size = new System.Drawing.Size(56, 25);
            this.task_label.TabIndex = 14;
            this.task_label.Text = "Task";
            // 
            // move_task_checkbox
            // 
            this.move_task_checkbox.AutoSize = true;
            this.move_task_checkbox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.move_task_checkbox.Location = new System.Drawing.Point(223, 53);
            this.move_task_checkbox.Name = "move_task_checkbox";
            this.move_task_checkbox.Size = new System.Drawing.Size(204, 29);
            this.move_task_checkbox.TabIndex = 19;
            this.move_task_checkbox.Text = "Move to done table";
            this.move_task_checkbox.UseVisualStyleBackColor = true;
            // 
            // MarkAsDoneForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_done_btn;
            this.ClientSize = new System.Drawing.Size(614, 97);
            this.Controls.Add(this.move_task_checkbox);
            this.Controls.Add(this.result_done_label);
            this.Controls.Add(this.task_combo_box);
            this.Controls.Add(this.done_btn);
            this.Controls.Add(this.ok_done_btn);
            this.Controls.Add(this.task_label);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "MarkAsDoneForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Mark As Done";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.MarkAsDoneForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label result_done_label;
        private System.Windows.Forms.ComboBox task_combo_box;
        private System.Windows.Forms.Button done_btn;
        private System.Windows.Forms.Button ok_done_btn;
        private System.Windows.Forms.Label task_label;
        private System.Windows.Forms.CheckBox move_task_checkbox;
    }
}