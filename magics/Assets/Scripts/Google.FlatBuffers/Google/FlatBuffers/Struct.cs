namespace Google.FlatBuffers
{
	public struct Struct
	{
		public int bb_pos { get; private set; }

		public ByteBuffer bb { get; private set; }

		public Struct(int _i, ByteBuffer _bb)
		{
			bb_pos = 0;
			bb = null;
		}
	}
}
