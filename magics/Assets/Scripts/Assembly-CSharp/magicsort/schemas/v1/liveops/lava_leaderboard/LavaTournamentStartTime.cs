using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.lava_leaderboard
{
	// Token: 0x02000CD5 RID: 3285
	public struct LavaTournamentStartTime : IFlatbufferObject
	{
		// Token: 0x170015D3 RID: 5587
		// (get) Token: 0x06007577 RID: 30071 RVA: 0x00024616 File Offset: 0x00022816
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007578 RID: 30072 RVA: 0x00024619 File Offset: 0x00022819
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007579 RID: 30073 RVA: 0x0002D924 File Offset: 0x0002BB24
		public static LavaTournamentStartTime GetRootAsLavaTournamentStartTime(ByteBuffer _bb)
		{
			return default(LavaTournamentStartTime);
		}

		// Token: 0x0600757A RID: 30074 RVA: 0x0002D93C File Offset: 0x0002BB3C
		public static LavaTournamentStartTime GetRootAsLavaTournamentStartTime(ByteBuffer _bb, LavaTournamentStartTime obj)
		{
			return default(LavaTournamentStartTime);
		}

		// Token: 0x0600757B RID: 30075 RVA: 0x0002461B File Offset: 0x0002281B
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600757C RID: 30076 RVA: 0x0002D954 File Offset: 0x0002BB54
		public LavaTournamentStartTime __assign(int _i, ByteBuffer _bb)
		{
			return default(LavaTournamentStartTime);
		}

		// Token: 0x170015D4 RID: 5588
		// (get) Token: 0x0600757D RID: 30077 RVA: 0x0002461D File Offset: 0x0002281D
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015D5 RID: 5589
		// (get) Token: 0x0600757E RID: 30078 RVA: 0x00024621 File Offset: 0x00022821
		public long TournamentStartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015D6 RID: 5590
		// (get) Token: 0x0600757F RID: 30079 RVA: 0x00024625 File Offset: 0x00022825
		public long TournamentEndTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007580 RID: 30080 RVA: 0x0002D96C File Offset: 0x0002BB6C
		public static Offset<LavaTournamentStartTime> CreateLavaTournamentStartTime(FlatBufferBuilder builder, long tournament_type = 0L, long tournament_start_time = 0L, long tournament_end_time = 0L)
		{
			return default(Offset<LavaTournamentStartTime>);
		}

		// Token: 0x06007581 RID: 30081 RVA: 0x00024629 File Offset: 0x00022829
		public static void StartLavaTournamentStartTime(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007582 RID: 30082 RVA: 0x0002462B File Offset: 0x0002282B
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x06007583 RID: 30083 RVA: 0x0002462D File Offset: 0x0002282D
		public static void AddTournamentStartTime(FlatBufferBuilder builder, long tournamentStartTime)
		{
		}

		// Token: 0x06007584 RID: 30084 RVA: 0x0002462F File Offset: 0x0002282F
		public static void AddTournamentEndTime(FlatBufferBuilder builder, long tournamentEndTime)
		{
		}

		// Token: 0x06007585 RID: 30085 RVA: 0x0002D984 File Offset: 0x0002BB84
		public static Offset<LavaTournamentStartTime> EndLavaTournamentStartTime(FlatBufferBuilder builder)
		{
			return default(Offset<LavaTournamentStartTime>);
		}

		// Token: 0x04004049 RID: 16457
		private Table __p;
	}
}
