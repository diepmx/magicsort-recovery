using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.magic_streak_leaderboard
{
	// Token: 0x02000CCF RID: 3279
	public struct GetMagicStreakLeaderboardResponse : IFlatbufferObject
	{
		// Token: 0x170015B9 RID: 5561
		// (get) Token: 0x06007503 RID: 29955 RVA: 0x0002454F File Offset: 0x0002274F
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007504 RID: 29956 RVA: 0x00024552 File Offset: 0x00022752
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007505 RID: 29957 RVA: 0x0002D564 File Offset: 0x0002B764
		public static GetMagicStreakLeaderboardResponse GetRootAsGetMagicStreakLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetMagicStreakLeaderboardResponse);
		}

		// Token: 0x06007506 RID: 29958 RVA: 0x0002D57C File Offset: 0x0002B77C
		public static GetMagicStreakLeaderboardResponse GetRootAsGetMagicStreakLeaderboardResponse(ByteBuffer _bb, GetMagicStreakLeaderboardResponse obj)
		{
			return default(GetMagicStreakLeaderboardResponse);
		}

		// Token: 0x06007507 RID: 29959 RVA: 0x00024554 File Offset: 0x00022754
		public static bool VerifyGetMagicStreakLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x06007508 RID: 29960 RVA: 0x00024557 File Offset: 0x00022757
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007509 RID: 29961 RVA: 0x0002D594 File Offset: 0x0002B794
		public GetMagicStreakLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetMagicStreakLeaderboardResponse);
		}

		// Token: 0x170015BA RID: 5562
		// (get) Token: 0x0600750A RID: 29962 RVA: 0x00024559 File Offset: 0x00022759
		public string TournamentID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600750B RID: 29963 RVA: 0x0002D5AC File Offset: 0x0002B7AC
		public ArraySegment<byte>? GetTournamentIDBytes()
		{
			return null;
		}

		// Token: 0x0600750C RID: 29964 RVA: 0x0002455C File Offset: 0x0002275C
		public byte[] GetTournamentIDArray()
		{
			return null;
		}

		// Token: 0x170015BB RID: 5563
		// (get) Token: 0x0600750D RID: 29965 RVA: 0x0002455F File Offset: 0x0002275F
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015BC RID: 5564
		// (get) Token: 0x0600750E RID: 29966 RVA: 0x00024563 File Offset: 0x00022763
		public long StreakCupWins
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600750F RID: 29967 RVA: 0x0002D5C4 File Offset: 0x0002B7C4
		public StreakLeaderboardPlayer? Players(int j)
		{
			return null;
		}

		// Token: 0x170015BD RID: 5565
		// (get) Token: 0x06007510 RID: 29968 RVA: 0x00024567 File Offset: 0x00022767
		public int PlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015BE RID: 5566
		// (get) Token: 0x06007511 RID: 29969 RVA: 0x0002456A File Offset: 0x0002276A
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015BF RID: 5567
		// (get) Token: 0x06007512 RID: 29970 RVA: 0x0002456E File Offset: 0x0002276E
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015C0 RID: 5568
		// (get) Token: 0x06007513 RID: 29971 RVA: 0x00024572 File Offset: 0x00022772
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015C1 RID: 5569
		// (get) Token: 0x06007514 RID: 29972 RVA: 0x00024575 File Offset: 0x00022775
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015C2 RID: 5570
		// (get) Token: 0x06007515 RID: 29973 RVA: 0x00024578 File Offset: 0x00022778
		public long UserScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007516 RID: 29974 RVA: 0x0002D5DC File Offset: 0x0002B7DC
		public static Offset<GetMagicStreakLeaderboardResponse> CreateGetMagicStreakLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournamentIDOffset = default(StringOffset), long tournamentType = 0L, long streakCupWins = 0L, VectorOffset playersOffset = default(VectorOffset), long startTime = 0L, long finishTime = 0L, bool isClaimed = false, bool isFinished = false, long userScore = 0L)
		{
			return default(Offset<GetMagicStreakLeaderboardResponse>);
		}

		// Token: 0x06007517 RID: 29975 RVA: 0x0002457C File Offset: 0x0002277C
		public static void StartGetMagicStreakLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007518 RID: 29976 RVA: 0x0002457E File Offset: 0x0002277E
		public static void AddTournamentID(FlatBufferBuilder builder, StringOffset tournamentIDOffset)
		{
		}

		// Token: 0x06007519 RID: 29977 RVA: 0x00024580 File Offset: 0x00022780
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x0600751A RID: 29978 RVA: 0x00024582 File Offset: 0x00022782
		public static void AddStreakCupWins(FlatBufferBuilder builder, long streakCupWins)
		{
		}

		// Token: 0x0600751B RID: 29979 RVA: 0x00024584 File Offset: 0x00022784
		public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset)
		{
		}

		// Token: 0x0600751C RID: 29980 RVA: 0x0002D5F4 File Offset: 0x0002B7F4
		public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600751D RID: 29981 RVA: 0x0002D60C File Offset: 0x0002B80C
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600751E RID: 29982 RVA: 0x0002D624 File Offset: 0x0002B824
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<StreakLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600751F RID: 29983 RVA: 0x0002D63C File Offset: 0x0002B83C
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007520 RID: 29984 RVA: 0x00024586 File Offset: 0x00022786
		public static void StartPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007521 RID: 29985 RVA: 0x00024588 File Offset: 0x00022788
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x06007522 RID: 29986 RVA: 0x0002458A File Offset: 0x0002278A
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x06007523 RID: 29987 RVA: 0x0002458C File Offset: 0x0002278C
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x06007524 RID: 29988 RVA: 0x0002458E File Offset: 0x0002278E
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x06007525 RID: 29989 RVA: 0x00024590 File Offset: 0x00022790
		public static void AddUserScore(FlatBufferBuilder builder, long userScore)
		{
		}

		// Token: 0x06007526 RID: 29990 RVA: 0x0002D654 File Offset: 0x0002B854
		public static Offset<GetMagicStreakLeaderboardResponse> EndGetMagicStreakLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetMagicStreakLeaderboardResponse>);
		}

		// Token: 0x06007527 RID: 29991 RVA: 0x00024592 File Offset: 0x00022792
		public static void FinishGetMagicStreakLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetMagicStreakLeaderboardResponse> offset)
		{
		}

		// Token: 0x06007528 RID: 29992 RVA: 0x00024594 File Offset: 0x00022794
		public static void FinishSizePrefixedGetMagicStreakLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetMagicStreakLeaderboardResponse> offset)
		{
		}

		// Token: 0x04004046 RID: 16454
		private Table __p;
	}
}
