using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.message
{
	// FlatBuffer-generated SocketMessage struct (non-generic)
	// This is separate from Modules.Infrastructure.Network.Socketv2.SocketMessage<T>
	public struct SocketMessage : IFlatbufferObject
	{
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		public static void ValidateVersion()
		{
		}

		public static SocketMessage GetRootAsSocketMessage(ByteBuffer _bb)
		{
			return default(SocketMessage);
		}

		public static SocketMessage GetRootAsSocketMessage(ByteBuffer _bb, SocketMessage obj)
		{
			return default(SocketMessage);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public SocketMessage __assign(int _i, ByteBuffer _bb)
		{
			return default(SocketMessage);
		}

		public static Offset<SocketMessage> CreateSocketMessage(FlatBufferBuilder builder)
		{
			return default(Offset<SocketMessage>);
		}

		public static void StartSocketMessage(FlatBufferBuilder builder)
		{
		}

		public static Offset<SocketMessage> EndSocketMessage(FlatBufferBuilder builder)
		{
			return default(Offset<SocketMessage>);
		}

		private Table __p;
	}
}
