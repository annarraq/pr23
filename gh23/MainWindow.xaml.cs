using System;
using System.Data;
using System.Windows;
using System.Windows.Media;

namespace gh23
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int size = 20;
            int[,] a = new int[size, size];

            DataTable dt = new DataTable();
            for (int j = 0; j < size; j++)
            {
                dt.Columns.Add("Col" + j, typeof(int));
            }

            Random rand = new Random();

            for (int i = 0; i < size; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < size; j++)
                {
                    a[i, j] = rand.Next(-100, 100);
                    row[j] = a[i, j];
                }
                dt.Rows.Add(row);
            }

            dataGridView1.ItemsSource = dt.DefaultView;

            string result = "найденные локальные максимумы:\n";
            int count = 0;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    int current = a[i, j];
                    bool isLocalMax = true;

                    for (int di = -1; di <= 1; di++)
                    {
                        for (int dj = -1; dj <= 1; dj++)
                        {
                            if (di == 0 && dj == 0) continue;

                            int ni = i + di;
                            int nj = j + dj;

                            if (ni >= 0 && ni < size && nj >= 0 && nj < size)
                            {
                                if (a[ni, nj] >= current)
                                {
                                    isLocalMax = false;
                                    break;
                                }
                            }
                        }
                        if (!isLocalMax) break;
                    }

                    if (isLocalMax)
                    {
                        count++;
                        result += $"Строка {i + 1}, Столбец {j + 1} : {current}\n";
                    }
                }
            }

            if (count == 0)
                textBox1.Text = "локальных максимумов не найдено.";
            else
                textBox1.Text = $"найдено {count} локальных максимумов:\n" + result;
        }

        private void dataGridView1_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {

        }
    }
}