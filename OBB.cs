using UnityEngine;

public struct OBB
{
	public Quaternion rotation;

	public Vector3 position;

	public Vector3 extents;

	public Vector3 forward;

	public Vector3 right;

	public Vector3 up;

	public float reject;

	public OBB(Bounds bounds)
		: this(Vector3.zero, Vector3.one, Quaternion.identity, bounds)
	{
	}

	public OBB(Transform transform, Bounds bounds)
		: this(transform.position, transform.lossyScale, transform.rotation, bounds)
	{
	}

	public OBB(Vector3 position, Vector3 scale, Quaternion rotation, Bounds bounds)
	{
		this.rotation = rotation;
		this.position = position + rotation * Vector3.Scale(scale, bounds.center);
		extents = Vector3.Scale(scale, bounds.extents);
		forward = rotation * Vector3.forward;
		right = rotation * Vector3.right;
		up = rotation * Vector3.up;
		reject = extents.sqrMagnitude;
	}

	public OBB(Vector3 position, Quaternion rotation, Bounds bounds)
	{
		this.rotation = rotation;
		this.position = position + rotation * bounds.center;
		extents = bounds.extents;
		forward = rotation * Vector3.forward;
		right = rotation * Vector3.right;
		up = rotation * Vector3.up;
		reject = extents.sqrMagnitude;
	}

	public OBB(Vector3 position, Vector3 size, Quaternion rotation)
	{
		this.rotation = rotation;
		this.position = position;
		extents = size * 0.5f;
		forward = rotation * Vector3.forward;
		right = rotation * Vector3.right;
		up = rotation * Vector3.up;
		reject = extents.sqrMagnitude;
	}

	public void Transform(Vector3 position, Vector3 scale, Quaternion rotation)
	{
		this.rotation *= rotation;
		this.position = position + rotation * Vector3.Scale(scale, this.position);
		extents = Vector3.Scale(scale, extents);
	}

	public Vector3 ClosestPoint(Vector3 target)
	{
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		Vector3 vector = position;
		Vector3 lhs = target - position;
		float num = Vector3.Dot(lhs, right);
		Vector3 vector2;
		if ((double)num > (double)extents.x)
		{
			vector2 = vector + right * extents.x;
		}
		else if ((double)num < 0.0 - (double)extents.x)
		{
			vector2 = vector - right * extents.x;
		}
		else
		{
			flag = true;
			vector2 = vector + right * num;
		}
		float num2 = Vector3.Dot(lhs, up);
		Vector3 vector3;
		if ((double)num2 > (double)extents.y)
		{
			vector3 = vector2 + up * extents.y;
		}
		else if ((double)num2 < 0.0 - (double)extents.y)
		{
			vector3 = vector2 - up * extents.y;
		}
		else
		{
			flag2 = true;
			vector3 = vector2 + up * num2;
		}
		float num3 = Vector3.Dot(lhs, forward);
		Vector3 result;
		if ((double)num3 > (double)extents.z)
		{
			result = vector3 + forward * extents.z;
		}
		else if ((double)num3 < 0.0 - (double)extents.z)
		{
			result = vector3 - forward * extents.z;
		}
		else
		{
			flag3 = true;
			result = vector3 + forward * num3;
		}
		if (!(flag & flag2 & flag3))
		{
			return result;
		}
		return target;
	}

	public bool Intersects(OBB target)
	{
		Matrix4x4 matrix4x = Matrix4x4.Rotate(rotation);
		Matrix4x4 matrix4x2 = Matrix4x4.Rotate(target.rotation);
		Vector3 vector = matrix4x.inverse.MultiplyPoint3x4(target.position - position);
		Matrix4x4 matrix4x3 = matrix4x.transpose * matrix4x2;
		Matrix4x4 identity = Matrix4x4.identity;
		for (int i = 0; i < 3; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				identity[i, j] = Mathf.Abs(matrix4x3[i, j]) + Mathf.Epsilon;
			}
		}
		if ((double)Mathf.Abs(vector.x) <= (double)extents.x + (double)target.extents.x * (double)identity[0, 0] + (double)target.extents.y * (double)identity[0, 1] + (double)target.extents.z * (double)identity[0, 2] && (double)Mathf.Abs(vector.y) <= (double)extents.y + (double)target.extents.x * (double)identity[1, 0] + (double)target.extents.y * (double)identity[1, 1] + (double)target.extents.z * (double)identity[1, 2] && (double)Mathf.Abs(vector.z) <= (double)extents.z + (double)target.extents.x * (double)identity[2, 0] + (double)target.extents.y * (double)identity[2, 1] + (double)target.extents.z * (double)identity[2, 2] && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[0, 0] + (double)vector.y * (double)matrix4x3[1, 0] + (double)vector.z * (double)matrix4x3[2, 0])) <= (double)extents.x * (double)identity[0, 0] + (double)extents.y * (double)identity[1, 0] + (double)extents.z * (double)identity[2, 0] + (double)target.extents.x && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[0, 1] + (double)vector.y * (double)matrix4x3[1, 1] + (double)vector.z * (double)matrix4x3[2, 1])) <= (double)extents.x * (double)identity[0, 1] + (double)extents.y * (double)identity[1, 1] + (double)extents.z * (double)identity[2, 1] + (double)target.extents.y && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[0, 2] + (double)vector.y * (double)matrix4x3[1, 2] + (double)vector.z * (double)matrix4x3[2, 2])) <= (double)extents.x * (double)identity[0, 2] + (double)extents.y * (double)identity[1, 2] + (double)extents.z * (double)identity[2, 2] + (double)target.extents.z && (double)Mathf.Abs((float)((double)vector.z * (double)matrix4x3[1, 0] - (double)vector.y * (double)matrix4x3[2, 0])) <= (double)extents.y * (double)identity[2, 0] + (double)extents.z * (double)identity[1, 0] + (double)target.extents.y * (double)identity[0, 2] + (double)target.extents.z * (double)identity[0, 1] && (double)Mathf.Abs((float)((double)vector.z * (double)matrix4x3[1, 1] - (double)vector.y * (double)matrix4x3[2, 1])) <= (double)extents.y * (double)identity[2, 1] + (double)extents.z * (double)identity[1, 1] + (double)target.extents.x * (double)identity[0, 2] + (double)target.extents.z * (double)identity[0, 0] && (double)Mathf.Abs((float)((double)vector.z * (double)matrix4x3[1, 2] - (double)vector.y * (double)matrix4x3[2, 2])) <= (double)extents.y * (double)identity[2, 2] + (double)extents.z * (double)identity[1, 2] + (double)target.extents.x * (double)identity[0, 1] + (double)target.extents.y * (double)identity[0, 0] && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[2, 0] - (double)vector.z * (double)matrix4x3[0, 0])) <= (double)extents.x * (double)identity[2, 0] + (double)extents.z * (double)identity[0, 0] + (double)target.extents.y * (double)identity[1, 2] + (double)target.extents.z * (double)identity[1, 1] && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[2, 1] - (double)vector.z * (double)matrix4x3[0, 1])) <= (double)extents.x * (double)identity[2, 1] + (double)extents.z * (double)identity[0, 1] + (double)target.extents.x * (double)identity[1, 2] + (double)target.extents.z * (double)identity[1, 0] && (double)Mathf.Abs((float)((double)vector.x * (double)matrix4x3[2, 2] - (double)vector.z * (double)matrix4x3[0, 2])) <= (double)extents.x * (double)identity[2, 2] + (double)extents.z * (double)identity[0, 2] + (double)target.extents.x * (double)identity[1, 1] + (double)target.extents.y * (double)identity[1, 0] && (double)Mathf.Abs((float)((double)vector.y * (double)matrix4x3[0, 0] - (double)vector.x * (double)matrix4x3[1, 0])) <= (double)extents.x * (double)identity[1, 0] + (double)extents.y * (double)identity[0, 0] + (double)target.extents.y * (double)identity[2, 2] + (double)target.extents.z * (double)identity[2, 1] && (double)Mathf.Abs((float)((double)vector.y * (double)matrix4x3[0, 1] - (double)vector.x * (double)matrix4x3[1, 1])) <= (double)extents.x * (double)identity[1, 1] + (double)extents.y * (double)identity[0, 1] + (double)target.extents.x * (double)identity[2, 2] + (double)target.extents.z * (double)identity[2, 0])
		{
			return (double)Mathf.Abs((float)((double)vector.y * (double)matrix4x3[0, 2] - (double)vector.x * (double)matrix4x3[1, 2])) <= (double)extents.x * (double)identity[1, 2] + (double)extents.y * (double)identity[0, 2] + (double)target.extents.x * (double)identity[2, 1] + (double)target.extents.y * (double)identity[2, 0];
		}
		return false;
	}
}
