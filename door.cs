using System;
using System.Collections;
using UnityEngine;

public class door : MonoBehaviour
{
	public enum Type
	{
		door,
		hatch,
		garage,
		gate
	}

	[NonSerialized]
	public bool open = true;

	public Type type;

	public GameObject ladderArea;

	public MeshFilter mf;

	public Mesh openMesh;

	public Mesh closeMesh;

	public Collider closeCol;

	public Collider[] closeCols;

	public Collider openCol;

	public Collider[] openCols;

	public AudioSource AS;

	public doorController doorCtrl;

	public Transform doorCtrlCheckPos;

	public Transform hinge;

	public bool hingeCap;

	public string hingeName;

	private BuilderPart owner;

	public IEnumerator changeDoorMeshState(bool state, bool audio, bool send)
	{
		if (!owner)
		{
			owner = GetComponent<BuilderPart>();
		}
		if (state && !open)
		{
			open = true;
			if (send && BuilderSystem.multiplayer)
			{
				Sender.sendDoorChange(owner, state);
			}
			mf.sharedMesh = openMesh;
			if (audio)
			{
				StartCoroutine(playSound(open: true));
			}
			if (send)
			{
				yield return new WaitForSeconds(0.5f);
			}
			toggleColliders(open);
			owner.col = openCol;
			if (type == Type.hatch)
			{
				ladderArea.SetActive(value: true);
			}
		}
		if (!state && open)
		{
			open = false;
			if (send && BuilderSystem.multiplayer)
			{
				Sender.sendDoorChange(owner, state);
			}
			if (audio)
			{
				StartCoroutine(playSound(open: false));
			}
			mf.sharedMesh = closeMesh;
			toggleColliders(open);
			owner.col = closeCol;
			if (type == Type.hatch)
			{
				ladderArea.SetActive(value: false);
			}
		}
	}

	private void toggleColliders(bool open)
	{
		if ((bool)openCol)
		{
			openCol.enabled = open;
		}
		Collider[] array = openCols;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = open;
		}
		if ((bool)closeCol)
		{
			closeCol.enabled = !open;
		}
		array = closeCols;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].enabled = !open;
		}
	}

	public IEnumerator playSound(bool open)
	{
		AS.enabled = true;
		if (type == Type.door || type == Type.hatch)
		{
			if (open)
			{
				AS.clip = AudioPlayer.inst.doorOpen;
			}
			else
			{
				AS.clip = AudioPlayer.inst.doorClose;
			}
		}
		AS.Play();
		while (AS.isPlaying)
		{
			yield return null;
		}
		AS.enabled = false;
	}

	public void controlCheck()
	{
		Vector3 position = doorCtrlCheckPos.position;
		Collider[] array = Physics.OverlapSphere(position, 0.6f, 16777216);
		doorCtrl = null;
		float num = 0.55f;
		for (int i = 0; i < array.Length; i++)
		{
			doorController component = array[i].GetComponent<doorController>();
			if ((bool)component && !component._door && (!component.rotatedForHatch() || type == Type.hatch))
			{
				float magnitude = (component.owner._transform.position - position).magnitude;
				if (!(magnitude > num))
				{
					num = magnitude;
					doorCtrl = component;
				}
			}
		}
		if ((bool)doorCtrl)
		{
			doorCtrl.connect(GetComponent<BuilderPart>());
		}
	}

	public IEnumerator getDoorParent(BuilderPart bp)
	{
		if (!bp || type == Type.gate)
		{
			yield break;
		}
		yield return null;
		GameObject gameObject = base.gameObject;
		if (type == Type.hatch)
		{
			BuilderPart parentBlock = bp.deploy.getParentBlock(bp);
			if ((bool)parentBlock)
			{
				parentBlock.sObj = gameObject;
			}
			yield break;
		}
		Vector3 origin = bp._transform.position + new Vector3(0f, 0.7f, 0f);
		LayerMask layerMask = gameObject.layer;
		gameObject.layer = 2;
		if (Physics.Raycast(origin, Vector3.up, out var hitInfo, 0.3f, 16384))
		{
			GameObject gameObject2 = hitInfo.collider.gameObject;
			if (gameObject2.CompareTag("block"))
			{
				gameObject2.GetComponent<BuilderPart>().sObj = gameObject;
			}
		}
		gameObject.layer = layerMask;
	}
}
