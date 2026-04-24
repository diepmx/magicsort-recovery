using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.jet_pack_v2
{
	// Token: 0x02000CD9 RID: 3289
	public struct JetPackResponseV2 : IFlatbufferObject
	{
		// Token: 0x170015DB RID: 5595
		// (get) Token: 0x06007597 RID: 30103 RVA: 0x00024652 File Offset: 0x00022852
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007598 RID: 30104 RVA: 0x00024655 File Offset: 0x00022855
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007599 RID: 30105 RVA: 0x0002DA14 File Offset: 0x0002BC14
		public static JetPackResponseV2 GetRootAsJetPackResponseV2(ByteBuffer _bb)
		{
			return default(JetPackResponseV2);
		}

		// Token: 0x0600759A RID: 30106 RVA: 0x0002DA2C File Offset: 0x0002BC2C
		public static JetPackResponseV2 GetRootAsJetPackResponseV2(ByteBuffer _bb, JetPackResponseV2 obj)
		{
			return default(JetPackResponseV2);
		}

		// Token: 0x0600759B RID: 30107 RVA: 0x00024657 File Offset: 0x00022857
		public static bool VerifyJetPackResponseV2(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600759C RID: 30108 RVA: 0x0002465A File Offset: 0x0002285A
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600759D RID: 30109 RVA: 0x0002DA44 File Offset: 0x0002BC44
		public JetPackResponseV2 __assign(int _i, ByteBuffer _bb)
		{
			return default(JetPackResponseV2);
		}

		// Token: 0x170015DC RID: 5596
		// (get) Token: 0x0600759E RID: 30110 RVA: 0x0002465C File Offset: 0x0002285C
		public string TournamentID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600759F RID: 30111 RVA: 0x0002DA5C File Offset: 0x0002BC5C
		public ArraySegment<byte>? GetTournamentIDBytes()
		{
			return null;
		}

		// Token: 0x060075A0 RID: 30112 RVA: 0x0002465F File Offset: 0x0002285F
		public byte[] GetTournamentIDArray()
		{
			return null;
		}

		// Token: 0x170015DD RID: 5597
		// (get) Token: 0x060075A1 RID: 30113 RVA: 0x00024662 File Offset: 0x00022862
		public string LeaderboardID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060075A2 RID: 30114 RVA: 0x0002DA74 File Offset: 0x0002BC74
		public ArraySegment<byte>? GetLeaderboardIDBytes()
		{
			return null;
		}

		// Token: 0x060075A3 RID: 30115 RVA: 0x00024665 File Offset: 0x00022865
		public byte[] GetLeaderboardIDArray()
		{
			return null;
		}

		// Token: 0x170015DE RID: 5598
		// (get) Token: 0x060075A4 RID: 30116 RVA: 0x00024668 File Offset: 0x00022868
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060075A5 RID: 30117 RVA: 0x0002DA8C File Offset: 0x0002BC8C
		public StreakLeaderboardPlayer? Players(int j)
		{
			return null;
		}

		// Token: 0x170015DF RID: 5599
		// (get) Token: 0x060075A6 RID: 30118 RVA: 0x0002466C File Offset: 0x0002286C
		public int PlayersLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015E0 RID: 5600
		// (get) Token: 0x060075A7 RID: 30119 RVA: 0x0002466F File Offset: 0x0002286F
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015E1 RID: 5601
		// (get) Token: 0x060075A8 RID: 30120 RVA: 0x00024673 File Offset: 0x00022873
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015E2 RID: 5602
		// (get) Token: 0x060075A9 RID: 30121 RVA: 0x00024677 File Offset: 0x00022877
		public bool HasUsedLimitlessLife
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015E3 RID: 5603
		// (get) Token: 0x060075AA RID: 30122 RVA: 0x0002467A File Offset: 0x0002287A
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015E4 RID: 5604
		// (get) Token: 0x060075AB RID: 30123 RVA: 0x0002467D File Offset: 0x0002287D
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015E5 RID: 5605
		// (get) Token: 0x060075AC RID: 30124 RVA: 0x00024680 File Offset: 0x00022880
		public bool HasCompletedAllStages
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015E6 RID: 5606
		// (get) Token: 0x060075AD RID: 30125 RVA: 0x00024683 File Offset: 0x00022883
		public long UserScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015E7 RID: 5607
		// (get) Token: 0x060075AE RID: 30126 RVA: 0x00024687 File Offset: 0x00022887
		public long CurrentStage
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015E8 RID: 5608
		// (get) Token: 0x060075AF RID: 30127 RVA: 0x0002468B File Offset: 0x0002288B
		public long MaxReachableStageScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015E9 RID: 5609
		// (get) Token: 0x060075B0 RID: 30128 RVA: 0x0002468F File Offset: 0x0002288F
		public long TotalStageCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015EA RID: 5610
		// (get) Token: 0x060075B1 RID: 30129 RVA: 0x00024693 File Offset: 0x00022893
		public long MaxCompetitorCount
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060075B2 RID: 30130 RVA: 0x0002DAA4 File Offset: 0x0002BCA4
		public static Offset<JetPackResponseV2> CreateJetPackResponseV2(FlatBufferBuilder builder, StringOffset tournamentIDOffset = default(StringOffset), StringOffset leaderboardIDOffset = default(StringOffset), long tournamentType = 0L, VectorOffset playersOffset = default(VectorOffset), long startTime = 0L, long finishTime = 0L, bool hasUsedLimitlessLife = false, bool isClaimed = false, bool isFinished = false, bool hasCompletedAllStages = false, long userScore = 0L, long currentStage = 0L, long maxReachableStageScore = 0L, long totalStageCount = 0L, long maxCompetitorCount = 0L)
		{
			return default(Offset<JetPackResponseV2>);
		}

		// Token: 0x060075B3 RID: 30131 RVA: 0x00024697 File Offset: 0x00022897
		public static void StartJetPackResponseV2(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060075B4 RID: 30132 RVA: 0x00024699 File Offset: 0x00022899
		public static void AddTournamentID(FlatBufferBuilder builder, StringOffset tournamentIDOffset)
		{
		}

		// Token: 0x060075B5 RID: 30133 RVA: 0x0002469B File Offset: 0x0002289B
		public static void AddLeaderboardID(FlatBufferBuilder builder, StringOffset leaderboardIDOffset)
		{
		}

		// Token: 0x060075B6 RID: 30134 RVA: 0x0002469D File Offset: 0x0002289D
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x060075B7 RID: 30135 RVA: 0x0002469F File Offset: 0x0002289F
		public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset)
		{
		}

		// Token: 0x060075B8 RID: 30136 RVA: 0x0002DABC File Offset: 0x0002BCBC
		public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075B9 RID: 30137 RVA: 0x0002DAD4 File Offset: 0x0002BCD4
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<StreakLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075BA RID: 30138 RVA: 0x0002DAEC File Offset: 0x0002BCEC
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<StreakLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075BB RID: 30139 RVA: 0x0002DB04 File Offset: 0x0002BD04
		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060075BC RID: 30140 RVA: 0x000246A1 File Offset: 0x000228A1
		public static void StartPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060075BD RID: 30141 RVA: 0x000246A3 File Offset: 0x000228A3
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x060075BE RID: 30142 RVA: 0x000246A5 File Offset: 0x000228A5
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x060075BF RID: 30143 RVA: 0x000246A7 File Offset: 0x000228A7
		public static void AddHasUsedLimitlessLife(FlatBufferBuilder builder, bool hasUsedLimitlessLife)
		{
		}

		// Token: 0x060075C0 RID: 30144 RVA: 0x000246A9 File Offset: 0x000228A9
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x060075C1 RID: 30145 RVA: 0x000246AB File Offset: 0x000228AB
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x060075C2 RID: 30146 RVA: 0x000246AD File Offset: 0x000228AD
		public static void AddHasCompletedAllStages(FlatBufferBuilder builder, bool hasCompletedAllStages)
		{
		}

		// Token: 0x060075C3 RID: 30147 RVA: 0x000246AF File Offset: 0x000228AF
		public static void AddUserScore(FlatBufferBuilder builder, long userScore)
		{
		}

		// Token: 0x060075C4 RID: 30148 RVA: 0x000246B1 File Offset: 0x000228B1
		public static void AddCurrentStage(FlatBufferBuilder builder, long currentStage)
		{
		}

		// Token: 0x060075C5 RID: 30149 RVA: 0x000246B3 File Offset: 0x000228B3
		public static void AddMaxReachableStageScore(FlatBufferBuilder builder, long maxReachableStageScore)
		{
		}

		// Token: 0x060075C6 RID: 30150 RVA: 0x000246B5 File Offset: 0x000228B5
		public static void AddTotalStageCount(FlatBufferBuilder builder, long totalStageCount)
		{
		}

		// Token: 0x060075C7 RID: 30151 RVA: 0x000246B7 File Offset: 0x000228B7
		public static void AddMaxCompetitorCount(FlatBufferBuilder builder, long maxCompetitorCount)
		{
		}

		// Token: 0x060075C8 RID: 30152 RVA: 0x0002DB1C File Offset: 0x0002BD1C
		public static Offset<JetPackResponseV2> EndJetPackResponseV2(FlatBufferBuilder builder)
		{
			return default(Offset<JetPackResponseV2>);
		}

		// Token: 0x060075C9 RID: 30153 RVA: 0x000246B9 File Offset: 0x000228B9
		public static void FinishJetPackResponseV2Buffer(FlatBufferBuilder builder, Offset<JetPackResponseV2> offset)
		{
		}

		// Token: 0x060075CA RID: 30154 RVA: 0x000246BB File Offset: 0x000228BB
		public static void FinishSizePrefixedJetPackResponseV2Buffer(FlatBufferBuilder builder, Offset<JetPackResponseV2> offset)
		{
		}

		// Token: 0x0400404B RID: 16459
		private Table __p;
	}
}
