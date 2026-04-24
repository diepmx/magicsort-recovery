using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.win_streak
{
	// Token: 0x02000CB0 RID: 3248
	public struct GetWinStreakTournamentResponse : IFlatbufferObject
	{
		// Token: 0x1700155D RID: 5469
		// (get) Token: 0x0600735F RID: 29535 RVA: 0x0002427D File Offset: 0x0002247D
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007360 RID: 29536 RVA: 0x00024280 File Offset: 0x00022480
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007361 RID: 29537 RVA: 0x0002C814 File Offset: 0x0002AA14
		public static GetWinStreakTournamentResponse GetRootAsGetWinStreakTournamentResponse(ByteBuffer _bb)
		{
			return default(GetWinStreakTournamentResponse);
		}

		// Token: 0x06007362 RID: 29538 RVA: 0x0002C82C File Offset: 0x0002AA2C
		public static GetWinStreakTournamentResponse GetRootAsGetWinStreakTournamentResponse(ByteBuffer _bb, GetWinStreakTournamentResponse obj)
		{
			return default(GetWinStreakTournamentResponse);
		}

		// Token: 0x06007363 RID: 29539 RVA: 0x00024282 File Offset: 0x00022482
		public static bool VerifyGetWinStreakTournamentResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007364 RID: 29540 RVA: 0x00024285 File Offset: 0x00022485
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007365 RID: 29541 RVA: 0x0002C844 File Offset: 0x0002AA44
		public GetWinStreakTournamentResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetWinStreakTournamentResponse);
		}

		// Token: 0x1700155E RID: 5470
		// (get) Token: 0x06007366 RID: 29542 RVA: 0x00024287 File Offset: 0x00022487
		public string TournamentID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007367 RID: 29543 RVA: 0x0002C85C File Offset: 0x0002AA5C
		public ArraySegment<byte>? GetTournamentIDBytes()
		{
			return null;
		}

		// Token: 0x06007368 RID: 29544 RVA: 0x0002428A File Offset: 0x0002248A
		public byte[] GetTournamentIDArray()
		{
			return null;
		}

		// Token: 0x1700155F RID: 5471
		// (get) Token: 0x06007369 RID: 29545 RVA: 0x0002428D File Offset: 0x0002248D
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001560 RID: 5472
		// (get) Token: 0x0600736A RID: 29546 RVA: 0x00024291 File Offset: 0x00022491
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x17001561 RID: 5473
		// (get) Token: 0x0600736B RID: 29547 RVA: 0x00024295 File Offset: 0x00022495
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600736C RID: 29548 RVA: 0x0002C874 File Offset: 0x0002AA74
		public static Offset<GetWinStreakTournamentResponse> CreateGetWinStreakTournamentResponse(FlatBufferBuilder builder, StringOffset tournamentIDOffset = default(StringOffset), long tournamentType = 0L, long startTime = 0L, long finishTime = 0L)
		{
			return default(Offset<GetWinStreakTournamentResponse>);
		}

		// Token: 0x0600736D RID: 29549 RVA: 0x00024299 File Offset: 0x00022499
		public static void StartGetWinStreakTournamentResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600736E RID: 29550 RVA: 0x0002429B File Offset: 0x0002249B
		public static void AddTournamentID(FlatBufferBuilder builder, StringOffset tournamentIDOffset)
		{
		}

		// Token: 0x0600736F RID: 29551 RVA: 0x0002429D File Offset: 0x0002249D
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x06007370 RID: 29552 RVA: 0x0002429F File Offset: 0x0002249F
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x06007371 RID: 29553 RVA: 0x000242A1 File Offset: 0x000224A1
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x06007372 RID: 29554 RVA: 0x0002C88C File Offset: 0x0002AA8C
		public static Offset<GetWinStreakTournamentResponse> EndGetWinStreakTournamentResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetWinStreakTournamentResponse>);
		}

		// Token: 0x06007373 RID: 29555 RVA: 0x000242A3 File Offset: 0x000224A3
		public static void FinishGetWinStreakTournamentResponseBuffer(FlatBufferBuilder builder, Offset<GetWinStreakTournamentResponse> offset)
		{
		}

		// Token: 0x06007374 RID: 29556 RVA: 0x000242A5 File Offset: 0x000224A5
		public static void FinishSizePrefixedGetWinStreakTournamentResponseBuffer(FlatBufferBuilder builder, Offset<GetWinStreakTournamentResponse> offset)
		{
		}

		// Token: 0x04004031 RID: 16433
		private Table __p;
	}
}
