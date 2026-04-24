using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.weekly_leaderboard
{
	// Token: 0x02000CB6 RID: 3254
	public struct GetWeeklyLeaderboardResponse : IFlatbufferObject
	{
		// Token: 0x17001568 RID: 5480
		// (get) Token: 0x0600739F RID: 29599 RVA: 0x000242E5 File Offset: 0x000224E5
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073A0 RID: 29600 RVA: 0x000242E8 File Offset: 0x000224E8
		public static void ValidateVersion()
		{
		}

		// Token: 0x060073A1 RID: 29601 RVA: 0x0002CA3C File Offset: 0x0002AC3C
		public static GetWeeklyLeaderboardResponse GetRootAsGetWeeklyLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetWeeklyLeaderboardResponse);
		}

		// Token: 0x060073A2 RID: 29602 RVA: 0x0002CA54 File Offset: 0x0002AC54
		public static GetWeeklyLeaderboardResponse GetRootAsGetWeeklyLeaderboardResponse(ByteBuffer _bb, GetWeeklyLeaderboardResponse obj)
		{
			return default(GetWeeklyLeaderboardResponse);
		}

		// Token: 0x060073A3 RID: 29603 RVA: 0x000242EA File Offset: 0x000224EA
		public static bool VerifyGetWeeklyLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060073A4 RID: 29604 RVA: 0x000242ED File Offset: 0x000224ED
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060073A5 RID: 29605 RVA: 0x0002CA6C File Offset: 0x0002AC6C
		public GetWeeklyLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetWeeklyLeaderboardResponse);
		}

		// Token: 0x17001569 RID: 5481
		// (get) Token: 0x060073A6 RID: 29606 RVA: 0x000242EF File Offset: 0x000224EF
		public string TournamentID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060073A7 RID: 29607 RVA: 0x0002CA84 File Offset: 0x0002AC84
		public ArraySegment<byte>? GetTournamentIDBytes()
		{
			return null;
		}

		// Token: 0x060073A8 RID: 29608 RVA: 0x000242F2 File Offset: 0x000224F2
		public byte[] GetTournamentIDArray()
		{
			return null;
		}

		// Token: 0x060073A9 RID: 29609 RVA: 0x0002CA9C File Offset: 0x0002AC9C
		public WeeklyLeaderboardPlayer? Players(int j)
		{
			return null;
		}

		// Token: 0x1700156A RID: 5482
		// (get) Token: 0x060073AA RID: 29610 RVA: 0x000242F5 File Offset: 0x000224F5
		public int PlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x1700156B RID: 5483
		// (get) Token: 0x060073AB RID: 29611 RVA: 0x000242F8 File Offset: 0x000224F8
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700156C RID: 5484
		// (get) Token: 0x060073AC RID: 29612 RVA: 0x000242FC File Offset: 0x000224FC
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700156D RID: 5485
		// (get) Token: 0x060073AD RID: 29613 RVA: 0x00024300 File Offset: 0x00022500
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700156E RID: 5486
		// (get) Token: 0x060073AE RID: 29614 RVA: 0x00024303 File Offset: 0x00022503
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060073AF RID: 29615 RVA: 0x0002CAB4 File Offset: 0x0002ACB4
		public static Offset<GetWeeklyLeaderboardResponse> CreateGetWeeklyLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournamentIDOffset = default(StringOffset), VectorOffset playersOffset = default(VectorOffset), long startTime = 0L, long finishTime = 0L, bool isClaimed = false, bool isFinished = false)
		{
			return default(Offset<GetWeeklyLeaderboardResponse>);
		}

		// Token: 0x060073B0 RID: 29616 RVA: 0x00024306 File Offset: 0x00022506
		public static void StartGetWeeklyLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060073B1 RID: 29617 RVA: 0x00024308 File Offset: 0x00022508
		public static void AddTournamentID(FlatBufferBuilder builder, StringOffset tournamentIDOffset)
		{
		}

		// Token: 0x060073B2 RID: 29618 RVA: 0x0002430A File Offset: 0x0002250A
		public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset)
		{
		}

		// Token: 0x060073B3 RID: 29619 RVA: 0x0002CACC File Offset: 0x0002ACCC
		public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<WeeklyLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073B4 RID: 29620 RVA: 0x0002CAE4 File Offset: 0x0002ACE4
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<WeeklyLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073B5 RID: 29621 RVA: 0x0002CAFC File Offset: 0x0002ACFC
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<WeeklyLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073B6 RID: 29622 RVA: 0x0002CB14 File Offset: 0x0002AD14
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060073B7 RID: 29623 RVA: 0x0002430C File Offset: 0x0002250C
		public static void StartPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060073B8 RID: 29624 RVA: 0x0002430E File Offset: 0x0002250E
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x060073B9 RID: 29625 RVA: 0x00024310 File Offset: 0x00022510
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x060073BA RID: 29626 RVA: 0x00024312 File Offset: 0x00022512
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x060073BB RID: 29627 RVA: 0x00024314 File Offset: 0x00022514
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x060073BC RID: 29628 RVA: 0x0002CB2C File Offset: 0x0002AD2C
		public static Offset<GetWeeklyLeaderboardResponse> EndGetWeeklyLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetWeeklyLeaderboardResponse>);
		}

		// Token: 0x060073BD RID: 29629 RVA: 0x00024316 File Offset: 0x00022516
		public static void FinishGetWeeklyLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetWeeklyLeaderboardResponse> offset)
		{
		}

		// Token: 0x060073BE RID: 29630 RVA: 0x00024318 File Offset: 0x00022518
		public static void FinishSizePrefixedGetWeeklyLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetWeeklyLeaderboardResponse> offset)
		{
		}

		// Token: 0x04004034 RID: 16436
		private Table __p;
	}
}
