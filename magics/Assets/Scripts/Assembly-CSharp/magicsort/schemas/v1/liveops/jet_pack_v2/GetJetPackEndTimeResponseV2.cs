using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.jet_pack_v2
{
	// Token: 0x02000CD7 RID: 3287
	public struct GetJetPackEndTimeResponseV2 : IFlatbufferObject
	{
		// Token: 0x170015D7 RID: 5591
		// (get) Token: 0x06007587 RID: 30087 RVA: 0x00024634 File Offset: 0x00022834
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007588 RID: 30088 RVA: 0x00024637 File Offset: 0x00022837
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007589 RID: 30089 RVA: 0x0002D99C File Offset: 0x0002BB9C
		public static GetJetPackEndTimeResponseV2 GetRootAsGetJetPackEndTimeResponseV2(ByteBuffer _bb)
		{
			return default(GetJetPackEndTimeResponseV2);
		}

		// Token: 0x0600758A RID: 30090 RVA: 0x0002D9B4 File Offset: 0x0002BBB4
		public static GetJetPackEndTimeResponseV2 GetRootAsGetJetPackEndTimeResponseV2(ByteBuffer _bb, GetJetPackEndTimeResponseV2 obj)
		{
			return default(GetJetPackEndTimeResponseV2);
		}

		// Token: 0x0600758B RID: 30091 RVA: 0x00024639 File Offset: 0x00022839
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600758C RID: 30092 RVA: 0x0002D9CC File Offset: 0x0002BBCC
		public GetJetPackEndTimeResponseV2 __assign(int _i, ByteBuffer _bb)
		{
			return default(GetJetPackEndTimeResponseV2);
		}

		// Token: 0x170015D8 RID: 5592
		// (get) Token: 0x0600758D RID: 30093 RVA: 0x0002463B File Offset: 0x0002283B
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015D9 RID: 5593
		// (get) Token: 0x0600758E RID: 30094 RVA: 0x0002463F File Offset: 0x0002283F
		public long MaxReachableScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015DA RID: 5594
		// (get) Token: 0x0600758F RID: 30095 RVA: 0x00024643 File Offset: 0x00022843
		public long Stage
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007590 RID: 30096 RVA: 0x0002D9E4 File Offset: 0x0002BBE4
		public static Offset<GetJetPackEndTimeResponseV2> CreateGetJetPackEndTimeResponseV2(FlatBufferBuilder builder, long finishTime = 0L, long maxReachableScore = 0L, long stage = 0L)
		{
			return default(Offset<GetJetPackEndTimeResponseV2>);
		}

		// Token: 0x06007591 RID: 30097 RVA: 0x00024647 File Offset: 0x00022847
		public static void StartGetJetPackEndTimeResponseV2(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007592 RID: 30098 RVA: 0x00024649 File Offset: 0x00022849
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x06007593 RID: 30099 RVA: 0x0002464B File Offset: 0x0002284B
		public static void AddMaxReachableScore(FlatBufferBuilder builder, long maxReachableScore)
		{
		}

		// Token: 0x06007594 RID: 30100 RVA: 0x0002464D File Offset: 0x0002284D
		public static void AddStage(FlatBufferBuilder builder, long stage)
		{
		}

		// Token: 0x06007595 RID: 30101 RVA: 0x0002D9FC File Offset: 0x0002BBFC
		public static Offset<GetJetPackEndTimeResponseV2> EndGetJetPackEndTimeResponseV2(FlatBufferBuilder builder)
		{
			return default(Offset<GetJetPackEndTimeResponseV2>);
		}

		// Token: 0x0400404A RID: 16458
		private Table __p;
	}
}
