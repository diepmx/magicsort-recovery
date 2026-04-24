using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.welcome_back
{
	public struct ClaimWelcomeBackResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string WelcomeBackId => null;

		public static void ValidateVersion()
		{
		}

		public static ClaimWelcomeBackResponse GetRootAsClaimWelcomeBackResponse(ByteBuffer _bb)
		{
			return default(ClaimWelcomeBackResponse);
		}

		public static ClaimWelcomeBackResponse GetRootAsClaimWelcomeBackResponse(ByteBuffer _bb, ClaimWelcomeBackResponse obj)
		{
			return default(ClaimWelcomeBackResponse);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public ClaimWelcomeBackResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(ClaimWelcomeBackResponse);
		}

		public ArraySegment<byte>? GetWelcomeBackIdBytes()
		{
			return null;
		}

		public byte[] GetWelcomeBackIdArray()
		{
			return null;
		}

		public static Offset<ClaimWelcomeBackResponse> CreateClaimWelcomeBackResponse(FlatBufferBuilder builder, StringOffset welcome_back_idOffset = default(StringOffset))
		{
			return default(Offset<ClaimWelcomeBackResponse>);
		}

		public static void StartClaimWelcomeBackResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddWelcomeBackId(FlatBufferBuilder builder, StringOffset welcomeBackIdOffset)
		{
		}

		public static Offset<ClaimWelcomeBackResponse> EndClaimWelcomeBackResponse(FlatBufferBuilder builder)
		{
			return default(Offset<ClaimWelcomeBackResponse>);
		}
	}
}
