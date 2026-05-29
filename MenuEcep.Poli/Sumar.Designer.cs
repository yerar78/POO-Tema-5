namespace MenuEcep.Poli_
{
    partial class Sumar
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
            Agregar = new Button();
            label1 = new Label();
            label2 = new Label();
            listView1 = new ListView();
            lbNumero1 = new TextBox();
            lbNumero2 = new TextBox();
            SuspendLayout();
            // 
            // Agregar
            // 
            Agregar.Location = new Point(181, 277);
            Agregar.Name = "Agregar";
            Agregar.Size = new Size(94, 29);
            Agregar.TabIndex = 0;
            Agregar.Text = "Agregar";
            Agregar.UseVisualStyleBackColor = true;
            Agregar.Click += Agregar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(77, 73);
            label1.Name = "label1";
            label1.Size = new Size(75, 20);
            label1.TabIndex = 1;
            label1.Text = "Numero 1";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(77, 142);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Numero 2";
            // 
            // listView1
            // 
            listView1.Location = new Point(556, 113);
            listView1.Name = "listView1";
            listView1.Size = new Size(151, 121);
            listView1.TabIndex = 3;
            listView1.UseCompatibleStateImageBehavior = false;
            // 
            // lbNumero1
            // 
            lbNumero1.Location = new Point(224, 73);
            lbNumero1.Name = "lbNumero1";
            lbNumero1.Size = new Size(125, 27);
            lbNumero1.TabIndex = 4;
            // 
            // lbNumero2
            // 
            lbNumero2.Location = new Point(224, 139);
            lbNumero2.Name = "lbNumero2";
            lbNumero2.Size = new Size(125, 27);
            lbNumero2.TabIndex = 5;
            // 
            // Sumar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lbNumero2);
            Controls.Add(lbNumero1);
            Controls.Add(listView1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Agregar);
            Name = "Sumar";
            Text = "Sumar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Agregar;
        private Label label1;
        private Label label2;
        private ListView listView1;
        private TextBox lbNumero1;
        private TextBox lbNumero2;
    }
}