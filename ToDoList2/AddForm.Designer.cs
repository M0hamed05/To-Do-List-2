namespace ToDoList2
{
    partial class AddForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddForm));
            this.task_label = new System.Windows.Forms.Label();
            this.task_textbox = new System.Windows.Forms.TextBox();
            this.category_textbox = new System.Windows.Forms.TextBox();
            this.category_label = new System.Windows.Forms.Label();
            this.add_category_btn = new System.Windows.Forms.Button();
            this.category_add_combobox = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.add_task_btn = new System.Windows.Forms.Button();
            this.ok_add_btn = new System.Windows.Forms.Button();
            this.result_add_label = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // task_label
            // 
            this.task_label.AutoSize = true;
            this.task_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.task_label.Location = new System.Drawing.Point(12, 78);
            this.task_label.Name = "task_label";
            this.task_label.Size = new System.Drawing.Size(56, 25);
            this.task_label.TabIndex = 0;
            this.task_label.Text = "Task";
            // 
            // task_textbox
            // 
            this.task_textbox.Location = new System.Drawing.Point(110, 77);
            this.task_textbox.Name = "task_textbox";
            this.task_textbox.Size = new System.Drawing.Size(350, 26);
            this.task_textbox.TabIndex = 1;
            // 
            // category_textbox
            // 
            this.category_textbox.Location = new System.Drawing.Point(110, 23);
            this.category_textbox.Name = "category_textbox";
            this.category_textbox.Size = new System.Drawing.Size(180, 26);
            this.category_textbox.TabIndex = 2;
            // 
            // category_label
            // 
            this.category_label.AutoSize = true;
            this.category_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.category_label.Location = new System.Drawing.Point(12, 22);
            this.category_label.Name = "category_label";
            this.category_label.Size = new System.Drawing.Size(92, 25);
            this.category_label.TabIndex = 3;
            this.category_label.Text = "Category";
            // 
            // add_category_btn
            // 
            this.add_category_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_category_btn.Location = new System.Drawing.Point(310, 23);
            this.add_category_btn.Name = "add_category_btn";
            this.add_category_btn.Size = new System.Drawing.Size(150, 34);
            this.add_category_btn.TabIndex = 4;
            this.add_category_btn.Text = "Add Category";
            this.add_category_btn.UseVisualStyleBackColor = true;
            this.add_category_btn.Click += new System.EventHandler(this.add_category_btn_Click);
            // 
            // category_add_combobox
            // 
            this.category_add_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.category_add_combobox.FormattingEnabled = true;
            this.category_add_combobox.Location = new System.Drawing.Point(110, 124);
            this.category_add_combobox.Name = "category_add_combobox";
            this.category_add_combobox.Size = new System.Drawing.Size(180, 28);
            this.category_add_combobox.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(12, 127);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(92, 25);
            this.label1.TabIndex = 6;
            this.label1.Text = "Category";
            // 
            // add_task_btn
            // 
            this.add_task_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.add_task_btn.Location = new System.Drawing.Point(310, 122);
            this.add_task_btn.Name = "add_task_btn";
            this.add_task_btn.Size = new System.Drawing.Size(150, 36);
            this.add_task_btn.TabIndex = 7;
            this.add_task_btn.Text = "Add Task";
            this.add_task_btn.UseVisualStyleBackColor = true;
            this.add_task_btn.Click += new System.EventHandler(this.addtask_btn_Click);
            // 
            // ok_add_btn
            // 
            this.ok_add_btn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.ok_add_btn.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ok_add_btn.Location = new System.Drawing.Point(310, 177);
            this.ok_add_btn.Name = "ok_add_btn";
            this.ok_add_btn.Size = new System.Drawing.Size(150, 36);
            this.ok_add_btn.TabIndex = 8;
            this.ok_add_btn.Text = "Ok";
            this.ok_add_btn.UseVisualStyleBackColor = true;
            this.ok_add_btn.Click += new System.EventHandler(this.ok_add_btn_Click);
            // 
            // result_add_label
            // 
            this.result_add_label.AutoSize = true;
            this.result_add_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.result_add_label.Location = new System.Drawing.Point(12, 183);
            this.result_add_label.Name = "result_add_label";
            this.result_add_label.Size = new System.Drawing.Size(22, 25);
            this.result_add_label.TabIndex = 9;
            this.result_add_label.Text = "  ";
            // 
            // AddForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.ok_add_btn;
            this.ClientSize = new System.Drawing.Size(478, 225);
            this.Controls.Add(this.result_add_label);
            this.Controls.Add(this.ok_add_btn);
            this.Controls.Add(this.add_task_btn);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.category_add_combobox);
            this.Controls.Add(this.add_category_btn);
            this.Controls.Add(this.category_label);
            this.Controls.Add(this.category_textbox);
            this.Controls.Add(this.task_textbox);
            this.Controls.Add(this.task_label);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.MaximizeBox = false;
            this.Name = "AddForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Add";
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.AddForm_KeyDown);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label task_label;
        private System.Windows.Forms.TextBox task_textbox;
        private System.Windows.Forms.TextBox category_textbox;
        private System.Windows.Forms.Label category_label;
        private System.Windows.Forms.Button add_category_btn;
        private System.Windows.Forms.ComboBox category_add_combobox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button add_task_btn;
        private System.Windows.Forms.Button ok_add_btn;
        private System.Windows.Forms.Label result_add_label;
    }
}