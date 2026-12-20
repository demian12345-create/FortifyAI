using UnityEngine;

[ExecuteInEditMode]
public class cloudSpawn : MonoBehaviour
{
	public bool reset;

	private GameObject[] clouds;

	public GameObject[] prefabs;

	public int size = 400;

	public int elevationLow = 50;

	public int elevationHigh = 150;

	public int numberOfClouds = 140;

	private void OnEnable()
	{
		if (reset)
		{
			clouds = new GameObject[numberOfClouds];
			InstantiateClouds();
			combineMesh();
		}
	}

	private void InstantiateClouds()
	{
		int num = 0;
		GameObject original = null;
		for (int i = 0; i < numberOfClouds; i++)
		{
			if (num == 0)
			{
				original = prefabs[0];
			}
			if (num == 2)
			{
				original = prefabs[1];
				num = 0;
			}
			num++;
			clouds[i] = Object.Instantiate(original, randomPos(), Random.rotation);
			int num2 = Random.Range(100, 280);
			clouds[i].transform.localScale = new Vector3(num2, num2, num2);
			clouds[i].transform.parent = transform;
		}
	}

	private Vector3 randomPos()
	{
		int num = Random.Range(-size, size);
		int num2 = Random.Range(elevationLow, elevationHigh);
		int num3 = Random.Range(-size, size);
		return new Vector3(num, num2, num3);
	}

	private void combineMesh()
	{
		CombineInstance[] array = new CombineInstance[GetComponentsInChildren<MeshFilter>().Length];
		for (int i = 0; i < transform.childCount; i++)
		{
			array[i].mesh = transform.GetChild(i).GetComponent<MeshFilter>().sharedMesh;
			array[i].transform = transform.GetChild(i).localToWorldMatrix;
			transform.GetChild(i).gameObject.SetActive(value: false);
		}
		transform.GetComponent<MeshFilter>().sharedMesh = new Mesh();
		transform.GetComponent<MeshFilter>().sharedMesh.CombineMeshes(array, mergeSubMeshes: true);
		transform.GetComponent<MeshFilter>().sharedMesh.RecalculateBounds();
		while (transform.childCount > 0)
		{
			Object.DestroyImmediate(transform.GetChild(0).gameObject);
		}
	}
}
