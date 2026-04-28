namespace ProcessadorNotasVetor
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnProcessar_Click(object sender, EventArgs e)
        {
            double[] notas = new double[5];

            notas[0] = (double)nudNota1.Value;
            notas[1] = (double)nudNota2.Value;
            notas[2] = (double)nudNota3.Value;
            notas[3] = (double)nudNota4.Value;
            notas[4] = (double)nudNota5.Value;

            double soma = 0;
            double maior = notas[0];
            double menor = notas[0];

            foreach (double nota in notas)
            {
                soma += nota;
                if (nota > maior) maior = nota;
                if (nota < menor) menor = nota;
            }

            double media = soma / notas.Length;

            lblSoma.Text = $"Soma: {soma:F2}";
            lblMedia.Text = $"Média: {media:F2}";
            lblMaior.Text = $"Maior: {maior:F2}";
            lblMenor.Text = $"Menor: {menor:F2}";
        }

        private void lblMenor_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtNota1_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblMenor_Click_1(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblSoma_Click(object sender, EventArgs e)
        {

        }
    }
}
