using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.compensation
{
	public struct ClaimCompensationResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string CompensationId => null;

		public static void ValidateVersion()
		{
		}

		public static ClaimCompensationResponse GetRootAsClaimCompensationResponse(ByteBuffer _bb)
		{
			return default(ClaimCompensationResponse);
		}

		public static ClaimCompensationResponse GetRootAsClaimCompensationResponse(ByteBuffer _bb, ClaimCompensationResponse obj)
		{
			return default(ClaimCompensationResponse);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public ClaimCompensationResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(ClaimCompensationResponse);
		}

		public ArraySegment<byte>? GetCompensationIdBytes()
		{
			return null;
		}

		public byte[] GetCompensationIdArray()
		{
			return null;
		}

		public static Offset<ClaimCompensationResponse> CreateClaimCompensationResponse(FlatBufferBuilder builder, StringOffset compensation_idOffset = default(StringOffset))
		{
			return default(Offset<ClaimCompensationResponse>);
		}

		public static void StartClaimCompensationResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddCompensationId(FlatBufferBuilder builder, StringOffset compensationIdOffset)
		{
		}

		public static Offset<ClaimCompensationResponse> EndClaimCompensationResponse(FlatBufferBuilder builder)
		{
			return default(Offset<ClaimCompensationResponse>);
		}
	}
}
