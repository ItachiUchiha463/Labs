using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatMet_LW_
{
    public partial class Form1 : Form
    {
        SimplexSolver solver;
        public Form1()
        {
            InitializeComponent();
            numericUpDown1.Value = 2;
            numericUpDown2.Value = 2;
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            int numVars = (int)numericUpDown1.Value;
            dataGridView1.Columns.Clear();
            dataGridView1.Rows.Clear();

            dataGridView1.ColumnCount = numVars;
            dataGridView1.RowCount = 1;

            for (int i = 0; i < numVars; i++)
                dataGridView1.Columns[i].HeaderText = "x" + (i + 1);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void numericUpDown2_ValueChanged(object sender, EventArgs e)
        {
            int numVars = (int)numericUpDown1.Value;
            int numConstraints = (int)numericUpDown2.Value;

            dataGridView2.Columns.Clear();
            dataGridView2.Rows.Clear();
            dataGridView2.ColumnCount = numVars + 1;
            dataGridView2.RowCount = numConstraints;

            for (int i = 0; i < numVars; i++)
                dataGridView2.Columns[i].HeaderText = "x" + (i + 1);
            dataGridView2.Columns[numVars].HeaderText = "RHS";

            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private double GetCellDouble(DataGridView dgv, int col, int row)
        {
            object val = dgv[col, row].Value;
            if (val == null) return 0.0;
            string s = val.ToString().Trim();

            if (double.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out double d))
                return d;
            if (double.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out d))
                return d;

            throw new FormatException($"Не вдалося перетворити '{s}' у число (col={col}, row={row}).");
        }

        private void розвToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int numVars = (int)numericUpDown1.Value;
            int numConstraints = (int)numericUpDown2.Value;

            double[] objective = new double[numVars];
            for (int j = 0; j < numVars; j++)
                objective[j] = GetCellDouble(dataGridView1, j, 0);

            double[,] constraints = new double[numConstraints, numVars];
            double[] rhs = new double[numConstraints];
            for (int i = 0; i < numConstraints; i++)
            {
                for (int j = 0; j < numVars; j++)
                    constraints[i, j] = GetCellDouble(dataGridView2, j, i);
                rhs[i] = GetCellDouble(dataGridView2, numVars, i);
            }

            solver = new SimplexSolver(objective, constraints, rhs);
            solver.ShowTableauWithTheta(dataGridView3);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (solver.Step())
                solver.ShowTableauWithTheta(dataGridView3);
            else
            {
                solver.ShowTableauWithTheta(dataGridView3);
                StringBuilder sb = new StringBuilder();
                for (int i = 0; i < solver.solution.Length; i++)
                    sb.AppendLine($"x{i + 1} = {solver.solution[i]}");
                sb.AppendLine("Максимальний прибуток = " + solver.GetProfit());
                MessageBox.Show(sb.ToString(), "Розв'язок");
            }
        }
    }
}
