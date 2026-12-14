namespace Test2_24015243
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            id_textbox = new TextBox();
            label3 = new Label();
            name_txtbox = new TextBox();
            internal_radbutton = new RadioButton();
            distance_radbutton = new RadioButton();
            label4 = new Label();
            show_button = new Button();
            clear_button = new Button();
            results_label = new Label();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(167, 34);
            label1.Name = "label1";
            label1.Size = new Size(126, 15);
            label1.TabIndex = 0;
            label1.Text = "University Study Mode";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(71, 97);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 1;
            label2.Text = "Student ID";
            // 
            // id_textbox
            // 
            id_textbox.Location = new Point(155, 89);
            id_textbox.Name = "id_textbox";
            id_textbox.Size = new Size(138, 23);
            id_textbox.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 133);
            label3.Name = "label3";
            label3.Size = new Size(83, 15);
            label3.TabIndex = 3;
            label3.Text = "Student Name";
            // 
            // name_txtbox
            // 
            name_txtbox.Location = new Point(155, 130);
            name_txtbox.Name = "name_txtbox";
            name_txtbox.Size = new Size(138, 23);
            name_txtbox.TabIndex = 4;
            // 
            // internal_radbutton
            // 
            internal_radbutton.AutoSize = true;
            internal_radbutton.Location = new Point(103, 204);
            internal_radbutton.Name = "internal_radbutton";
            internal_radbutton.Size = new Size(109, 19);
            internal_radbutton.TabIndex = 5;
            internal_radbutton.TabStop = true;
            internal_radbutton.Text = "Internal Student";
            internal_radbutton.UseVisualStyleBackColor = true;
            internal_radbutton.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // distance_radbutton
            // 
            distance_radbutton.AutoSize = true;
            distance_radbutton.Location = new Point(103, 229);
            distance_radbutton.Name = "distance_radbutton";
            distance_radbutton.Size = new Size(114, 19);
            distance_radbutton.TabIndex = 6;
            distance_radbutton.TabStop = true;
            distance_radbutton.Text = "Distance Student";
            distance_radbutton.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 186);
            label4.Name = "label4";
            label4.Size = new Size(76, 15);
            label4.TabIndex = 7;
            label4.Text = "Student Type";
            // 
            // show_button
            // 
            show_button.Location = new Point(122, 281);
            show_button.Name = "show_button";
            show_button.Size = new Size(108, 23);
            show_button.TabIndex = 8;
            show_button.Text = "Show Details";
            show_button.UseVisualStyleBackColor = true;
            show_button.Click += show_button_Click;
            // 
            // clear_button
            // 
            clear_button.Location = new Point(240, 281);
            clear_button.Name = "clear_button";
            clear_button.Size = new Size(75, 23);
            clear_button.TabIndex = 9;
            clear_button.Text = "Clear";
            clear_button.UseVisualStyleBackColor = true;
            clear_button.Click += button2_Click;
            // 
            // results_label
            // 
            results_label.AutoSize = true;
            results_label.Location = new Point(36, 19);
            results_label.Name = "results_label";
            results_label.Size = new Size(164, 15);
            results_label.TabIndex = 10;
            results_label.Text = "Press button to display details";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(results_label);
            groupBox1.Location = new Point(57, 315);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(258, 116);
            groupBox1.TabIndex = 11;
            groupBox1.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 450);
            Controls.Add(groupBox1);
            Controls.Add(clear_button);
            Controls.Add(show_button);
            Controls.Add(label4);
            Controls.Add(distance_radbutton);
            Controls.Add(internal_radbutton);
            Controls.Add(name_txtbox);
            Controls.Add(label3);
            Controls.Add(id_textbox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox id_textbox;
        private Label label3;
        private TextBox name_txtbox;
        private RadioButton internal_radbutton;
        private RadioButton distance_radbutton;
        private Label label4;
        private Button show_button;
        private Button clear_button;
        private Label results_label;
        private GroupBox groupBox1;
    }
}


