using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.lava_leaderboard
{
	// Token: 0x02000CD1 RID: 3281
	public struct LavaDummyStepDetail : IFlatbufferObject
	{
		// Token: 0x170015C3 RID: 5571
		// (get) Token: 0x0600752A RID: 29994 RVA: 0x00024599 File Offset: 0x00022799
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600752B RID: 29995 RVA: 0x0002459C File Offset: 0x0002279C
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600752C RID: 29996 RVA: 0x0002D66C File Offset: 0x0002B86C
		public static LavaDummyStepDetail GetRootAsLavaDummyStepDetail(ByteBuffer _bb)
		{
			return default(LavaDummyStepDetail);
		}

		// Token: 0x0600752D RID: 29997 RVA: 0x0002D684 File Offset: 0x0002B884
		public static LavaDummyStepDetail GetRootAsLavaDummyStepDetail(ByteBuffer _bb, LavaDummyStepDetail obj)
		{
			return default(LavaDummyStepDetail);
		}

		// Token: 0x0600752E RID: 29998 RVA: 0x0002459E File Offset: 0x0002279E
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600752F RID: 29999 RVA: 0x0002D69C File Offset: 0x0002B89C
		public LavaDummyStepDetail __assign(int _i, ByteBuffer _bb)
		{
			return default(LavaDummyStepDetail);
		}

		// Token: 0x170015C4 RID: 5572
		// (get) Token: 0x06007530 RID: 30000 RVA: 0x000245A0 File Offset: 0x000227A0
		public long StepId
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007531 RID: 30001 RVA: 0x000245A4 File Offset: 0x000227A4
		public string AllUserIds(int j)
		{
			return null;
		}

		// Token: 0x170015C5 RID: 5573
		// (get) Token: 0x06007532 RID: 30002 RVA: 0x000245A7 File Offset: 0x000227A7
		public int AllUserIdsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06007533 RID: 30003 RVA: 0x000245AA File Offset: 0x000227AA
		public string LoserUserIds(int j)
		{
			return null;
		}

		// Token: 0x170015C6 RID: 5574
		// (get) Token: 0x06007534 RID: 30004 RVA: 0x000245AD File Offset: 0x000227AD
		public int LoserUserIdsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015C7 RID: 5575
		// (get) Token: 0x06007535 RID: 30005 RVA: 0x000245B0 File Offset: 0x000227B0
		public long TotalUserCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007536 RID: 30006 RVA: 0x0002D6B4 File Offset: 0x0002B8B4
		public static Offset<LavaDummyStepDetail> CreateLavaDummyStepDetail(FlatBufferBuilder builder, long step_id = 0L, VectorOffset all_user_idsOffset = default(VectorOffset), VectorOffset loser_user_idsOffset = default(VectorOffset), long total_user_count = 0L)
		{
			return default(Offset<LavaDummyStepDetail>);
		}

		// Token: 0x06007537 RID: 30007 RVA: 0x000245B4 File Offset: 0x000227B4
		public static void StartLavaDummyStepDetail(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007538 RID: 30008 RVA: 0x000245B6 File Offset: 0x000227B6
		public static void AddStepId(FlatBufferBuilder builder, long stepId)
		{
		}

		// Token: 0x06007539 RID: 30009 RVA: 0x000245B8 File Offset: 0x000227B8
		public static void AddAllUserIds(FlatBufferBuilder builder, VectorOffset allUserIdsOffset)
		{
		}

		// Token: 0x0600753A RID: 30010 RVA: 0x0002D6CC File Offset: 0x0002B8CC
		public static VectorOffset CreateAllUserIdsVector(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600753B RID: 30011 RVA: 0x0002D6E4 File Offset: 0x0002B8E4
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600753C RID: 30012 RVA: 0x0002D6FC File Offset: 0x0002B8FC
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600753D RID: 30013 RVA: 0x0002D714 File Offset: 0x0002B914
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600753E RID: 30014 RVA: 0x000245BA File Offset: 0x000227BA
		public static void StartAllUserIdsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600753F RID: 30015 RVA: 0x000245BC File Offset: 0x000227BC
		public static void AddLoserUserIds(FlatBufferBuilder builder, VectorOffset loserUserIdsOffset)
		{
		}

		// Token: 0x06007540 RID: 30016 RVA: 0x0002D72C File Offset: 0x0002B92C
		public static VectorOffset CreateLoserUserIdsVector(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007541 RID: 30017 RVA: 0x0002D744 File Offset: 0x0002B944
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007542 RID: 30018 RVA: 0x0002D75C File Offset: 0x0002B95C
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007543 RID: 30019 RVA: 0x0002D774 File Offset: 0x0002B974
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007544 RID: 30020 RVA: 0x000245BE File Offset: 0x000227BE
		public static void StartLoserUserIdsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007545 RID: 30021 RVA: 0x000245C0 File Offset: 0x000227C0
		public static void AddTotalUserCount(FlatBufferBuilder builder, long totalUserCount)
		{
		}

		// Token: 0x06007546 RID: 30022 RVA: 0x0002D78C File Offset: 0x0002B98C
		public static Offset<LavaDummyStepDetail> EndLavaDummyStepDetail(FlatBufferBuilder builder)
		{
			return default(Offset<LavaDummyStepDetail>);
		}

		// Token: 0x04004047 RID: 16455
		private Table __p;
	}
}
