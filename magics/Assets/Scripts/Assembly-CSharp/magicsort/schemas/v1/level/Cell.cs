using Google.FlatBuffers;

namespace magicsort.schemas.v1.level
{
	public struct Cell : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public Position? LP => null;

		public BoardItemModel? BIM => null;

		public CellBoardItemModel? CBIM => null;

		public static void ValidateVersion()
		{
		}

		public static Cell GetRootAsCell(ByteBuffer _bb)
		{
			return default(Cell);
		}

		public static Cell GetRootAsCell(ByteBuffer _bb, Cell obj)
		{
			return default(Cell);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public Cell __assign(int _i, ByteBuffer _bb)
		{
			return default(Cell);
		}

		public static void StartCell(FlatBufferBuilder builder)
		{
		}

		public static void AddLP(FlatBufferBuilder builder, Offset<Position> lPOffset)
		{
		}

		public static void AddBIM(FlatBufferBuilder builder, Offset<BoardItemModel> bIMOffset)
		{
		}

		public static void AddCBIM(FlatBufferBuilder builder, Offset<CellBoardItemModel> cBIMOffset)
		{
		}

		public static Offset<Cell> EndCell(FlatBufferBuilder builder)
		{
			return default(Offset<Cell>);
		}
	}
}
