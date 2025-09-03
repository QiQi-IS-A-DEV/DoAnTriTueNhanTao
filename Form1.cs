using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DoAnTriTueNhanTao
{
    // Form chính của ứng dụng
    public partial class Form1 : Form
    {
        // Constants and fields
        private const int gridSize = 30; // Kích thước lưới 30 x 30
        private int cellSize; // Sẽ được tính động theo kích thước panel

        //Tạo mảng 2 chiều để chứa danh sách các node
        private Node[,] gridNodes = new Node[gridSize, gridSize];

        // Tạo mảng lưu trạng thái của các node
        private bool[,] nodeStates = new bool[gridSize, gridSize];

        // MapData để lưu/trả trạng thái node
        private MapData mapData = new MapData();

        // Nối 2 node lại với nhau
        private Node selectedNode = null;

        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            this.Load += Form1_Load;
            this.Resize += Form1_Resize;
        }

        // khởi tạo map dạng lưới
        private void panel_grid_Paint(object sender, PaintEventArgs e)
        {
            cellSize = Math.Min(panel_grid.Width / gridSize, panel_grid.Height / gridSize);

            // Vẽ các đường nối giữa các node (một lần duy nhất)
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    Node node = gridNodes[row, col];
                    foreach (var neighbor in node.Neighbors.Keys)
                    {
                        int x1 = node.Col * cellSize + cellSize / 2;
                        int y1 = node.Row * cellSize + cellSize / 2;
                        int x2 = neighbor.Col * cellSize + cellSize / 2;
                        int y2 = neighbor.Row * cellSize + cellSize / 2;

                        e.Graphics.DrawLine(Pens.BlueViolet, x1, y1, x2, y2);
                    }
                }
            }

            // Vẽ từng ô lưới
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    int x = col * cellSize;
                    int y = row * cellSize;

                    // Nếu node đang bật thì chuyển sang màu khác
                    if (nodeStates[row, col])
                        e.Graphics.FillRectangle(Brushes.LightBlue, x, y, cellSize, cellSize);
                    else
                        e.Graphics.FillRectangle(Brushes.White, x, y, cellSize, cellSize);

                    e.Graphics.DrawRectangle(Pens.Black, x, y, cellSize, cellSize);

                    if (cellSize >= 20)
                    {
                        int nodeNumber = row * gridSize + col + 1;
                        e.Graphics.DrawString(nodeNumber.ToString(), this.Font, Brushes.Blue, x + 3, y + 3);
                    }
                }
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // Khởi tạo các node
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    gridNodes[row, col] = new Node(row, col);
                }
            }

            // Load trạng thái node từ file (nếu có)
            mapData.LoadFromFile("map.json");
            if (mapData.NodeStates != null && mapData.NodeStates.Length == gridSize)
            {
                // Convert bool[][] to bool[,]
                for (int row = 0; row < gridSize; row++)
                {
                    for (int col = 0; col < gridSize; col++)
                    {
                        nodeStates[row, col] = mapData.NodeStates[row][col];
                    }
                }
            }
            else
            {
                nodeStates = new bool[gridSize, gridSize];
            }
            panel_grid.Invalidate();
            // Thiết lập kích thước panel
            if (mapData.Connections != null)
            {
                foreach (var conn in mapData.Connections)
                {
                    Node a = gridNodes[conn.Item1, conn.Item2];
                    Node b = gridNodes[conn.Item3, conn.Item4];
                    double weight = a.GetDistance(b);
                    a.Neighbors[b] = weight;
                    b.Neighbors[a] = weight;
                }
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            panel_grid.Width = this.ClientSize.Width * 2 / 3;
            panel_grid.Height = this.ClientSize.Height - 20; // trừ khoảng mép nếu có
            panel_grid.Invalidate();
        }

        private void panel_Button_Paint(object sender, PaintEventArgs e)
        {
            // No implementation
        }

        // Hàm xử lý click chuột để bật tắt các node
        private void panel_grid_MouseClick(object sender, MouseEventArgs e)
        {
            if (cellSize == 0) return;
            int col = e.X / cellSize;
            int row = e.Y / cellSize;

            if (row >= 0 && row < gridSize && col >= 0 && col < gridSize)
            {
                Node clickedNode = gridNodes[row, col];

                if (selectedNode == null)
                {
                    // Chọn node đầu tiên
                    selectedNode = clickedNode;
                }
                else
                {
                    // Nối selectedNode và clickedNode
                    double weight = selectedNode.GetDistance(clickedNode);
                    selectedNode.Neighbors[clickedNode] = weight;
                    clickedNode.Neighbors[selectedNode] = weight;

                    selectedNode = null; // Reset để chọn lại cặp tiếp theo
                }

                // Đảo trạng thái màu như cũ
                nodeStates[row, col] = !nodeStates[row, col];
                panel_grid.Invalidate();
            }
        }

        // Hàm lưu node vào file *.txt
        //private void SaveNodeStates(string filePath)
        //{
        //    using (StreamWriter writer = new StreamWriter(filePath))
        //    {
        //        for (int row = 0; row < gridSize; row++)
        //        {
        //            for (int col = 0; col < gridSize; col++)
        //            {
        //                writer.Write(nodeStates[row, col] ? "1" : "0");
        //                if (col < gridSize - 1)
        //                    writer.Write(",");
        //            }
        //            writer.WriteLine();
        //        }
        //    }
        //}

        //private void LoadNodeStates(string filePath)
        //{
        //    if (!File.Exists(filePath))
        //        return;

        //    var lines = File.ReadAllLines(filePath);
        //    for (int row = 0; row < gridSize && row < lines.Length; row++)
        //    {
        //        var cells = lines[row].Split(',');
        //        for (int col = 0; col < gridSize && col < cells.Length; col++)
        //        {
        //            nodeStates[row, col] = cells[col] == "1";
        //        }
        //    }
        //}

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Lưu trạng thái của các node
            mapData.NodeStates = ConvertToJaggedArray(nodeStates);
            mapData.SaveToFile("map.json");

            // Lưu kết nối giữa các node
            mapData.Connections.Clear();
            for (int row = 0; row < gridSize; row++)
            {
                for (int col = 0; col < gridSize; col++)
                {
                    var node = gridNodes[row, col];
                    if (node != null && node.Neighbors != null)
                    {
                        foreach (var neighbor in node.Neighbors.Keys)
                        {
                            // Đảm bảo chỉ lưu 1 chiều (không lưu ngược lại)
                            if (node.Row <= neighbor.Row && node.Col <= neighbor.Col)
                            {
                                mapData.Connections.Add(Tuple.Create(node.Row, node.Col, neighbor.Row, neighbor.Col));
                            }
                        }
                    }
                }
            }
        }


        // Helper method to convert a 2D array to a jagged array
        private bool[][] ConvertToJaggedArray(bool[,] twoDimArray)
        {
            int rows = twoDimArray.GetLength(0);
            int cols = twoDimArray.GetLength(1);
            bool[][] jaggedArray = new bool[rows][];
            for (int i = 0; i < rows; i++)
            {
                jaggedArray[i] = new bool[cols];
                for (int j = 0; j < cols; j++)
                {
                    jaggedArray[i][j] = twoDimArray[i, j];
                }
            }
            return jaggedArray;
        }
    }
}
