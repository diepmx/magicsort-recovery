using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.streak_leaderboard
{
	// Token: 0x02000CC1 RID: 3265
	public struct GetStreakLeaderboardResponse : IFlatbufferObject
	{
		// Token: 0x17001586 RID: 5510
		// (get) Token: 0x0600742F RID: 29743 RVA: 0x000243CE File Offset: 0x000225CE
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007430 RID: 29744 RVA: 0x000243D1 File Offset: 0x000225D1
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007431 RID: 29745 RVA: 0x0002CF34 File Offset: 0x0002B134
		public static GetStreakLeaderboardResponse GetRootAsGetStreakLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetStreakLeaderboardResponse);
		}

		// Token: 0x06007432 RID: 29746 RVA: 0x0002CF4C File Offset: 0x0002B14C
		public static GetStreakLeaderboardResponse GetRootAsGetStreakLeaderboardResponse(ByteBuffer _bb, GetStreakLeaderboardResponse obj)
		{
			return default(GetStreakLeaderboardResponse);
		}

		// Token: 0x06007433 RID: 29747 RVA: 0x000243D3 File Offset: 0x000225D3
		public static bool VerifyGetStreakLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007434 RID: 29748 RVA: 0x000243D6 File Offset: 0x000225D6
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007435 RID: 29749 RVA: 0x0002CF64 File Offset: 0x0002B164
		public GetStreakLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetStreakLeaderboardResponse);
		}

		// Token: 0x17001587 RID: 5511
		// (get) Token: 0x06007436 RID: 29750 RVA: 0x000243D8 File Offset: 0x000225D8
		public string TournamentID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007437 RID: 29751 RVA: 0x0002CF7C File Offset: 0x0002B17C
		public ArraySegment<byte>? GetTournamentIDBytes()
		{
			return null;
		}

		// Token: 0x06007438 RID: 29752 RVA: 0x000243DB File Offset: 0x000225DB
		public byte[] GetTournamentIDArray()
		{
			return null;
		}

		// Token: 0x06007439 RID: 29753 RVA: 0x0002CF94 File Offset: 0x0002B194
		public StreakLeaderboardPlayer? Players(int j)
		{
			return null;
		}

		// Token: 0x17001588 RID: 5512
		// (get) Token: 0x0600743A RID: 29754 RVA: 0x000243DE File Offset: 0x000225DE
		public int PlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001589 RID: 5513
		// (get) Token: 0x0600743B RID: 29755 RVA: 0x000243E1 File Offset: 0x000225E1
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700158A RID: 5514
		// (get) Token: 0x0600743C RID: 29756 RVA: 0x000243E5 File Offset: 0x000225E5
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700158B RID: 5515
		// (get) Token: 0x0600743D RID: 29757 RVA: 0x000243E9 File Offset: 0x000225E9
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700158C RID: 5516
		// (get) Token: 0x0600743E RID: 29758 RVA: 0x000243EC File Offset: 0x000225EC
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700158D RID: 5517
		// (get) Token: 0x0600743F RID: 29759 RVA: 0x000243EF File Offset: 0x000225EF
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700158E RID: 5518
		// (get) Token: 0x06007440 RID: 29760 RVA: 0x000243F3 File Offset: 0x000225F3
		public long UserScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700158F RID: 5519
		// (get) Token: 0x06007441 RID: 29761 RVA: 0x000243F7 File Offset: 0x000225F7
		public long MaxReachableScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007442 RID: 29762 RVA: 0x0002CFAC File Offset: 0x0002B1AC
		public static Offset<GetStreakLeaderboardResponse> CreateGetStreakLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournamentIDOffset = default(StringOffset), VectorOffset playersOffset = default(VectorOffset), long startTime = 0L, long finishTime = 0L, bool isClaimed = false, bool isFinished = false, long tournamentType = 0L, long userScore = 0L, long maxReachableScore = 0L)
		{
			return default(Offset<GetStreakLeaderboardResponse>);
		}

		// Token: 0x06007443 RID: 29763 RVA: 0x000243FB File Offset: 0x000225FB
		public static void StartGetStreakLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007444 RID: 29764 RVA: 0x000243FD File Offset: 0x000225FD
		public static void AddTournamentID(FlatBufferBuilder builder, StringOffset tournamentIDOffset)
		{
		}

		// Token: 0x06007445 RID: 29765 RVA: 0x000243FF File Offset: 0x000225FF
		public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset)
		{
		}

		// Token: 0x06007446 RID: 29766 RVA: 0x0002CFC4 File Offset: 0x0002B1C4
		public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007447 RID: 29767 RVA: 0x0002CFDC File Offset: 0x0002B1DC
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007448 RID: 29768 RVA: 0x0002CFF4 File Offset: 0x0002B1F4
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<StreakLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007449 RID: 29769 RVA: 0x0002D00C File Offset: 0x0002B20C
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600744A RID: 29770 RVA: 0x00024401 File Offset: 0x00022601
		public static void StartPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600744B RID: 29771 RVA: 0x00024403 File Offset: 0x00022603
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x0600744C RID: 29772 RVA: 0x00024405 File Offset: 0x00022605
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x0600744D RID: 29773 RVA: 0x00024407 File Offset: 0x00022607
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x0600744E RID: 29774 RVA: 0x00024409 File Offset: 0x00022609
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x0600744F RID: 29775 RVA: 0x0002440B File Offset: 0x0002260B
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x06007450 RID: 29776 RVA: 0x0002440D File Offset: 0x0002260D
		public static void AddUserScore(FlatBufferBuilder builder, long userScore)
		{
		}

		// Token: 0x06007451 RID: 29777 RVA: 0x0002440F File Offset: 0x0002260F
		public static void AddMaxReachableScore(FlatBufferBuilder builder, long maxReachableScore)
		{
		}

		// Token: 0x06007452 RID: 29778 RVA: 0x0002D024 File Offset: 0x0002B224
		public static Offset<GetStreakLeaderboardResponse> EndGetStreakLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetStreakLeaderboardResponse>);
		}

		// Token: 0x06007453 RID: 29779 RVA: 0x00024411 File Offset: 0x00022611
		public static void FinishGetStreakLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetStreakLeaderboardResponse> offset)
		{
		}

		// Token: 0x06007454 RID: 29780 RVA: 0x00024413 File Offset: 0x00022613
		public static void FinishSizePrefixedGetStreakLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetStreakLeaderboardResponse> offset)
		{
		}

		// Token: 0x0400403F RID: 16447
		private Table __p;
	}
}
