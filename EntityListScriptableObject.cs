using UnityEngine;

[CreateAssetMenu(fileName = "NewEntityList", menuName = "ScriptableObjects/EntityList")]
public class EntityListScriptableObject : ScriptableObject
{
	[SerializeField]
	public BuilderPart[] entities;

	public bool blockIfAny;
}
