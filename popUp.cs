using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class popUp : MonoBehaviour
{
	public static popUp inst;

	private static int openCount;

	public static GameObject[] messages;

	private void Awake()
	{
		inst = this;
		openCount = 0;
		messages = new GameObject[transform.childCount];
		for (int i = 0; i < transform.childCount; i++)
		{
			messages[i] = transform.GetChild(i).gameObject;
		}
		messages[0].SetActive(value: false);
	}

	public void messageQuick(string text)
	{
		if (openCount <= 2)
		{
			GameObject gameObject = messages[openCount];
			gameObject.SetActive(value: true);
			openCount++;
			gameObject.GetComponent<Text>().text = text;
			StartCoroutine(showMessage(gameObject, 1f));
		}
	}

	public void message(string text)
	{
		if (openCount <= 2)
		{
			GameObject gameObject = messages[openCount];
			gameObject.SetActive(value: true);
			openCount++;
			gameObject.GetComponent<Text>().text = text;
			StartCoroutine(showMessage(gameObject, 3.5f));
		}
	}

	private IEnumerator showMessage(GameObject obj, float time)
	{
		obj.SetActive(value: true);
		yield return new WaitForSeconds(time);
		obj.SetActive(value: false);
		openCount--;
	}
}
