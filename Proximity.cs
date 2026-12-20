using System.Collections.Generic;
using UnityEngine;

public class Proximity : MonoBehaviour
{
	private struct ProximityInfo
	{
		public bool hit;

		public bool connection;

		public Line line;

		public float sqrDist;
	}

	private struct Line
	{
		public Vector3 point0;

		public Vector3 point1;

		public Line(Vector3 point0, Vector3 point1)
		{
			this.point0 = point0;
			this.point1 = point1;
		}

		public Line(Vector3 origin, Vector3 direction, float length)
		{
			point0 = origin;
			point1 = origin + direction * length;
		}

		public Vector3 ClosestPoint(Vector3 pos)
		{
			Vector3 vector = point1 - point0;
			float magnitude = vector.magnitude;
			Vector3 vector2 = vector / magnitude;
			return point0 + Mathf.Clamp(Vector3.Dot(pos - point0, vector2), 0f, magnitude) * vector2;
		}

		public float Distance(Vector3 pos)
		{
			return (pos - ClosestPoint(pos)).magnitude;
		}

		public float SqrDistance(Vector3 pos)
		{
			return (pos - ClosestPoint(pos)).sqrMagnitude;
		}
	}

	public static Proximity inst;

	public LayerMask mask;

	private Vector3 position;

	private Vector3 position2;

	private List<BuilderPart> list = new List<BuilderPart>();

	private float range = 1.16f;

	public void Awake()
	{
		inst = this;
	}

	public bool Check(BuilderPart bp)
	{
		if (!placeOptions.proximityCheck)
		{
			PlaceCheck.proximity = false;
			return true;
		}
		block block2 = bp.block;
		if (!bp.origin)
		{
			position = bp._transform.position;
		}
		else
		{
			position = bp.origin.position;
		}
		list.Clear();
		Collider[] array = Physics.OverlapSphere(position, range, mask, QueryTriggerInteraction.Collide);
		for (int i = 0; i < array.Length; i++)
		{
			block component = array[i].transform.root.GetComponent<block>();
			if ((bool)component && component != block2 && (component.wall || component.found))
			{
				list.Add(component.owner);
			}
		}
		for (int j = 0; j < list.Count; j++)
		{
			block block3 = list[j].block;
			if (!list[j].origin)
			{
				position2 = list[j]._transform.position;
			}
			else
			{
				position2 = list[j].origin.position;
			}
			ProximityInfo proximity = GetProximity(block2, block3);
			ProximityInfo proximity2 = GetProximity(block3, block2);
			ProximityInfo proximityInfo = new ProximityInfo
			{
				hit = (proximity.hit || proximity2.hit),
				connection = (proximity.connection || proximity2.connection)
			};
			if (proximity.sqrDist > proximity2.sqrDist)
			{
				proximityInfo.line = proximity2.line;
				proximityInfo.sqrDist = proximity2.sqrDist;
			}
			else
			{
				proximityInfo.line = proximity.line;
				proximityInfo.sqrDist = proximity.sqrDist;
			}
			if (!proximityInfo.hit)
			{
				continue;
			}
			Vector3 v = proximityInfo.line.point1 - proximityInfo.line.point0;
			float num = Magnitude2D(v);
			if (Mathf.Abs(v.y) <= 0.4966f && num <= 0.4966f)
			{
				if (bp.block.found)
				{
					PlaceCheck.proximity = true;
					return false;
				}
				if (num > 0.1f)
				{
					PlaceCheck.proximity = true;
					return false;
				}
			}
		}
		PlaceCheck.proximity = false;
		return true;
	}

	private ProximityInfo GetProximity(block block1, block block2)
	{
		ProximityInfo result = new ProximityInfo
		{
			hit = false,
			connection = false,
			line = default,
			sqrDist = 1000f
		};
		for (int i = 0; i < block1.sockets.Length; i++)
		{
			if (block1.sockets[i].socketType != socket.Type.construction || block1.sockets[i].partType != socket.Part.wall)
			{
				continue;
			}
			Vector3 point = block1.sockets[i]._transform.position;
			for (int j = 0; j < block2.proximities.Length; j++)
			{
				Line line = new Line(point, block2.proximities[j].position);
				float sqrMagnitude = (line.point1 - line.point0).sqrMagnitude;
				if (Magnitude2D(line.point1 - line.point0) < 0.005f)
				{
					return new ProximityInfo
					{
						connection = true
					};
				}
				if (sqrMagnitude < result.sqrDist)
				{
					result.hit = true;
					result.line = line;
					result.sqrDist = sqrMagnitude;
				}
			}
		}
		return result;
	}

	private float Magnitude2D(Vector3 v)
	{
		return Mathf.Sqrt(v.x * v.x + v.z * v.z);
	}
}
