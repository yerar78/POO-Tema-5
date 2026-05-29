namespace MenuEcep.Poli_
{
    partial class computadora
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
            button1 = new Button();
            label1 = new Label();
            label2 = new Label();
            listView1 = new ListView();
            lbComponente = new TextBox();
            lbMarca = new TextBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(178, 309);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 0;
            button1.Text = "Agregar";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(58, 92);
            label1.Name = "label1";
            label1.Size = new Size(95, 20);
            label1.TabIndex = 1;
            label1.Text = "Componente";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(58, 160);
            label2.Name = "label2";
            label2.Size = new Size(50, 20);
            label2.TabIndex = 2;
            label2.Text = "Marca";
            // 
            // listView1
            // 
            listView1.Location = new Point(461, 82);
            listView1.Name = "listView1";
            listView1.Size = new Size(262, 223);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // lbComponente
            // 
            lbComponente.Location = new Point(165, 92);
            lbComponente.Name = "lbComponente";
            lbComponente.Size = new Size(125, 27);
            lbComponente.TabIndex = 4;
            // 
            // lbMarca
            // 
            lbMarca.Location = new Point(165, 157);
            lbMarca.Name = "lbMarca";
            lbMarca.Size = new Size(125, 27);
            lbMarca.TabIndex = 5;
            // 
            // computadora
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbMarca);
            Controls.Add(lbComponente);
            Controls.Add(listView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button1);
            Name = "computadora";
            Text = "computadora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Label label1;
        private Label label2;
        private ListView listView1;
        private TextBox lbComponente;
        private TextBox lbMarca;
    }
}