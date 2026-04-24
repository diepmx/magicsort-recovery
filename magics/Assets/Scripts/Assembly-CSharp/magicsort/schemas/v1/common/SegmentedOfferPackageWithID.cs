using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D17 RID: 3351
	public struct SegmentedOfferPackageWithID : IFlatbufferObject
	{
		// Token: 0x170016A4 RID: 5796
		// (get) Token: 0x060078E1 RID: 30945 RVA: 0x00024C28 File Offset: 0x00022E28
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078E2 RID: 30946 RVA: 0x00024C2B File Offset: 0x00022E2B
		public static void ValidateVersion()
		{
		}

		// Token: 0x060078E3 RID: 30947 RVA: 0x0002F3C4 File Offset: 0x0002D5C4
		public static SegmentedOfferPackageWithID GetRootAsSegmentedOfferPackageWithID(ByteBuffer _bb)
		{
			return default(SegmentedOfferPackageWithID);
		}

		// Token: 0x060078E4 RID: 30948 RVA: 0x0002F3DC File Offset: 0x0002D5DC
		public static SegmentedOfferPackageWithID GetRootAsSegmentedOfferPackageWithID(ByteBuffer _bb, SegmentedOfferPackageWithID obj)
		{
			return default(SegmentedOfferPackageWithID);
		}

		// Token: 0x060078E5 RID: 30949 RVA: 0x00024C2D File Offset: 0x00022E2D
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060078E6 RID: 30950 RVA: 0x0002F3F4 File Offset: 0x0002D5F4
		public SegmentedOfferPackageWithID __assign(int _i, ByteBuffer _bb)
		{
			return default(SegmentedOfferPackageWithID);
		}

		// Token: 0x170016A5 RID: 5797
		// (get) Token: 0x060078E7 RID: 30951 RVA: 0x00024C2F File Offset: 0x00022E2F
		public long PackageID
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170016A6 RID: 5798
		// (get) Token: 0x060078E8 RID: 30952 RVA: 0x00024C33 File Offset: 0x00022E33
		public string IAPProductId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060078E9 RID: 30953 RVA: 0x0002F40C File Offset: 0x0002D60C
		public ArraySegment<byte>? GetIAPProductIdBytes()
		{
			return null;
		}

		// Token: 0x060078EA RID: 30954 RVA: 0x00024C36 File Offset: 0x00022E36
		public byte[] GetIAPProductIdArray()
		{
			return null;
		}

		// Token: 0x170016A7 RID: 5799
		// (get) Token: 0x060078EB RID: 30955 RVA: 0x00024C39 File Offset: 0x00022E39
		public long IAPProductDiscountAmount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060078EC RID: 30956 RVA: 0x0002F424 File Offset: 0x0002D624
		public ClientRewardModel? RewardModels(int j)
		{
			return null;
		}

		// Token: 0x170016A8 RID: 5800
		// (get) Token: 0x060078ED RID: 30957 RVA: 0x00024C3D File Offset: 0x00022E3D
		public int RewardModelsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060078EE RID: 30958 RVA: 0x0002F43C File Offset: 0x0002D63C
		public static Offset<SegmentedOfferPackageWithID> CreateSegmentedOfferPackageWithID(FlatBufferBuilder builder, long PackageID = 0L, StringOffset IAPProductIdOffset = default(StringOffset), long IAPProductDiscountAmount = 0L, VectorOffset RewardModelsOffset = default(VectorOffset))
		{
			return default(Offset<SegmentedOfferPackageWithID>);
		}

		// Token: 0x060078EF RID: 30959 RVA: 0x00024C40 File Offset: 0x00022E40
		public static void StartSegmentedOfferPackageWithID(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060078F0 RID: 30960 RVA: 0x00024C42 File Offset: 0x00022E42
		public static void AddPackageID(FlatBufferBuilder builder, long packageID)
		{
		}

		// Token: 0x060078F1 RID: 30961 RVA: 0x00024C44 File Offset: 0x00022E44
		public static void AddIAPProductId(FlatBufferBuilder builder, StringOffset iAPProductIdOffset)
		{
		}

		// Token: 0x060078F2 RID: 30962 RVA: 0x00024C46 File Offset: 0x00022E46
		public static void AddIAPProductDiscountAmount(FlatBufferBuilder builder, long iAPProductDiscountAmount)
		{
		}

		// Token: 0x060078F3 RID: 30963 RVA: 0x00024C48 File Offset: 0x00022E48
		public static void AddRewardModels(FlatBufferBuilder builder, VectorOffset rewardModelsOffset)
		{
		}

		// Token: 0x060078F4 RID: 30964 RVA: 0x0002F454 File Offset: 0x0002D654
		public static VectorOffset CreateRewardModelsVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060078F5 RID: 30965 RVA: 0x0002F46C File Offset: 0x0002D66C
		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060078F6 RID: 30966 RVA: 0x0002F484 File Offset: 0x0002D684
		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060078F7 RID: 30967 RVA: 0x0002F49C File Offset: 0x0002D69C
		public static VectorOffset CreateRewardModelsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060078F8 RID: 30968 RVA: 0x00024C4A File Offset: 0x00022E4A
		public static void StartRewardModelsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060078F9 RID: 30969 RVA: 0x0002F4B4 File Offset: 0x0002D6B4
		public static Offset<SegmentedOfferPackageWithID> EndSegmentedOfferPackageWithID(FlatBufferBuilder builder)
		{
			return default(Offset<SegmentedOfferPackageWithID>);
		}

		// Token: 0x04004073 RID: 16499
		private Table __p;
	}
}
