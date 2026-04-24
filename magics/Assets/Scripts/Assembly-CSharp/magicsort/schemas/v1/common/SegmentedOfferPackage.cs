using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	public struct SegmentedOfferPackage : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string IAPProductId => null;

		public long IAPProductDiscountAmount => 0L;

		public int RewardModelsLength => 0;

		public static void ValidateVersion()
		{
		}

		public static SegmentedOfferPackage GetRootAsSegmentedOfferPackage(ByteBuffer _bb)
		{
			return default(SegmentedOfferPackage);
		}

		public static SegmentedOfferPackage GetRootAsSegmentedOfferPackage(ByteBuffer _bb, SegmentedOfferPackage obj)
		{
			return default(SegmentedOfferPackage);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public SegmentedOfferPackage __assign(int _i, ByteBuffer _bb)
		{
			return default(SegmentedOfferPackage);
		}

		public ArraySegment<byte>? GetIAPProductIdBytes()
		{
			return null;
		}

		public byte[] GetIAPProductIdArray()
		{
			return null;
		}

		public ClientRewardModel? RewardModels(int j)
		{
			return null;
		}

		public static Offset<SegmentedOfferPackage> CreateSegmentedOfferPackage(FlatBufferBuilder builder, StringOffset IAPProductIdOffset = default(StringOffset), long IAPProductDiscountAmount = 0L, VectorOffset RewardModelsOffset = default(VectorOffset))
		{
			return default(Offset<SegmentedOfferPackage>);
		}

		public static void StartSegmentedOfferPackage(FlatBufferBuilder builder)
		{
		}

		public static void AddIAPProductId(FlatBufferBuilder builder, StringOffset iAPProductIdOffset)
		{
		}

		public static void AddIAPProductDiscountAmount(FlatBufferBuilder builder, long iAPProductDiscountAmount)
		{
		}

		public static void AddRewardModels(FlatBufferBuilder builder, VectorOffset rewardModelsOffset)
		{
		}

		public static VectorOffset CreateRewardModelsVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		public static void StartRewardModelsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		public static Offset<SegmentedOfferPackage> EndSegmentedOfferPackage(FlatBufferBuilder builder)
		{
			return default(Offset<SegmentedOfferPackage>);
		}
	}
}
