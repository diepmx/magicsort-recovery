using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.common
{
	// Token: 0x02000D0F RID: 3343
	public struct ClientRewardModel : IFlatbufferObject
	{
		// Token: 0x17001680 RID: 5760
		// (get) Token: 0x06007857 RID: 30807 RVA: 0x00024B20 File Offset: 0x00022D20
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007858 RID: 30808 RVA: 0x00024B23 File Offset: 0x00022D23
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007859 RID: 30809 RVA: 0x0002EFEC File Offset: 0x0002D1EC
		public static ClientRewardModel GetRootAsClientRewardModel(ByteBuffer _bb)
		{
			return default(ClientRewardModel);
		}

		// Token: 0x0600785A RID: 30810 RVA: 0x0002F004 File Offset: 0x0002D204
		public static ClientRewardModel GetRootAsClientRewardModel(ByteBuffer _bb, ClientRewardModel obj)
		{
			return default(ClientRewardModel);
		}

		// Token: 0x0600785B RID: 30811 RVA: 0x00024B25 File Offset: 0x00022D25
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600785C RID: 30812 RVA: 0x0002F01C File Offset: 0x0002D21C
		public ClientRewardModel __assign(int _i, ByteBuffer _bb)
		{
			return default(ClientRewardModel);
		}

		// Token: 0x17001681 RID: 5761
		// (get) Token: 0x0600785D RID: 30813 RVA: 0x00024B27 File Offset: 0x00022D27
		public long CurrencyType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001682 RID: 5762
		// (get) Token: 0x0600785E RID: 30814 RVA: 0x00024B2B File Offset: 0x00022D2B
		public long Amount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001683 RID: 5763
		// (get) Token: 0x0600785F RID: 30815 RVA: 0x00024B2F File Offset: 0x00022D2F
		public string TimeSpan
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007860 RID: 30816 RVA: 0x0002F034 File Offset: 0x0002D234
		public ArraySegment<byte>? GetTimeSpanBytes()
		{
			return null;
		}

		// Token: 0x06007861 RID: 30817 RVA: 0x00024B32 File Offset: 0x00022D32
		public byte[] GetTimeSpanArray()
		{
			return null;
		}

		// Token: 0x17001684 RID: 5764
		// (get) Token: 0x06007862 RID: 30818 RVA: 0x00024B35 File Offset: 0x00022D35
		public long ChestType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007863 RID: 30819 RVA: 0x0002F04C File Offset: 0x0002D24C
		public ClientRewardModel? SegmentedOfferPackage(int j)
		{
			return null;
		}

		// Token: 0x17001685 RID: 5765
		// (get) Token: 0x06007864 RID: 30820 RVA: 0x00024B39 File Offset: 0x00022D39
		public int SegmentedOfferPackageLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06007865 RID: 30821 RVA: 0x0002F064 File Offset: 0x0002D264
		public static Offset<ClientRewardModel> CreateClientRewardModel(FlatBufferBuilder builder, long CurrencyType = 0L, long Amount = 0L, StringOffset TimeSpanOffset = default(StringOffset), long ChestType = 0L, VectorOffset SegmentedOfferPackageOffset = default(VectorOffset))
		{
			return default(Offset<ClientRewardModel>);
		}

		// Token: 0x06007866 RID: 30822 RVA: 0x00024B3C File Offset: 0x00022D3C
		public static void StartClientRewardModel(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007867 RID: 30823 RVA: 0x00024B3E File Offset: 0x00022D3E
		public static void AddCurrencyType(FlatBufferBuilder builder, long currencyType)
		{
		}

		// Token: 0x06007868 RID: 30824 RVA: 0x00024B40 File Offset: 0x00022D40
		public static void AddAmount(FlatBufferBuilder builder, long amount)
		{
		}

		// Token: 0x06007869 RID: 30825 RVA: 0x00024B42 File Offset: 0x00022D42
		public static void AddTimeSpan(FlatBufferBuilder builder, StringOffset timeSpanOffset)
		{
		}

		// Token: 0x0600786A RID: 30826 RVA: 0x00024B44 File Offset: 0x00022D44
		public static void AddChestType(FlatBufferBuilder builder, long chestType)
		{
		}

		// Token: 0x0600786B RID: 30827 RVA: 0x00024B46 File Offset: 0x00022D46
		public static void AddSegmentedOfferPackage(FlatBufferBuilder builder, VectorOffset segmentedOfferPackageOffset)
		{
		}

		// Token: 0x0600786C RID: 30828 RVA: 0x0002F07C File Offset: 0x0002D27C
		public static VectorOffset CreateSegmentedOfferPackageVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600786D RID: 30829 RVA: 0x0002F094 File Offset: 0x0002D294
		public static VectorOffset CreateSegmentedOfferPackageVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600786E RID: 30830 RVA: 0x0002F0AC File Offset: 0x0002D2AC
		public static VectorOffset CreateSegmentedOfferPackageVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600786F RID: 30831 RVA: 0x0002F0C4 File Offset: 0x0002D2C4
		public static VectorOffset CreateSegmentedOfferPackageVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007870 RID: 30832 RVA: 0x00024B48 File Offset: 0x00022D48
		public static void StartSegmentedOfferPackageVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007871 RID: 30833 RVA: 0x0002F0DC File Offset: 0x0002D2DC
		public static Offset<ClientRewardModel> EndClientRewardModel(FlatBufferBuilder builder)
		{
			return default(Offset<ClientRewardModel>);
		}

		// Token: 0x0400406F RID: 16495
		private Table __p;
	}
}
