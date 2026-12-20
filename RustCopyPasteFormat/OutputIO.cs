using UnityEngine;

namespace RustCopyPasteFormat;

public class OutputIO
{
	public io io;

	public int slot;

	public int id;

	public int color;

	public Vector3[] points;

	public OutputIO(io _io, int _id, int _slot, int _color, Vector3[] _points)
	{
		io = _io;
		id = _id;
		slot = _slot;
		color = _color;
		points = _points;
	}
}
