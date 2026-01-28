namespace SecondProjectApp
{
    public partial class frmPrincipal : Form
    {
        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnMensaje_Click(object sender, EventArgs e)
        {
            MessageBox.Show("¡Hola, mundo!", "Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnOtro_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Este es otro botón.", "Otro Mensaje", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
        }
    }
}
