using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.streak_leaderboard
{
	// Token: 0x02000CC3 RID: 3267
	public struct GetStreakRaceTournamentEndTimeResponse : IFlatbufferObject
	{
		// Token: 0x17001590 RID: 5520
		// (get) Token: 0x06007456 RID: 29782 RVA: 0x00024418 File Offset: 0x00022618
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007457 RID: 29783 RVA: 0x0002441B File Offset: 0x0002261B
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007458 RID: 29784 RVA: 0x0002D03C File Offset: 0x0002B23C
		public static GetStreakRaceTournamentEndTimeResponse GetRootAsGetStreakRaceTournamentEndTimeResponse(ByteBuffer _bb)
		{
			return default(GetStreakRaceTournamentEndTimeResponse);
		}

		// Token: 0x06007459 RID: 29785 RVA: 0x0002D054 File Offset: 0x0002B254
		public static GetStreakRaceTournamentEndTimeResponse GetRootAsGetStreakRaceTournamentEndTimeResponse(ByteBuffer _bb, GetStreakRaceTournamentEndTimeResponse obj)
		{
			return default(GetStreakRaceTournamentEndTimeResponse);
		}

		// Token: 0x0600745A RID: 29786 RVA: 0x0002441D File Offset: 0x0002261D
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600745B RID: 29787 RVA: 0x0002D06C File Offset: 0x0002B26C
		public GetStreakRaceTournamentEndTimeResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetStreakRaceTournamentEndTimeResponse);
		}

		// Token: 0x17001591 RID: 5521
		// (get) Token: 0x0600745C RID: 29788 RVA: 0x0002441F File Offset: 0x0002261F
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001592 RID: 5522
		// (get) Token: 0x0600745D RID: 29789 RVA: 0x00024423 File Offset: 0x00022623
		public long MaxReachableScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600745E RID: 29790 RVA: 0x0002D084 File Offset: 0x0002B284
		public static Offset<GetStreakRaceTournamentEndTimeResponse> CreateGetStreakRaceTournamentEndTimeResponse(FlatBufferBuilder builder, long finishTime = 0L, long maxReachableScore = 0L)
		{
			return default(Offset<GetStreakRaceTournamentEndTimeResponse>);
		}

		// Token: 0x0600745F RID: 29791 RVA: 0x00024427 File Offset: 0x00022627
		public static void StartGetStreakRaceTournamentEndTimeResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007460 RID: 29792 RVA: 0x00024429 File Offset: 0x00022629
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x06007461 RID: 29793 RVA: 0x0002442B File Offset: 0x0002262B
		public static void AddMaxReachableScore(FlatBufferBuilder builder, long maxReachableScore)
		{
		}

		// Token: 0x06007462 RID: 29794 RVA: 0x0002D09C File Offset: 0x0002B29C
		public static Offset<GetStreakRaceTournamentEndTimeResponse> EndGetStreakRaceTournamentEndTimeResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetStreakRaceTournamentEndTimeResponse>);
		}

		// Token: 0x04004040 RID: 16448
		private Table __p;
	}
}
