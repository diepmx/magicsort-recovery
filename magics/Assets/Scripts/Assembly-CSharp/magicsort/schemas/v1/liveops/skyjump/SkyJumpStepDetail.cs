using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.skyjump
{
	// Token: 0x02000CC9 RID: 3273
	public struct SkyJumpStepDetail : IFlatbufferObject
	{
		// Token: 0x170015A2 RID: 5538
		// (get) Token: 0x06007499 RID: 29849 RVA: 0x0002449B File Offset: 0x0002269B
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600749A RID: 29850 RVA: 0x0002449E File Offset: 0x0002269E
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600749B RID: 29851 RVA: 0x0002D1EC File Offset: 0x0002B3EC
		public static SkyJumpStepDetail GetRootAsSkyJumpStepDetail(ByteBuffer _bb)
		{
			return default(SkyJumpStepDetail);
		}

		// Token: 0x0600749C RID: 29852 RVA: 0x0002D204 File Offset: 0x0002B404
		public static SkyJumpStepDetail GetRootAsSkyJumpStepDetail(ByteBuffer _bb, SkyJumpStepDetail obj)
		{
			return default(SkyJumpStepDetail);
		}

		// Token: 0x0600749D RID: 29853 RVA: 0x000244A0 File Offset: 0x000226A0
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600749E RID: 29854 RVA: 0x0002D21C File Offset: 0x0002B41C
		public SkyJumpStepDetail __assign(int _i, ByteBuffer _bb)
		{
			return default(SkyJumpStepDetail);
		}

		// Token: 0x170015A3 RID: 5539
		// (get) Token: 0x0600749F RID: 29855 RVA: 0x000244A2 File Offset: 0x000226A2
		public long StepId
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060074A0 RID: 29856 RVA: 0x000244A6 File Offset: 0x000226A6
		public string AllUserIds(int j)
		{
			return null;
		}

		// Token: 0x170015A4 RID: 5540
		// (get) Token: 0x060074A1 RID: 29857 RVA: 0x000244A9 File Offset: 0x000226A9
		public int AllUserIdsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060074A2 RID: 29858 RVA: 0x000244AC File Offset: 0x000226AC
		public string LoserUserIds(int j)
		{
			return null;
		}

		// Token: 0x170015A5 RID: 5541
		// (get) Token: 0x060074A3 RID: 29859 RVA: 0x000244AF File Offset: 0x000226AF
		public int LoserUserIdsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015A6 RID: 5542
		// (get) Token: 0x060074A4 RID: 29860 RVA: 0x000244B2 File Offset: 0x000226B2
		public long TotalUserCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060074A5 RID: 29861 RVA: 0x0002D234 File Offset: 0x0002B434
		public static Offset<SkyJumpStepDetail> CreateSkyJumpStepDetail(FlatBufferBuilder builder, long step_id = 0L, VectorOffset all_user_idsOffset = default(VectorOffset), VectorOffset loser_user_idsOffset = default(VectorOffset), long total_user_count = 0L)
		{
			return default(Offset<SkyJumpStepDetail>);
		}

		// Token: 0x060074A6 RID: 29862 RVA: 0x000244B6 File Offset: 0x000226B6
		public static void StartSkyJumpStepDetail(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060074A7 RID: 29863 RVA: 0x000244B8 File Offset: 0x000226B8
		public static void AddStepId(FlatBufferBuilder builder, long stepId)
		{
		}

		// Token: 0x060074A8 RID: 29864 RVA: 0x000244BA File Offset: 0x000226BA
		public static void AddAllUserIds(FlatBufferBuilder builder, VectorOffset allUserIdsOffset)
		{
		}

		// Token: 0x060074A9 RID: 29865 RVA: 0x0002D24C File Offset: 0x0002B44C
		public static VectorOffset CreateAllUserIdsVector(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074AA RID: 29866 RVA: 0x0002D264 File Offset: 0x0002B464
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074AB RID: 29867 RVA: 0x0002D27C File Offset: 0x0002B47C
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074AC RID: 29868 RVA: 0x0002D294 File Offset: 0x0002B494
		public static VectorOffset CreateAllUserIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074AD RID: 29869 RVA: 0x000244BC File Offset: 0x000226BC
		public static void StartAllUserIdsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060074AE RID: 29870 RVA: 0x000244BE File Offset: 0x000226BE
		public static void AddLoserUserIds(FlatBufferBuilder builder, VectorOffset loserUserIdsOffset)
		{
		}

		// Token: 0x060074AF RID: 29871 RVA: 0x0002D2AC File Offset: 0x0002B4AC
		public static VectorOffset CreateLoserUserIdsVector(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074B0 RID: 29872 RVA: 0x0002D2C4 File Offset: 0x0002B4C4
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, StringOffset[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074B1 RID: 29873 RVA: 0x0002D2DC File Offset: 0x0002B4DC
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, ArraySegment<StringOffset> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074B2 RID: 29874 RVA: 0x0002D2F4 File Offset: 0x0002B4F4
		public static VectorOffset CreateLoserUserIdsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074B3 RID: 29875 RVA: 0x000244C0 File Offset: 0x000226C0
		public static void StartLoserUserIdsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060074B4 RID: 29876 RVA: 0x000244C2 File Offset: 0x000226C2
		public static void AddTotalUserCount(FlatBufferBuilder builder, long totalUserCount)
		{
		}

		// Token: 0x060074B5 RID: 29877 RVA: 0x0002D30C File Offset: 0x0002B50C
		public static Offset<SkyJumpStepDetail> EndSkyJumpStepDetail(FlatBufferBuilder builder)
		{
			return default(Offset<SkyJumpStepDetail>);
		}

		// Token: 0x04004043 RID: 16451
		private Table __p;
	}
}
