using System.Diagnostics;
using Unity.Mathematics;

namespace UnityNativeHull
{
    // 在调试时，显示 NativeHalfEdge 结构体的各个字段值
    [DebuggerDisplay("NativeHalfEdge: Origin={Origin}, Face={Face}, Twin={Twin}, [Prev{Prev} Next={Next}]")]
    public struct NativeHalfEdge
    {
        // 环面中前一个边的索引
        public int Prev;

        // 环面中下一个边的索引
        public int Next;

        // 与此边相对的另一条边的索引
        public int Twin;

        // 该边所属面的索引
        public int Face;

        // 该边起点的顶点索引
        public int Origin;
    }
}
