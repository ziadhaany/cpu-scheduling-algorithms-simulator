using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace os
{
    public partial class Form1 : Form
    {
        public class CActor
        {
            public string process;
            public int start;
            public int end;
        }
        string selectedAlgorithm = "";
        int processCounter = 1;
        int rrQuantum = 0;
        List<CActor> ganttChart = new List<CActor>();
        public Form1()
        {
            InitializeComponent();
        }
        private void HideAlgorithms()
        {
            pictureBox1.Visible = false;
            pictureBox2.Visible = false;
            pictureBox3.Visible = false;
            pictureBox4.Visible = false;
            pictureBox5.Visible = false;
            pictureBox6.Visible = false;
            label1.Visible = true;
            label2.Visible = true;
            label3.Visible = true;
            add.Visible = true;
            del.Visible = true;
            cal.Visible = true;
            dataGridView1.Visible = true;
            textBox1.Visible = true;
            textBox2.Visible = true;
            back.Visible = true;
            label4.Visible = false;
            label5.Visible = false;
        }
        private void pictureBox1_Click_1(object sender, EventArgs e)
        {
            label3.Text = "First come first serve";
            this.Text = "First come first serve";
            selectedAlgorithm = "FCFS";
            HideAlgorithms();
        }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            label3.Text = "Shortest Job First (Preemptive)";
            this.Text= "Shortest Job First (Preemptive)";
            selectedAlgorithm = "SJF_P";
            HideAlgorithms();
        }
        private void pictureBox4_Click(object sender, EventArgs e)
        {
            label3.Text = "Shortest Job First(Non - Preemptive)";
            this.Text = "Shortest Job First(Non - Preemptive)";
            selectedAlgorithm = "SJF_NP";
            HideAlgorithms();
        }
        private void pictureBox6_Click(object sender, EventArgs e)
        {
            label3.Text = "Priority (Preemptive)";
            this.Text = "Priority (Preemptive)"; 
            selectedAlgorithm = "PRIORITY_P";
            label6.Visible = true;
            textBox3.Visible = true;
            label6.Text = "Enter Priority : ";
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "P_ID";
            dataGridView1.Columns[1].Name = "Arrival Time";
            dataGridView1.Columns[2].Name = "Burst Time";
            dataGridView1.Columns[3].Name = "Priority";
            dataGridView1.Columns[4].Name = "Waiting Time";
            dataGridView1.Columns[5].Name = "Turnaround Time";
            HideAlgorithms();
        }
        private void pictureBox5_Click(object sender, EventArgs e)
        {
            label3.Text = "Priority (Non - Preemptive)";
            this.Text= "Priority (Non - Preemptive)"; 
            selectedAlgorithm = "PRIORITY_NP";
            label6.Visible = true;
            textBox3.Visible = true;
            label6.Text = "Enter Priority : ";
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "P_ID";
            dataGridView1.Columns[1].Name = "Arrival Time";
            dataGridView1.Columns[2].Name = "Burst Time";
            dataGridView1.Columns[3].Name = "Priority";
            dataGridView1.Columns[4].Name = "Waiting Time";
            dataGridView1.Columns[5].Name = "Turnaround Time";
            HideAlgorithms();
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            label3.Text = "Round Robin";
            this .Text = "Round Robin";
            selectedAlgorithm = "RR";
            label6.Visible = true;
            textBox3.Visible = true;
            label6.Text = "Enter Quantum: ";
            dataGridView1.ColumnCount = 6;
            dataGridView1.Columns[0].Name = "P_ID";
            dataGridView1.Columns[1].Name = "Arrival Time";
            dataGridView1.Columns[2].Name = "Burst Time";
            dataGridView1.Columns[3].Name = "Quantum Time";
            dataGridView1.Columns[4].Name = "Waiting Time";
            dataGridView1.Columns[5].Name = "Turnaround Time";
            HideAlgorithms();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text ="Scheduling algorithms";
            label3.Text = "Scheduling algorithms";
            label1.Visible = false;
            label2.Visible = false;
            label3.Visible = true;
            label6.Visible = false;
            textBox3.Visible=false;
            add.Visible = false;
            del.Visible = false;
            cal.Visible = false;
            dataGridView1.Visible = false;
            textBox1.Visible = false;
            textBox2.Visible = false;
            back.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            dataGridView1.ColumnCount = 5;
            dataGridView1.Columns[0].Name = "P_ID";
            dataGridView1.Columns[1].Name = "Arrival Time";
            dataGridView1.Columns[2].Name = "Burst Time";
            dataGridView1.Columns[3].Name = "Waiting Time";
            dataGridView1.Columns[4].Name = "Turnaround Time";
            panel1.Visible = false;
        }
        private void button1_Click(object sender, EventArgs e)//ADD BUTTON 
        {
            int arrival, burst;
            if (selectedAlgorithm == "RR")
            {
                if (rrQuantum == 0)
                {
                    if (textBox3.Text == "")
                    {
                        MessageBox.Show("Enter Quantum");
                        return;
                    }
                    if (!int.TryParse(textBox3.Text, out rrQuantum))
                    {
                        MessageBox.Show("Quantum must be a number");
                        return;
                    }
                    if (rrQuantum <= 0)
                    {
                        MessageBox.Show("Quantum must be positive");
                        return;
                    }
                }
                if (textBox1.Text == "" || textBox2.Text == "")
                {
                    MessageBox.Show("Please fill all fields");
                    return;
                }
                if (!int.TryParse(textBox1.Text, out arrival) ||
                    !int.TryParse(textBox2.Text, out burst))
                {
                    MessageBox.Show("Enter numbers only");
                    return;
                }

                if (arrival < 0 || burst <= 0)
                {
                    MessageBox.Show("Values must be positive");
                    return;
                }
                string pid = "P" + processCounter;

                dataGridView1.Rows.Add(pid,
                                       arrival,
                                       burst,
                                       rrQuantum,
                                       "",
                                       "");

                processCounter++;
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Enabled = false;
                return;
            }
            arrival = -1; burst = -1; 
            int priority;

            if (selectedAlgorithm == "PRIORITY_P" || selectedAlgorithm == "PRIORITY_NP")
            {
                if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
                {
                    MessageBox.Show("Please fill all fields");
                    return;
                }
                if (!int.TryParse(textBox1.Text, out arrival) ||
                    !int.TryParse(textBox2.Text, out burst) ||
                    !int.TryParse(textBox3.Text, out priority))
                {
                    MessageBox.Show("Enter numbers only");
                    return;
                }
                if (arrival < 0 || burst <= 0 || priority <= 0)
                {
                    MessageBox.Show("Values must be positive");
                    return;
                }
                string pid = "P" + processCounter;
                dataGridView1.Rows.Add(pid, arrival, burst, priority, "", "");
                processCounter++;
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                return;
            }

            if (textBox1.Text == "" || textBox2.Text == "")
            {
                MessageBox.Show("Please fill all fields");
                return;
            }
            if (!int.TryParse(textBox1.Text, out arrival) ||!int.TryParse(textBox2.Text, out burst))
            {
                MessageBox.Show("Enter numbers only");
                return;
            }
            if (arrival < 0 || burst <= 0)
            {
                MessageBox.Show("Values must be positive");
                return;
            }
            string pid2 = "P" + processCounter;
            dataGridView1.Rows.Add(pid2, arrival, burst, "", "");
            processCounter++;
            textBox1.Clear();
            textBox2.Clear();
        }
        private void del_Click(object sender, EventArgs e)//delete BUTTON 
        {
            dataGridView1.Rows.Clear();
            processCounter = 1;
            label4.Visible = false;
            label5.Visible = false;
            ganttChart.Clear();
            panel1.Visible = false;
            textBox3.Text = null;
            textBox3.Enabled = true;
        }
        private void back_Click(object sender, EventArgs e)//back BUTTON
        {  
            label3.Text = "Scheduling algorithms";
            this.Text = "Scheduling algorithms"; 
            dataGridView1.Rows.Clear();
            ganttChart.Clear();
            processCounter = 1;
            pictureBox1.Visible = true;
            pictureBox2.Visible = true;
            pictureBox3.Visible = true;
            pictureBox4.Visible = true;
            pictureBox5.Visible = true;
            pictureBox6.Visible = true;
            label1.Visible = false;
            label2.Visible = false;
            add.Visible = false;
            del.Visible = false;
            cal.Visible = false;
            dataGridView1.Visible = false;
            textBox1.Visible = false;
            textBox2.Visible = false;
            back.Visible = false;
            label4.Visible = false;
            label5.Visible = false;
            panel1.Visible = false;
            label6.Visible = false;
            textBox3.Visible = false;
            textBox3.Text = null;
            textBox2.Text = null;
            textBox1.Text = null;
            textBox3.Enabled = true;
        }
        private void cal_Click(object sender, EventArgs e)//calculate  BUTTON
        {
            ganttChart.Clear();
            if (dataGridView1.Rows.Count == 0 || (dataGridView1.Rows.Count == 1 && dataGridView1.Rows[0].IsNewRow))
            {
                MessageBox.Show("Table is empty. Please add processes first!");
                return;
            }
            if (selectedAlgorithm == "FCFS")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<int> rowIndex = new List<int>();

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {

                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        burst.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value));
                        rowIndex.Add(i);
                    }
                }
                int n = arrival.Count;
                int time = 0;
                int totalWT = 0;
                int totalTAT = 0;

                for (int i = 0; i < n - 1; i++)
                {
                    for (int j = i + 1; j < n; j++)
                    {
                        if (arrival[j] < arrival[i])
                        {
                            int temp;

                            temp = arrival[i];
                            arrival[i] = arrival[j];
                            arrival[j] = temp;

                            temp = burst[i];
                            burst[i] = burst[j];
                            burst[j] = temp;

                            temp = rowIndex[i];
                            rowIndex[i] = rowIndex[j];
                            rowIndex[j] = temp;
                        }
                    }
                }

                for (int i = 0; i < n; i++)
                {
                    if (time < arrival[i])
                    {
                        time = arrival[i];
                    }

                    int startTime = time;
                    time += burst[i];

                    CActor ptrv = new CActor();
                    ptrv.start = startTime;
                    ptrv.process = dataGridView1.Rows[rowIndex[i]].Cells[0].Value.ToString();
                    ptrv.end = time;
                    ganttChart.Add(ptrv);

                    int tat = time - arrival[i];
                    int wt = tat - burst[i];

                    dataGridView1.Rows[rowIndex[i]].Cells[3].Value = wt;
                    dataGridView1.Rows[rowIndex[i]].Cells[4].Value = tat;

                    totalWT += wt;
                    totalTAT += tat;
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + ((float)totalWT / n);
                label5.Text = "Average Turnaround Time = " + ((float)totalTAT / n);
            }
            else if (selectedAlgorithm == "SJF_P")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<int> remaining = new List<int>();
                List<bool> done = new List<bool>();

                int n = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        burst.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value));
                        remaining.Add(burst[n]);
                        done.Add(false);
                        n++;
                    }
                }

                int time = 0;
                int completed = 0;
                int totalWT = 0;
                int totalTAT = 0;

                while (completed < n)
                {
                    int idx = -1;
                    int min = 99999;

                    for (int i = 0; i < n; i++)
                    {
                        if (arrival[i] <= time && done[i] == false && remaining[i] > 0)
                        {
                            if (remaining[i] < min)
                            {
                                min = remaining[i];
                                idx = i;
                            }
                        }
                    }
                    if (idx != -1)
                    {
                        int startTime = time;

                        remaining[idx]--;
                        time++;

                        string pid = "P" + (idx + 1);

                        if (ganttChart.Count > 0 && ganttChart[ganttChart.Count - 1].process == pid)
                        {
                            ganttChart[ganttChart.Count - 1].end = time;
                        }
                        else
                        {
                            CActor ptrv = new CActor();
                            ptrv.start = startTime;
                            ptrv.process = pid;
                            ptrv.end = time;
                            ganttChart.Add(ptrv);
                        }
                        if (remaining[idx] == 0)
                        {
                            done[idx] = true;
                            completed++;

                            int tat = time - arrival[idx];
                            int wt = tat - burst[idx];

                            dataGridView1.Rows[idx].Cells[3].Value = wt;
                            dataGridView1.Rows[idx].Cells[4].Value = tat;

                            totalWT += wt;
                            totalTAT += tat;
                        }
                    }
                    else
                    {
                        time++;
                    }
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + ((float)totalWT / n);
                label5.Text = "Average Turnaround Time = " + ((float)totalTAT / n);
            }
            else if (selectedAlgorithm == "SJF_NP")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<bool> done = new List<bool>();

                int n = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        burst.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value));
                        done.Add(false);
                        n++;
                    }
                }
                int time = 0;
                int completed = 0;
                int totalWT = 0;
                int totalTAT = 0;

                while (completed < n)
                {
                    int idx = -1;
                    int min = 99999;

                    for (int i = 0; i < n; i++)
                    {
                        if (arrival[i] <= time && done[i] == false)
                        {
                            if (burst[i] < min)
                            {
                                min = burst[i];
                                idx = i;
                            }
                        }
                    }

                    if (idx != -1)
                    {
                        int startTime = time;
                        time += burst[idx];

                        CActor ptrv = new CActor();
                        ptrv.start = startTime;
                        ptrv.process = "P" + (idx + 1);
                        ptrv.end = time;
                        ganttChart.Add(ptrv);

                        int tat = time - arrival[idx];
                        int wt = tat - burst[idx];

                        dataGridView1.Rows[idx].Cells[3].Value = wt;
                        dataGridView1.Rows[idx].Cells[4].Value = tat;

                        totalWT += wt;
                        totalTAT += tat;

                        done[idx] = true;
                        completed++;
                    }
                    else
                    {
                        time++;
                    }
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + ((float)totalWT / n);
                label5.Text = "Average Turnaround Time = " + ((float)totalTAT / n);

            }
            else if (selectedAlgorithm == "PRIORITY_P")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<int> priority = new List<int>();
                List<int> remaining = new List<int>();
                List<bool> done = new List<bool>();
                int n = 0;
                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        burst.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value));
                        priority.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value));
                        remaining.Add(burst[n]);
                        done.Add(false);
                        n++;
                    }
                }
                int time = 0;
                int completed = 0;
                int totalWT = 0;
                int totalTAT = 0;

                while (completed < n)
                {
                    int idx = -1;
                    int highestPriority = 99999;

                    for (int i = 0; i < n; i++)
                    {
                        if (arrival[i] <= time && done[i] == false && remaining[i] > 0)
                        {
                            if (priority[i] < highestPriority)
                            {
                                highestPriority = priority[i];
                                idx = i;
                            }
                        }
                    }

                    if (idx != -1)
                    {
                        int startTime = time;

                        remaining[idx]--;
                        time++;

                        string pid = dataGridView1.Rows[idx].Cells[0].Value.ToString();

                        if (ganttChart.Count > 0 && ganttChart[ganttChart.Count - 1].process == pid)
                        {
                            ganttChart[ganttChart.Count - 1].end = time;
                        }
                        else
                        {
                            CActor ptrv = new CActor();
                            ptrv.start = startTime;
                            ptrv.process = pid;
                            ptrv.end = time;
                            ganttChart.Add(ptrv);
                        }

                        if (remaining[idx] == 0)
                        {
                            done[idx] = true;
                            completed++;

                            int tat = time - arrival[idx];
                            int wt = tat - burst[idx];

                            dataGridView1.Rows[idx].Cells[4].Value = wt;
                            dataGridView1.Rows[idx].Cells[5].Value = tat;

                            totalWT += wt;
                            totalTAT += tat;
                        }
                    }
                    else
                    {
                        time++;
                    }
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + ((float)totalWT / n);
                label5.Text = "Average Turnaround Time = " + ((float)totalTAT / n);

            }
            else if (selectedAlgorithm == "PRIORITY_NP")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<int> Priority = new List<int>();
                List<bool> done = new List<bool>();

                int n = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        burst.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value));
                        Priority.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value));

                        done.Add(false);
                        n++;
                    }
                }

                int time = 0;
                int completed = 0;
                int totalWT = 0;
                int totalTAT = 0;

                while (completed < n)
                {
                    int idx = -1;
                    int min = 99999;

                    for (int i = 0; i < n; i++)
                    {
                        if (arrival[i] <= time && done[i] == false && Priority[i] < min)
                        {
                            min = Priority[i];
                            idx = i;
                        }
                    }

                    if (idx != -1)
                    {
                        int startTime = time;

                        time += burst[idx];

                        CActor ptrv = new CActor();
                        ptrv.start = startTime;
                        ptrv.process = dataGridView1.Rows[idx].Cells[0].Value.ToString();
                        ptrv.end = time;
                        ganttChart.Add(ptrv);

                        int tat = time - arrival[idx];
                        int wt = tat - burst[idx];

                        dataGridView1.Rows[idx].Cells[4].Value = wt;
                        dataGridView1.Rows[idx].Cells[5].Value = tat;

                        totalWT += wt;
                        totalTAT += tat;

                        done[idx] = true;
                        completed++;
                    }
                    else
                    {
                        time++;
                    }
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + ((float)totalWT / n);
                label5.Text = "Average Turnaround Time = " + ((float)totalTAT / n);
            }
            else if (selectedAlgorithm == "RR")
            {
                List<int> arrival = new List<int>();
                List<int> burst = new List<int>();
                List<int> remaining = new List<int>();
                int quantum = 0;

                for (int i = 0; i < dataGridView1.Rows.Count; i++)
                {
                    if (dataGridView1.Rows[i].IsNewRow == false)
                    {
                        arrival.Add(Convert.ToInt32(dataGridView1.Rows[i].Cells[1].Value));
                        int bt = Convert.ToInt32(dataGridView1.Rows[i].Cells[2].Value);
                        burst.Add(bt);
                        remaining.Add(bt);
                        if (quantum == 0)
                        {
                            quantum = Convert.ToInt32(dataGridView1.Rows[i].Cells[3].Value);
                        }
                    }
                }
                if (quantum <= 0)
                {
                    MessageBox.Show("Quantum must be > 0");
                    return;
                }
                int n = arrival.Count;

                int time = 0;
                int completed = 0;
                float totalWT = 0;
                float totalTAT = 0;

                while (completed < n)
                {
                    bool executed = false;

                    for (int i = 0; i < n; i++)
                    {
                        if (arrival[i] <= time && remaining[i] > 0)
                        {
                            executed = true;
                            int start = time;
                            if (remaining[i] > quantum)
                            {
                                time += quantum;
                                remaining[i] -= quantum;
                            }
                            else
                            {
                                time += remaining[i];
                                remaining[i] = 0;
                            }

                            CActor pnn = new CActor();
                            pnn.start = start;
                            pnn.end = time;
                            pnn.process = dataGridView1.Rows[i].Cells[0].Value.ToString();
                            ganttChart.Add(pnn);

                            if (remaining[i] == 0)
                            {
                                completed++;

                                int tat = time - arrival[i];
                                int wt = tat - burst[i];

                                dataGridView1.Rows[i].Cells[4].Value = wt;
                                dataGridView1.Rows[i].Cells[5].Value = tat;

                                totalWT += wt;
                                totalTAT += tat;
                            }
                        }
                    }
                    if (!executed)
                    {
                        time++;
                    }
                }
                panel1.Visible = true;
                label4.Visible = true;
                label5.Visible = true;
                label4.Text = "Average Waiting Time = " + (totalWT / n);
                label5.Text = "Average Turnaround Time = " + (totalTAT / n);
            }
        }
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

            Graphics g = e.Graphics;
            Pen borderPen = new Pen(Color.Black, 2);
            Font font = new Font("Times New Roman", 10, FontStyle.Bold);
            Brush textBrush = Brushes.Black;
            Brush boxBrush = Brushes.Linen;

            int startX = 10;
            int startY = 30;
            int boxHeight = 40;
            int scale = 15;
            int gap = 20;

            List<CActor> chart = ganttChart;

            if (chart == null || chart.Count == 0)
                return;

            int maxTime = chart[chart.Count - 1].end;
            int requiredWidth = startX + maxTime * scale + 50;
            int requiredHeight = startY + boxHeight + gap + 40;

            if (panel1.AutoScrollMinSize.Width < requiredWidth)
            {
                panel1.AutoScroll = true;
                panel1.AutoScrollMinSize = new Size(requiredWidth, requiredHeight);
            }
            int offsetX = panel1.AutoScrollPosition.X;
            int offsetY = panel1.AutoScrollPosition.Y;

            for (int i = 0; i < chart.Count; i++)
            {
                CActor item = chart[i];
                int x = startX + item.start * scale + offsetX;
                int width = (item.end - item.start) * scale;

                g.FillRectangle(boxBrush, x, startY + offsetY, width, boxHeight);
                g.DrawRectangle(borderPen, x, startY + offsetY, width, boxHeight);

                SizeF textSize = g.MeasureString(item.process, font);
                float textX = x + (width - textSize.Width) / 2;
                float textY = startY + offsetY + (boxHeight - textSize.Height) / 2;
                g.DrawString(item.process, font, textBrush, textX, textY);
            }

            int axisY = startY + boxHeight + gap + offsetY;
            g.DrawLine(borderPen, startX + offsetX, axisY,
                       startX + maxTime * scale + offsetX, axisY);

            for (int i = 0; i < chart.Count; i++)
            {
                int x = startX + chart[i].start * scale + offsetX;
                g.DrawLine(borderPen, x, axisY - 5, x, axisY + 5);
                string time = chart[i].start.ToString();
                SizeF size = g.MeasureString(time, font);
                g.DrawString(time, font, textBrush, x - size.Width / 2, axisY + 5);
            }

            int lastX = startX + chart[chart.Count - 1].end * scale + offsetX;
            g.DrawLine(borderPen, lastX, axisY - 5, lastX, axisY + 5);
            string lastTime = chart[chart.Count - 1].end.ToString();
            SizeF lastSize = g.MeasureString(lastTime, font);
            g.DrawString(lastTime, font, textBrush, lastX - lastSize.Width / 2, axisY + 5);
        } 
    }
}