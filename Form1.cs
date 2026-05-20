namespace WinFormsApp1gyakautos
{
    public partial class Form1 : Form
    {
        private const string PATH = @"..//../..//SRC//carsData.csv";
        private readonly List<Auto> autok = [];
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {


        }
        private void BeolvasasFajlbol()
        {
            autok.Clear();

            using StreamReader reader = new StreamReader(PATH);
            _ = reader.ReadLine();
            while (!reader.EndOfStream)
            {
                autok.Add(new Auto(reader.ReadLine()!));
            }
        }

        private void GyartokBetoltese()
        {
            listBox1.Items.Clear();

            foreach (string gyarto in autok.Select(a => a.Gyarto).Distinct())
            {
                listBox1.Items.Add(gyarto);
            }

            if (listBox1.Items.Count > 0)
            {
                listBox1.SelectedIndex = 0;
            }
        }
    }
}
