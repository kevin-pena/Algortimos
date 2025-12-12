namespace Algortimos
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Button btnBucketSort;
        private System.Windows.Forms.Button btnCountSort;
        private System.Windows.Forms.Button btnRadixSort;
        private System.Windows.Forms.RadioButton rbDefault;
        private System.Windows.Forms.RadioButton rbRandom;
        private System.Windows.Forms.TextBox txtOutput;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.GroupBox groupBoxArray;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnBucketSort = new System.Windows.Forms.Button();
            this.btnCountSort = new System.Windows.Forms.Button();
            this.btnRadixSort = new System.Windows.Forms.Button();
            this.rbDefault = new System.Windows.Forms.RadioButton();
            this.rbRandom = new System.Windows.Forms.RadioButton();
            this.txtOutput = new System.Windows.Forms.TextBox();
            this.lblTitle = new System.Windows.Forms.Label();
            this.btnClear = new System.Windows.Forms.Button();
            this.groupBoxArray = new System.Windows.Forms.GroupBox();
            this.groupBoxArray.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnBucketSort
            // 
            this.btnBucketSort.Location = new System.Drawing.Point(20, 30);
            this.btnBucketSort.Size = new System.Drawing.Size(120, 40);
            this.btnBucketSort.Text = "Bucket Sort";
            this.btnBucketSort.Click += new System.EventHandler(this.btnBucketSort_Click);
            // 
            // btnCountSort
            // 
            this.btnCountSort.Location = new System.Drawing.Point(20, 80);
            this.btnCountSort.Size = new System.Drawing.Size(120, 40);
            this.btnCountSort.Text = "Count Sort";
            this.btnCountSort.Click += new System.EventHandler(this.btnCountSort_Click);
            // 
            // btnRadixSort
            // 
            this.btnRadixSort.Location = new System.Drawing.Point(20, 130);
            this.btnRadixSort.Size = new System.Drawing.Size(120, 40);
            this.btnRadixSort.Text = "Radix Sort";
            this.btnRadixSort.Click += new System.EventHandler(this.btnRadixSort_Click);
            // 
            // groupBoxArray
            // 
            this.groupBoxArray.Controls.Add(this.rbDefault);
            this.groupBoxArray.Controls.Add(this.rbRandom);
            this.groupBoxArray.Location = new System.Drawing.Point(160, 30);
            this.groupBoxArray.Size = new System.Drawing.Size(200, 80);
            this.groupBoxArray.Text = "Tipo de Arreglo";
            // 
            // rbDefault
            // 
            this.rbDefault.Location = new System.Drawing.Point(10, 20);
            this.rbDefault.Size = new System.Drawing.Size(150, 20);
            this.rbDefault.Text = "Arreglo por defecto";
            this.rbDefault.Checked = true;
            // 
            // rbRandom
            // 
            this.rbRandom.Location = new System.Drawing.Point(10, 45);
            this.rbRandom.Size = new System.Drawing.Size(150, 20);
            this.rbRandom.Text = "Arreglo aleatorio";
            // 
            // lblTitle
            // 
            this.lblTitle.Location = new System.Drawing.Point(160, 120);
            this.lblTitle.Size = new System.Drawing.Size(400, 30);
            this.lblTitle.Text = "Seleccione un algoritmo";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            // 
            // txtOutput
            // 
            this.txtOutput.Location = new System.Drawing.Point(160, 160);
            this.txtOutput.Size = new System.Drawing.Size(400, 150);
            this.txtOutput.Multiline = true;
            this.txtOutput.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtOutput.ReadOnly = true;
            this.txtOutput.WordWrap = false;
            // 
            // btnClear
            // 
            this.btnClear.Location = new System.Drawing.Point(20, 180);
            this.btnClear.Size = new System.Drawing.Size(120, 30);
            this.btnClear.Text = "Limpiar";
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(600, 330);
            this.Controls.Add(this.btnBucketSort);
            this.Controls.Add(this.btnCountSort);
            this.Controls.Add(this.btnRadixSort);
            this.Controls.Add(this.groupBoxArray);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.txtOutput);
            this.Controls.Add(this.btnClear);
            this.Text = "Sorting Algorithms - Windows Forms";
            this.groupBoxArray.ResumeLayout(false);
            this.groupBoxArray.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
