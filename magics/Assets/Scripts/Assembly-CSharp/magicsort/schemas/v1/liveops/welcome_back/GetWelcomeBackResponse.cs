using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.welcome_back
{
	public struct GetWelcomeBackResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string WelcomeBackId => null;

		public int RewardsLength => 0;

		public bool IsClaimed => false;

		public static void ValidateVersion()
		{
		}

		public static GetWelcomeBackResponse GetRootAsGetWelcomeBackResponse(ByteBuffer _bb)
		{
			return default(GetWelcomeBackResponse);
		}

		public static GetWelcomeBackResponse GetRootAsGetWelcomeBackResponse(ByteBuffer _bb, GetWelcomeBackResponse obj)
		{
			return default(GetWelcomeBackResponse);
		}

		public static bool VerifyGetWelcomeBackResponse(ByteBuffer _bb)
		{
			return false;
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public GetWelcomeBackResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetWelcomeBackResponse);
		}

		public ArraySegment<byte>? GetWelcomeBackIdBytes()
		{
			return null;
		}

		public byte[] GetWelcomeBackIdArray()
		{
			return null;
		}

		public ClientRewardModel? Rewards(int j)
		{
			return null;
		}

		public static Offset<GetWelcomeBackResponse> CreateGetWelcomeBackResponse(FlatBufferBuilder builder, StringOffset welcome_back_idOffset = default(StringOffset), VectorOffset rewardsOffset = default(VectorOffset), bool is_claimed = false)
		{
			return default(Offset<GetWelcomeBackResponse>);
		}

		public static void StartGetWelcomeBackResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddWelcomeBackId(FlatBufferBuilder builder, StringOffset welcomeBackIdOffset)
		{
		}

		public static void AddRewards(FlatBufferBuilder builder, VectorOffset rewardsOffset)
		{
		}

		public static VectorOffset CreateRewardsVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		public static void StartRewardsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		public static Offset<GetWelcomeBackResponse> EndGetWelcomeBackResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetWelcomeBackResponse>);
		}

		public static void FinishGetWelcomeBackResponseBuffer(FlatBufferBuilder builder, Offset<GetWelcomeBackResponse> offset)
		{
		}

		public static void FinishSizePrefixedGetWelcomeBackResponseBuffer(FlatBufferBuilder builder, Offset<GetWelcomeBackResponse> offset)
		{
		}
	}
}
