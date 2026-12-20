using UnityEngine;

public class randomOffset : MonoBehaviour
{
	public Animation anim;

	private void Start()
	{
		anim[anim.clip.name].normalizedTime = Random.Range(0f, 1f);
	}
}
