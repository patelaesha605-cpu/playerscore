namespace playerscore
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
            label3 = new Label();
            label4 = new Label();
            txtruns = new TextBox();
            numericUpDown1 = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            cmbplayername = new ComboBox();
            cmbteamname = new ComboBox();
            cmbmatchid = new ComboBox();
            listBox1 = new ListBox();
            treeView1 = new TreeView();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(25, 14);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(62, 20);
            label1.TabIndex = 0;
            label1.Text = "Team Id";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 52);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 20);
            label2.TabIndex = 1;
            label2.Text = "Player ID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(25, 102);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(40, 20);
            label3.TabIndex = 2;
            label3.Text = "Runs";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(25, 143);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 3;
            label4.Text = "Wickets";
            // 
            // txtruns
            // 
            txtruns.Location = new Point(117, 102);
            txtruns.Margin = new Padding(2, 2, 2, 2);
            txtruns.Name = "txtruns";
            txtruns.Size = new Size(125, 27);
            txtruns.TabIndex = 6;
            // 
            // numericUpDown1
            // 
            numericUpDown1.Location = new Point(117, 142);
            numericUpDown1.Margin = new Padding(2, 2, 2, 2);
            numericUpDown1.Name = "numericUpDown1";
            numericUpDown1.Size = new Size(148, 27);
            numericUpDown1.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(327, 14);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 8;
            label5.Text = "Playername";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(327, 57);
            label6.Margin = new Padding(2, 0, 2, 0);
            label6.Name = "label6";
            label6.Size = new Size(86, 20);
            label6.TabIndex = 9;
            label6.Text = "Team name";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(327, 104);
            label7.Margin = new Padding(2, 0, 2, 0);
            label7.Name = "label7";
            label7.Size = new Size(69, 20);
            label7.TabIndex = 10;
            label7.Text = "Match ID";
            // 
            // cmbplayername
            // 
            cmbplayername.FormattingEnabled = true;
            cmbplayername.Location = new Point(446, 12);
            cmbplayername.Margin = new Padding(2, 2, 2, 2);
            cmbplayername.Name = "cmbplayername";
            cmbplayername.Size = new Size(150, 28);
            cmbplayername.TabIndex = 11;
            cmbplayername.SelectedIndexChanged += cmbplayername_SelectedIndexChanged;
            // 
            // cmbteamname
            // 
            cmbteamname.FormattingEnabled = true;
            cmbteamname.Location = new Point(446, 57);
            cmbteamname.Margin = new Padding(2, 2, 2, 2);
            cmbteamname.Name = "cmbteamname";
            cmbteamname.Size = new Size(150, 28);
            cmbteamname.TabIndex = 12;
            cmbteamname.SelectedIndexChanged += cmbteamname_SelectedIndexChanged;
            // 
            // cmbmatchid
            // 
            cmbmatchid.FormattingEnabled = true;
            cmbmatchid.Location = new Point(446, 99);
            cmbmatchid.Margin = new Padding(2, 2, 2, 2);
            cmbmatchid.Name = "cmbmatchid";
            cmbmatchid.Size = new Size(150, 28);
            cmbmatchid.TabIndex = 13;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.Location = new Point(396, 174);
            listBox1.Margin = new Padding(2, 2, 2, 2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(149, 104);
            listBox1.TabIndex = 14;
            // 
            // treeView1
            // 
            treeView1.Location = new Point(655, 168);
            treeView1.Margin = new Padding(2, 2, 2, 2);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(150, 123);
            treeView1.TabIndex = 15;
            // 
            // button1
            // 
            button1.Location = new Point(359, 302);
            button1.Margin = new Padding(2, 2, 2, 2);
            button1.Name = "button1";
            button1.Size = new Size(92, 29);
            button1.TabIndex = 16;
            button1.Text = "Insert";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(111, 364);
            dataGridView1.Margin = new Padding(2, 2, 2, 2);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(981, 188);
            dataGridView1.TabIndex = 17;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1393, 717);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(treeView1);
            Controls.Add(listBox1);
            Controls.Add(cmbmatchid);
            Controls.Add(cmbteamname);
            Controls.Add(cmbplayername);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(numericUpDown1);
            Controls.Add(txtruns);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(2, 2, 2, 2);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)numericUpDown1).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtruns;
        private NumericUpDown numericUpDown1;
        private Label label5;
        private Label label6;
        private Label label7;
        private ComboBox cmbplayername;
        private ComboBox cmbteamname;
        private ComboBox cmbmatchid;
        private ListBox listBox1;
        private TreeView treeView1;
        private Button button1;
        private DataGridView dataGridView1;
    }
}
