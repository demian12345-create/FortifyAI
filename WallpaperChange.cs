public class WallpaperChange : UndoPart
{
	public BuilderPart bp;

	public int id1;

	public int id2;

	public WallpaperChange(BuilderPart Bp)
	{
		bp = Bp;
		id1 = Bp.block.wallpaper.matId1;
		id2 = Bp.block.wallpaper.matId2;
	}
}
