using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;

namespace CURSACH2
{
    public partial class Form1 : Form
    {
        private static Node[,] _matrix;
        private static int _rows, _columns;
        private static Random random = new Random();
        DataGridView _dataGridView;
        System.Windows.Forms.Timer timer = new System.Windows.Forms.Timer();
       
        public Form1()
        {
            InitializeComponent();
            label1.Text = "Введіть число рядків. Непарне";
            label2.Text = "Введіть число стовпців. Непарне";
            button1.Text = "Побудувати";
            label3.Text= "Зелений - здоровий";
            label4.Text = "Жовтий - імунітет";
            label5.Text = "Червоний - хворий";
            this.WindowState = FormWindowState.Maximized;
            button2.Text = "Зупинити";
            label6.Text = "Введіть інтервал оновлення в секундах";
            button3.Text = "Змінити інтервал оновлення";
        }
        class Node
        {
            public int value { get; set; }
            public int ill { get; set; }
            public int immune { get; set; }
            public int row { get; }
            public int col { get; }
            public Node(int row, int col, int value, int ill, int immune)
            {
                this.row = row;
                this.col = col;
                this.value = value;
                this.ill = ill;
                this.immune = immune;
            }
            public int Getrow()
            {
                return row;
            }
            public int Getcol()
            {
                return col;
            }
            public int Getvalue()
            {
                return value;
            }
            public int Getill()
            {
                return ill;
            }
            public void Increceill()
            {
                ill++;
            }

            public int Getimunne()
            {
                return immune;
            }
            public void Increceimunne()
            {
                immune++;
            }

        }
        private static Node[,] generate_matrix(int n, int m)
        {
            Node[,] _matrix = new Node[n, m];
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    _matrix[i, j] = new Node(i, j, 2, 0, 0);
                }
            }
            return _matrix;
        }
        //print matrix
        private void printMatrix(Node[,] matrix)
        {
            DataGridView _dataGridView = dataGridView1;
            _dataGridView.Columns.Clear(); ;
            _dataGridView.Rows.Clear();

            //Колонки та рядки атвоматично підлаштовуються під вміст
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            
           
            int rows = matrix.GetLength(0);
            int columns = matrix.GetLength(1);
            for (int i = 0; i < _columns; i++)
            {
                _dataGridView.Columns.Add($"{i + 1}", $"{i + 1}");
            }
            for (int i = 0; i < rows; i++)
            {
                String[] rawData = new String[columns];
                for (int j = 0; j < columns; j++)
                {
                    rawData[j] ="";
                }
                _dataGridView.Rows.Add(rawData);
                for (int j = 0;j < columns; j++)
                {
                    if (matrix[i, j].Getvalue() == 0)
                    {
                        _dataGridView.Rows[i].Cells[j].Style.BackColor = Color.Red;
                    }
                    else if (matrix[i, j].Getvalue() == 1)
                    {
                        _dataGridView.Rows[i].Cells[j].Style.BackColor = Color.Yellow;
                    }
                    else
                    {
                        _dataGridView.Rows[i].Cells[j].Style.BackColor = Color.Green;
                    }
                }
            }
        }
        private void OnTimedEvent(object sender, EventArgs e)
        {
            int rows = _rows;
            int columns = _columns;
            // create random for changing matrix elements
            Node[,] newMatrix = _matrix;
            for (int i = 0; i < newMatrix.GetLength(0); i++)
            {
                for (int j = 0; j < newMatrix.GetLength(1); j++)
                {
                    if (newMatrix[i, j].Getill() == 6)
                    {
                        newMatrix[i, j].value = 1;
                        newMatrix[i, j].ill = 0;
                    }
                    if (newMatrix[i, j].Getvalue() == 0)
                    {
                        if (i>0 &&newMatrix[i - 1, j].Getvalue() == 2)
                        {
                            if (random.NextDouble() < 0.5)
                            {
                                newMatrix[i - 1, j].value = 0;
                                newMatrix[i - 1, j].ill = 1;
                            }
                        }
                        else if (i<rows-1 &&newMatrix[i + 1, j].Getvalue() == 2)
                        {
                            if (random.NextDouble() < 0.5)
                            {
                                newMatrix[i + 1, j].value = 0;
                                newMatrix[i + 1, j].ill = 1;
                            }
                        }
                        else if (j>0 &&newMatrix[i, j - 1].Getvalue() == 2)
                        {
                            if (random.NextDouble() < 0.5)
                            {
                                newMatrix[i, j - 1].value = 0;
                                newMatrix[i, j - 1].ill = 1;
                            }
                        }
                        else if (j<columns-1 &&newMatrix[i, j + 1].Getvalue() == 2)
                        {
                            if (random.NextDouble() < 0.5)
                            {
                                newMatrix[i, j + 1].value = 0;
                                newMatrix[i, j + 1].ill = 1;
                            }
                        }
                        newMatrix[i, j].Increceill();
                    }
                    if (newMatrix[i, j].Getvalue() == 1)
                    {
                        newMatrix[i, j].Increceimunne();
                        if (newMatrix[i, j].Getimunne() == 4)
                        {
                            newMatrix[i, j].value = 2;
                            newMatrix[i, j].immune = 0;
                        }
                    }
                }
            }
            _matrix = newMatrix;
            printMatrix(_matrix);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            int columns = int.Parse(textBox2.Text);
            int rows = int.Parse(textBox1.Text);
            if (rows % 2 == 0 || columns % 2 == 0)
            {
                MessageBox.Show("Введіть непарне число рядків та стовпців");
            }
            else
            {
                // make global shape
                _rows = rows;
                _columns = columns;
                Node[,] matrix = generate_matrix(rows, columns);

                //make central elemen 0 cause it ill
                matrix[rows / 2, columns / 2].value = 0;
                _matrix = matrix;
                printMatrix(matrix);

                // Create a timer with a 2-second interval
                
                timer.Interval = 2000;
                timer.Tick += new EventHandler(OnTimedEvent);
                timer.Start();
            }

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            //columns
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            //rows
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer.Tick += null;
            timer.Stop();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            //інтервал оновлення
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if(!int.TryParse(textBox3.Text, out int interval)) { 
                MessageBox.Show("Введіть число для інтервалу оновлення");
                return;
            }
            if (interval <= 0) { 
                MessageBox.Show("Інтервал оновлення має бути більшим за 0");
                return;
            }
            timer.Interval = interval*1000;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}