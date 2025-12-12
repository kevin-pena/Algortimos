namespace Algortimos
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnBucketSort_Click(object sender, EventArgs e)
        {
            RunAlgorithm("Bucket Sort",
                BucketSort.DefaultArray(),
                BucketSort.GenerateRandomArray,
                arr => { BucketSort.Sort(arr); return arr; });
        }

        private void btnCountSort_Click(object sender, EventArgs e)
        {
            RunAlgorithm("Count Sort",
                CountSort.DefaultArray(),
                CountSort.GenerateRandomArray,
                CountSort.Sort);
        }

        private void btnRadixSort_Click(object sender, EventArgs e)
        {
            RunAlgorithm("Radix Sort",
                RadixSort.DefaultArray(),
                RadixSort.GenerateRandomArray,
                arr => { RadixSort.Sort(arr); return arr; });
        }

        private void RunAlgorithm(string title, int[] defaultArray, Func<int[]> generator, Func<int[], int[]> sorter)
        {
            lblTitle.Text = title;

            int[] arr = rbDefault.Checked ? (int[])defaultArray.Clone() : generator();
            txtOutput.Text = $"Arreglo Original: {string.Join(", ", arr)}";

            int[] sorted = sorter((int[])arr.Clone());
            txtOutput.Text += $"\r\nArreglo Ordenado: {string.Join(", ", sorted)}";
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtOutput.Clear();
        }
    }
    
}
