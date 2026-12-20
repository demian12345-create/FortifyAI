namespace RustCopyPasteFormat;

public class InputIO
{
	public Device dev;

	public int id;

	public int slotSwap = -1;

	public InputIO(Device _dev, int _id)
	{
		dev = _dev;
		id = _id;
	}

	public InputIO(Device _dev, int _id, int _slotSwap)
	{
		dev = _dev;
		id = _id;
		slotSwap = _slotSwap;
	}
}
