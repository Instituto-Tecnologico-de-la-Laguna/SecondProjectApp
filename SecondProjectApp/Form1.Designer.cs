namespace SecondProjectApp
{
    partial class frmPrincipal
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
            btnMensaje = new Button();
            btnOtro = new Button();
            button1 = new Button();
            SuspendLayout();
            // 
            // btnMensaje
            // 
            btnMensaje.Location = new Point(201, 58);
            btnMensaje.Name = "btnMensaje";
            btnMensaje.Size = new Size(112, 34);
            btnMensaje.TabIndex = 0;
            btnMensaje.Text = "Mensaje";
            btnMensaje.UseVisualStyleBackColor = true;
            btnMensaje.Click += btnMensaje_Click;
            // 
            // btnOtro
            // 
            btnOtro.Location = new Point(201, 116);
            btnOtro.Name = "btnOtro";
            btnOtro.Size = new Size(112, 34);
            btnOtro.TabIndex = 1;
            btnOtro.Text = "Otro Boton";
            btnOtro.UseVisualStyleBackColor = true;
            btnOtro.Click += btnOtro_Click;
            // 
            // button1
            // 
            button1.Location = new Point(201, 183);
            button1.Name = "button1";
            button1.Size = new Size(112, 34);
            button1.TabIndex = 2;
            button1.Text = "button1";
            button1.UseVisualStyleBackColor = true;
            // 
            // frmPrincipal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(594, 272);
            Controls.Add(button1);
            Controls.Add(btnOtro);
            Controls.Add(btnMensaje);
            Name = "frmPrincipal";
            Text = "Menu";
            ResumeLayout(false);
        }

        #endregion

        private Button btnMensaje;
        private Button btnOtro;
        private Button button1;
    }
}
