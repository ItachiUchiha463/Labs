using System;
using System.Drawing;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatMet_LW_
{
    public class SimplexSolver
    {
        private double[,] tableau;
        private int numCols, numRows;
        private int lastRow;
        private bool finished = false;

        private int pivotRow = -1, pivotCol = -1;

        public double[] solution;
        private string[] basicVariables;

        public SimplexSolver(double[] objective, double[,] constraints, double[] rhs)
        {
            numRows = objective.Length;
            numCols = rhs.Length;
            tableau = new double[numCols + 1, numRows + numCols + 1];
            solution = new double[numRows];
            basicVariables = new string[numCols];

            for (int i = 0; i < numCols; i++)
            {
                for (int j = 0; j < numRows; j++)
                    tableau[i, j] = constraints[i, j];

                tableau[i, numRows + i] = 1.0;
                tableau[i, tableau.GetLength(1) - 1] = rhs[i];
                basicVariables[i] = "x" + (numRows + i + 1);
            }

            for (int j = 0; j < numRows; j++)
                tableau[numCols, j] = -objective[j];

            lastRow = numCols;
        }

        public bool Step()
        {
            if (finished) return false;

            pivotCol = -1;
            double mostNegative = 0.0;
            for (int j = 0; j < tableau.GetLength(1) - 1; j++)
            {
                if (tableau[lastRow, j] < mostNegative)
                {
                    mostNegative = tableau[lastRow, j];
                    pivotCol = j;
                }
            }

            if (pivotCol == -1)
            {
                finished = true;
                CollectSolution();
                return false;
            }

            pivotRow = -1;
            double minRatio = double.PositiveInfinity;
            for (int i = 0; i < numCols; i++)
            {
                double val = tableau[i, pivotCol];
                if (val > 1e-12)
                {
                    double ratio = tableau[i, tableau.GetLength(1) - 1] / val;
                    if (ratio < minRatio)
                    {
                        minRatio = ratio;
                        pivotRow = i;
                    }
                }
            }

            if (pivotRow == -1) throw new Exception("Задача необмежена");

            basicVariables[pivotRow] = "x" + (pivotCol + 1);

            double pivot = tableau[pivotRow, pivotCol];
            for (int j = 0; j < tableau.GetLength(1); j++)
                tableau[pivotRow, j] /= pivot;

            for (int i = 0; i < tableau.GetLength(0); i++)
            {
                if (i == pivotRow) continue;
                double factor = tableau[i, pivotCol];
                for (int j = 0; j < tableau.GetLength(1); j++)
                    tableau[i, j] -= factor * tableau[pivotRow, j];
            }

            return true;
        }

        public double GetProfit()
        {
            return tableau[numCols, tableau.GetLength(1) - 1];
        }

        public string GetBasicVariables()
        {
            List<string> basicVars = new List<string>();
            for (int j = 0; j < numRows; j++)
            {
                for (int i = 0; i < numCols; i++)
                {
                    if (Math.Abs(tableau[i, j] - 1.0) < 1e-9)
                    {
                        bool onlyOne = true;
                        for (int k = 0; k < numCols; k++)
                            if (k != i && Math.Abs(tableau[k, j]) > 1e-9) { onlyOne = false; break; }

                        if (onlyOne)
                        {
                            basicVars.Add("x" + (j + 1));
                            break;
                        }
                    }
                }
            }
            return basicVars.Count > 0 ? string.Join(", ", basicVars) : "-";
        }

        public void ShowTableauWithTheta(DataGridView dgv)
        {
            int rows = tableau.GetLength(0);
            int totalVars = tableau.GetLength(1) - 1;
            dgv.Columns.Clear();
            dgv.Rows.Clear();

            dgv.Columns.Add("basis", "Базис");
            dgv.Columns.Add("coef", "Коеф. базису");
            dgv.Columns.Add("rhs", "A0");
            for (int j = 0; j < totalVars; j++)
                dgv.Columns.Add("x" + (j + 1), "x" + (j + 1));
            dgv.Columns.Add("theta", "Θ");

            dgv.RowCount = rows;

            int nextPivotCol = -1;
            int nextPivotRow = -1;
            double minDelta = double.PositiveInfinity;

            for (int j = 0; j < totalVars; j++)
            {
                if (tableau[lastRow, j] < -1e-12)
                {
                    for (int i = 0; i < rows - 1; i++)
                    {
                        double val = tableau[i, j];
                        if (val > 1e-12)
                        {
                            double theta = tableau[i, totalVars] / val;
                            if (theta < minDelta)
                            {
                                minDelta = theta;
                                nextPivotCol = j;
                                nextPivotRow = i;
                            }
                        }
                    }
                }
            }

            for (int i = 0; i < rows; i++)
            {
                string basicVar = "-";
                int basicColIndex = -1;
                for (int j = 0; j < totalVars; j++)
                {
                    if (Math.Abs(tableau[i, j] - 1.0) < 1e-9)
                    {
                        bool onlyOne = true;
                        for (int k = 0; k < rows - 1; k++)
                        {
                            if (k != i && Math.Abs(tableau[k, j]) > 1e-9)
                            {
                                onlyOne = false;
                                break;
                            }
                        }
                        if (onlyOne)
                        {
                            basicVar = "x" + (j + 1);
                            basicColIndex = j;
                            break;
                        }
                    }
                }
                dgv[0, i].Value = basicVar;
                double basicCoef = (basicColIndex >= 0) ? tableau[i, basicColIndex] : 0.0;
                dgv[1, i].Value = Math.Round(basicCoef, 2);
                dgv[2, i].Value = Math.Round(tableau[i, totalVars], 2);
                for (int j = 0; j < totalVars; j++)
                    dgv[3 + j, i].Value = Math.Round(tableau[i, j], 2);
                object thetaValue = "-";
                if (i < rows - 1 && nextPivotCol >= 0)
                {
                    double val = tableau[i, nextPivotCol];
                    if (val > 1e-12)
                        thetaValue = Math.Round(tableau[i, totalVars] / val, 2);
                }
                dgv[3 + totalVars, i].Value = thetaValue;
            }

            if (nextPivotRow >= 0 && nextPivotCol >= 0)
            {
                for (int j = 0; j < dgv.ColumnCount; j++)
                    dgv[j, nextPivotRow].Style.BackColor = Color.LightCoral;

                for (int i = 0; i < dgv.RowCount; i++)
                    dgv[3 + nextPivotCol, i].Style.BackColor = Color.LightGreen;
            }

            dgv.ClearSelection();
        }

        private void CollectSolution()
        {
            int cols = tableau.GetLength(1) - 1;
            for (int j = 0; j < numRows; j++)
            {
                bool isBasic = false;
                for (int i = 0; i < numCols; i++)
                {
                    if (Math.Abs(tableau[i, j] - 1.0) < 1e-9)
                    {
                        bool onlyOne = true;
                        for (int k = 0; k < numCols; k++)
                        {
                            if (k != i && Math.Abs(tableau[k, j]) > 1e-9) { onlyOne = false; break; }
                        }
                        if (onlyOne)
                        {
                            solution[j] = tableau[i, cols];
                            isBasic = true;
                            break;
                        }
                    }
                }

                if (!isBasic)
                    solution[j] = 0.0;
            }
        }
    }
}
