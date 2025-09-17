namespace prueba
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
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            txtNombre = new TextBox();
            txtHorasExtras = new TextBox();
            txtPorcentaje = new TextBox();
            txtSalarioBase = new TextBox();
            txtDocumento = new TextBox();
            cboCargo = new ComboBox();
            btnRegistrar = new Button();
            lstNomina = new ListBox();
            label8 = new Label();
            txtBusqueda = new TextBox();
            label9 = new Label();
            btnBuscar = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Times New Roman", 16.2F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(470, 9);
            label1.Name = "label1";
            label1.Size = new Size(271, 32);
            label1.TabIndex = 0;
            label1.Text = "Registro de empleados";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(62, 82);
            label2.Name = "label2";
            label2.Size = new Size(84, 23);
            label2.TabIndex = 1;
            label2.Text = "Nombre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(62, 158);
            label3.Name = "label3";
            label3.Size = new Size(69, 23);
            label3.TabIndex = 2;
            label3.Text = "Cargo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(62, 119);
            label4.Name = "label4";
            label4.Size = new Size(112, 23);
            label4.TabIndex = 3;
            label4.Text = "Documento:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(62, 197);
            label5.Name = "label5";
            label5.Size = new Size(119, 23);
            label5.TabIndex = 4;
            label5.Text = "Salario base:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(62, 266);
            label6.Name = "label6";
            label6.Size = new Size(110, 23);
            label6.TabIndex = 5;
            label6.Text = "Porcentaje:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(62, 234);
            label7.Name = "label7";
            label7.Size = new Size(121, 23);
            label7.TabIndex = 6;
            label7.Text = "horas extras:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(183, 78);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(237, 27);
            txtNombre.TabIndex = 7;
            txtNombre.KeyPress += txtNombre_KeyPress;
            // 
            // txtHorasExtras
            // 
            txtHorasExtras.Location = new Point(183, 230);
            txtHorasExtras.Name = "txtHorasExtras";
            txtHorasExtras.Size = new Size(237, 27);
            txtHorasExtras.TabIndex = 8;
            // 
            // txtPorcentaje
            // 
            txtPorcentaje.Location = new Point(183, 266);
            txtPorcentaje.Name = "txtPorcentaje";
            txtPorcentaje.Size = new Size(237, 27);
            txtPorcentaje.TabIndex = 9;
            // 
            // txtSalarioBase
            // 
            txtSalarioBase.Location = new Point(183, 193);
            txtSalarioBase.Name = "txtSalarioBase";
            txtSalarioBase.Size = new Size(237, 27);
            txtSalarioBase.TabIndex = 10;
            // 
            // txtDocumento
            // 
            txtDocumento.Location = new Point(183, 119);
            txtDocumento.Name = "txtDocumento";
            txtDocumento.Size = new Size(237, 27);
            txtDocumento.TabIndex = 12;
            // 
            // cboCargo
            // 
            cboCargo.FormattingEnabled = true;
            cboCargo.Location = new Point(183, 159);
            cboCargo.Name = "cboCargo";
            cboCargo.Size = new Size(237, 28);
            cboCargo.TabIndex = 13;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(354, 319);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(170, 56);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // lstNomina
            // 
            lstNomina.FormattingEnabled = true;
            lstNomina.Location = new Point(470, 78);
            lstNomina.Name = "lstNomina";
            lstNomina.Size = new Size(652, 224);
            lstNomina.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Times New Roman", 13.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label8.Location = new Point(25, 386);
            label8.Name = "label8";
            label8.Size = new Size(241, 26);
            label8.TabIndex = 16;
            label8.Text = "Busqueda de empleado:";
            // 
            // txtBusqueda
            // 
            txtBusqueda.Location = new Point(143, 418);
            txtBusqueda.Name = "txtBusqueda";
            txtBusqueda.Size = new Size(264, 27);
            txtBusqueda.TabIndex = 18;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Times New Roman", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(25, 422);
            label9.Name = "label9";
            label9.Size = new Size(112, 23);
            label9.TabIndex = 17;
            label9.Text = "Documento:";
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(439, 410);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(170, 35);
            btnBuscar.TabIndex = 19;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1182, 469);
            Controls.Add(btnBuscar);
            Controls.Add(txtBusqueda);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(lstNomina);
            Controls.Add(btnRegistrar);
            Controls.Add(cboCargo);
            Controls.Add(txtDocumento);
            Controls.Add(txtSalarioBase);
            Controls.Add(txtPorcentaje);
            Controls.Add(txtHorasExtras);
            Controls.Add(txtNombre);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox txtNombre;
        private TextBox txtHorasExtras;
        private TextBox txtPorcentaje;
        private TextBox txtSalarioBase;
        private TextBox txtDocumento;
        private ComboBox cboCargo;
        private Button btnRegistrar;
        private ListBox lstNomina;
        private Label label8;
        private TextBox txtBusqueda;
        private Label label9;
        private Button btnBuscar;
    }
}
