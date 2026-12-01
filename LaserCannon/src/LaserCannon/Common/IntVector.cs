using System;
using UnityEngine;

namespace Common;

public struct IntVector : IEquatable<IntVector>
{
	public int x;

	public int y;

	public int z;

	public int magnitude => (int)Mathf.Sqrt((float)(x * x + y * y + z * z));

	public IntVector(int x, int y, int z)
	{
		this.x = x;
		this.y = y;
		this.z = z;
	}

	public IntVector(Vector3 vector3)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		x = (int)vector3.x;
		y = (int)vector3.y;
		z = (int)vector3.z;
	}

	public IntVector(string stringXYZ, char splitChar = ' ')
	{
		string[] array = stringXYZ.Split(splitChar);
		int.TryParse(array[0], out x);
		int.TryParse(array[1], out y);
		int.TryParse(array[2], out z);
	}

	public static implicit operator IntVector(Vector3 v)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		return new IntVector((int)v.x, (int)v.y, (int)v.z);
	}

	public static implicit operator Vector3(IntVector v)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3((float)v.x, (float)v.y, (float)v.z);
	}

	public static int Distance(IntVector a, IntVector b)
	{
		return (a - b).magnitude;
	}

	public Vector3 ToVector3()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		return new Vector3((float)x, (float)y, (float)z);
	}

	public static IntVector operator +(IntVector a, IntVector b)
	{
		return new IntVector(a.x + b.x, a.y + b.y, a.z + b.z);
	}

	public static IntVector operator -(IntVector a, IntVector b)
	{
		return new IntVector(a.x - b.x, a.y - b.y, a.z - b.z);
	}

	public static IntVector operator *(IntVector a, IntVector b)
	{
		return new IntVector(a.x * b.x, a.y * b.y, a.z * b.z);
	}

	public static IntVector operator *(IntVector a, int b)
	{
		return new IntVector(a.x * b, a.y * b, a.z * b);
	}

	public static bool operator ==(IntVector objA, IntVector objB)
	{
		if ((object)objA == (object)objB)
		{
			return true;
		}
		if (objA.x == objB.x && objA.y == objB.y)
		{
			return objA.z == objB.z;
		}
		return false;
	}

	public static bool operator !=(IntVector objA, IntVector objB)
	{
		return !(objA == objB);
	}

	public bool Equals(IntVector other)
	{
		if ((object)this != (object)other)
		{
			if (x.Equals(other.x) && y.Equals(other.y))
			{
				return z.Equals(other.z);
			}
			return false;
		}
		return true;
	}

	public bool Equals(Vector3 vector3)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		IntVector intVector = new IntVector(vector3);
		if ((object)this != (object)intVector)
		{
			if (x.Equals(intVector.x) && y.Equals(intVector.y))
			{
				return z.Equals(intVector.z);
			}
			return false;
		}
		return true;
	}

	public override bool Equals(object obj)
	{
		if ((object)this != obj)
		{
			if (obj.GetType() == GetType())
			{
				return Equals((IntVector)obj);
			}
			return false;
		}
		return true;
	}

	public override int GetHashCode()
	{
		return (((x.GetHashCode() * 397) ^ y.GetHashCode()) * 397) ^ z.GetHashCode();
	}

	public override string ToString()
	{
		return $"{x} {y} {z}";
	}
}
