using System;
using System.Diagnostics;
using Unity.Burst;
using UnityNativeHull;

[DebuggerDisplay("TestShape: Id={Id}")]
[BurstCompile]

public struct TestShape : IEquatable<TestShape>, IComparable<TestShape>
{
    //唯一标识符
    public int Id;
    //形状的外壳（如多面体）
    public NativeHull Hull;

    //实现IEquatable接口的Equals方法，用于比较连个TestShape是否相等
    public bool Equals(TestShape other)
    {
        return Id == other.Id;
    }

    //重写对象的Equals方法，用于与其他对象比较是否相等
    public override bool Equals(object obj)
    {
        return obj is TestShape shape && shape.Equals(this);
    }

    //实现IComparable接口的CompareTo方法，用于根据Id对TestShape进行比较
    public int CompareTo(TestShape other)
    {
        return Id.CompareTo(other.Id);
    }

    //重写GetHashCode方法，用于为TestShape生成哈希码
    public override int GetHashCode()
    {
        return Id;
    }
}

