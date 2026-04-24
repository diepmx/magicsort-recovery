using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.compensation
{
	// Token: 0x02000CEB RID: 3307
	public struct CompensationResponse : IFlatbufferObject
	{
		// Token: 0x17001613 RID: 5651
		// (get) Token: 0x06007690 RID: 30352 RVA: 0x00024816 File Offset: 0x00022A16
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007691 RID: 30353 RVA: 0x00024819 File Offset: 0x00022A19
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007692 RID: 30354 RVA: 0x0002E134 File Offset: 0x0002C334
		public static CompensationResponse GetRootAsCompensationResponse(ByteBuffer _bb)
		{
			return default(CompensationResponse);
		}

		// Token: 0x06007693 RID: 30355 RVA: 0x0002E14C File Offset: 0x0002C34C
		public static CompensationResponse GetRootAsCompensationResponse(ByteBuffer _bb, CompensationResponse obj)
		{
			return default(CompensationResponse);
		}

		// Token: 0x06007694 RID: 30356 RVA: 0x0002481B File Offset: 0x00022A1B
		public static bool VerifyCompensationResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007695 RID: 30357 RVA: 0x0002481E File Offset: 0x00022A1E
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007696 RID: 30358 RVA: 0x0002E164 File Offset: 0x0002C364
		public CompensationResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(CompensationResponse);
		}

		// Token: 0x17001614 RID: 5652
		// (get) Token: 0x06007697 RID: 30359 RVA: 0x00024820 File Offset: 0x00022A20
		public string CompensationId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007698 RID: 30360 RVA: 0x0002E17C File Offset: 0x0002C37C
		public ArraySegment<byte>? GetCompensationIdBytes()
		{
			return null;
		}

		// Token: 0x06007699 RID: 30361 RVA: 0x00024823 File Offset: 0x00022A23
		public byte[] GetCompensationIdArray()
		{
			return null;
		}

		// Token: 0x0600769A RID: 30362 RVA: 0x0002E194 File Offset: 0x0002C394
		public ClientRewardModel? Rewards(int j)
		{
			return null;
		}

		// Token: 0x17001615 RID: 5653
		// (get) Token: 0x0600769B RID: 30363 RVA: 0x00024826 File Offset: 0x00022A26
		public int RewardsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001616 RID: 5654
		// (get) Token: 0x0600769C RID: 30364 RVA: 0x00024829 File Offset: 0x00022A29
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600769D RID: 30365 RVA: 0x0002E1AC File Offset: 0x0002C3AC
		public static Offset<CompensationResponse> CreateCompensationResponse(FlatBufferBuilder builder, StringOffset compensation_idOffset = default(StringOffset), VectorOffset rewardsOffset = default(VectorOffset), bool is_claimed = false)
		{
			return default(Offset<CompensationResponse>);
		}

		// Token: 0x0600769E RID: 30366 RVA: 0x0002482C File Offset: 0x00022A2C
		public static void StartCompensationResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600769F RID: 30367 RVA: 0x0002482E File Offset: 0x00022A2E
		public static void AddCompensationId(FlatBufferBuilder builder, StringOffset compensationIdOffset)
		{
		}

		// Token: 0x060076A0 RID: 30368 RVA: 0x00024830 File Offset: 0x00022A30
		public static void AddRewards(FlatBufferBuilder builder, VectorOffset rewardsOffset)
		{
		}

		// Token: 0x060076A1 RID: 30369 RVA: 0x0002E1C4 File Offset: 0x0002C3C4
		public static VectorOffset CreateRewardsVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076A2 RID: 30370 RVA: 0x0002E1DC File Offset: 0x0002C3DC
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076A3 RID: 30371 RVA: 0x0002E1F4 File Offset: 0x0002C3F4
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076A4 RID: 30372 RVA: 0x0002E20C File Offset: 0x0002C40C
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060076A5 RID: 30373 RVA: 0x00024832 File Offset: 0x00022A32
		public static void StartRewardsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060076A6 RID: 30374 RVA: 0x00024834 File Offset: 0x00022A34
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x060076A7 RID: 30375 RVA: 0x0002E224 File Offset: 0x0002C424
		public static Offset<CompensationResponse> EndCompensationResponse(FlatBufferBuilder builder)
		{
			return default(Offset<CompensationResponse>);
		}

		// Token: 0x060076A8 RID: 30376 RVA: 0x00024836 File Offset: 0x00022A36
		public static void FinishCompensationResponseBuffer(FlatBufferBuilder builder, Offset<CompensationResponse> offset)
		{
		}

		// Token: 0x060076A9 RID: 30377 RVA: 0x00024838 File Offset: 0x00022A38
		public static void FinishSizePrefixedCompensationResponseBuffer(FlatBufferBuilder builder, Offset<CompensationResponse> offset)
		{
		}

		// Token: 0x04004054 RID: 16468
		private Table __p;
	}
}
