using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DoAnTriTueNhanTao
{
    public class Node
    {
        public int Row { get; set; }
        public int Col { get; set; }
        //public object HashCode { get; set; }

        // Danh sách các node liền kề được kết nối kèm theo trọng số
        public Dictionary<Node, double> Neighbors { get; } = new Dictionary<Node, double>();

        public Node(int row, int col)
        {
            Row = row;
            Col = col;
        }

        // Tính khoảng cách Euclid giữa hai node
        public double GetDistance(Node other)
        {
            int dx = this.Col - other.Col;
            int dy = this.Row - other.Row;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        public override string ToString()
        {
            return $"({Row}, {Col})";
        }
        // So sánh hai node dựa trên vị trí của chúng
        public override bool Equals(object obj)
        {
            if (obj is Node other)
            {
                return this.Row == other.Row && this.Col == other.Col;
            }
            return false;
        }
        public override int GetHashCode()
        {
            // Cách đơn giản để tạo mã băm
            return Row * 1000 + Col;
        }
    }
}
