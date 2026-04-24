using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.skyjump
{
	// Token: 0x02000CC7 RID: 3271
	public struct GetStagedSkyJumpTournamentEndTimeResponse : IFlatbufferObject
	{
		// Token: 0x1700159D RID: 5533
		// (get) Token: 0x06007487 RID: 29831 RVA: 0x00024477 File Offset: 0x00022677
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007488 RID: 29832 RVA: 0x0002447A File Offset: 0x0002267A
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007489 RID: 29833 RVA: 0x0002D174 File Offset: 0x0002B374
		public static GetStagedSkyJumpTournamentEndTimeResponse GetRootAsGetStagedSkyJumpTournamentEndTimeResponse(ByteBuffer _bb)
		{
			return default(GetStagedSkyJumpTournamentEndTimeResponse);
		}

		// Token: 0x0600748A RID: 29834 RVA: 0x0002D18C File Offset: 0x0002B38C
		public static GetStagedSkyJumpTournamentEndTimeResponse GetRootAsGetStagedSkyJumpTournamentEndTimeResponse(ByteBuffer _bb, GetStagedSkyJumpTournamentEndTimeResponse obj)
		{
			return default(GetStagedSkyJumpTournamentEndTimeResponse);
		}

		// Token: 0x0600748B RID: 29835 RVA: 0x0002447C File Offset: 0x0002267C
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600748C RID: 29836 RVA: 0x0002D1A4 File Offset: 0x0002B3A4
		public GetStagedSkyJumpTournamentEndTimeResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetStagedSkyJumpTournamentEndTimeResponse);
		}

		// Token: 0x1700159E RID: 5534
		// (get) Token: 0x0600748D RID: 29837 RVA: 0x0002447E File Offset: 0x0002267E
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700159F RID: 5535
		// (get) Token: 0x0600748E RID: 29838 RVA: 0x00024482 File Offset: 0x00022682
		public long TournamentStartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015A0 RID: 5536
		// (get) Token: 0x0600748F RID: 29839 RVA: 0x00024486 File Offset: 0x00022686
		public long CurrentStage
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015A1 RID: 5537
		// (get) Token: 0x06007490 RID: 29840 RVA: 0x0002448A File Offset: 0x0002268A
		public long TournamentEndTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007491 RID: 29841 RVA: 0x0002D1BC File Offset: 0x0002B3BC
		public static Offset<GetStagedSkyJumpTournamentEndTimeResponse> CreateGetStagedSkyJumpTournamentEndTimeResponse(FlatBufferBuilder builder, long tournament_type = 0L, long tournament_start_time = 0L, long current_stage = 0L, long tournament_end_time = 0L)
		{
			return default(Offset<GetStagedSkyJumpTournamentEndTimeResponse>);
		}

		// Token: 0x06007492 RID: 29842 RVA: 0x0002448E File Offset: 0x0002268E
		public static void StartGetStagedSkyJumpTournamentEndTimeResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007493 RID: 29843 RVA: 0x00024490 File Offset: 0x00022690
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x06007494 RID: 29844 RVA: 0x00024492 File Offset: 0x00022692
		public static void AddTournamentStartTime(FlatBufferBuilder builder, long tournamentStartTime)
		{
		}

		// Token: 0x06007495 RID: 29845 RVA: 0x00024494 File Offset: 0x00022694
		public static void AddCurrentStage(FlatBufferBuilder builder, long currentStage)
		{
		}

		// Token: 0x06007496 RID: 29846 RVA: 0x00024496 File Offset: 0x00022696
		public static void AddTournamentEndTime(FlatBufferBuilder builder, long tournamentEndTime)
		{
		}

		// Token: 0x06007497 RID: 29847 RVA: 0x0002D1D4 File Offset: 0x0002B3D4
		public static Offset<GetStagedSkyJumpTournamentEndTimeResponse> EndGetStagedSkyJumpTournamentEndTimeResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetStagedSkyJumpTournamentEndTimeResponse>);
		}

		// Token: 0x04004042 RID: 16450
		private Table __p;
	}
}
