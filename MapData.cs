using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;
using System.Text.Json;

namespace DoAnTriTueNhanTao
{
    public class MapData
    {
        public const int GridSize = 30;
        public bool[][] NodeStates { get; set; } = new bool[GridSize][];
        // Danh sách kết nối giữa các node, mỗi kết nối là Tuple<startRow, startCol, endRow, endCol>
        public List<Tuple<int, int, int, int>> Connections { get; set; } = new List<Tuple<int, int, int, int>>();
        public void SaveToFile(string path)
        {
            var json = JsonSerializer.Serialize(NodeStates);
            File.WriteAllText(path, json);
        }

        public void LoadFromFile(string path)
        {
            if (!File.Exists(path)) return;
            var json = File.ReadAllText(path);
            NodeStates = JsonSerializer.Deserialize<bool[][]>(json);
        }
    }
}
