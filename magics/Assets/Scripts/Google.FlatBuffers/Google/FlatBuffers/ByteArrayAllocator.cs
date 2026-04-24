namespace Google.FlatBuffers
{
	public sealed class ByteArrayAllocator : ByteBufferAllocator
	{
		private byte[] _buffer;

		public ByteArrayAllocator(byte[] buffer)
		{
		}

		public override void GrowFront(int newSize)
		{
		}

		private void InitBuffer()
		{
		}
	}
}
