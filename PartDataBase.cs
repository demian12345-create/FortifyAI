using System;
using System.Reflection;
using UnityEngine;

public abstract class PartDataBase : MonoBehaviour
{
	[Serializable]
	public struct Data
	{
		[SerializeField]
		public int[] intArray;

		[SerializeField]
		public float[] floatArray;
	}

	public Data data;

	public bool test;

	public void SetData(Data savedData)
	{
		data = savedData;
		ApplyData();
	}

	public virtual void ApplyData()
	{
	}

	[ContextMenu("test2")]
	public virtual void GetFields()
	{
		FieldInfo[] fields = GetType().GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			Debug.Log("Name: " + fieldInfo.Name + " Value: " + fieldInfo.GetValue(this));
		}
	}
}
