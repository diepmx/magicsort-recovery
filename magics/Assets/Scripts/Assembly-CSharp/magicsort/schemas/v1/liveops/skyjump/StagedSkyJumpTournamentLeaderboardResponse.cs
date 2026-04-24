using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.skyjump
{
	// Token: 0x02000CCB RID: 3275
	public struct StagedSkyJumpTournamentLeaderboardResponse : IFlatbufferObject
	{
		// Token: 0x170015A7 RID: 5543
		// (get) Token: 0x060074B7 RID: 29879 RVA: 0x000244C7 File Offset: 0x000226C7
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074B8 RID: 29880 RVA: 0x000244CA File Offset: 0x000226CA
		public static void ValidateVersion()
		{
		}

		// Token: 0x060074B9 RID: 29881 RVA: 0x0002D324 File Offset: 0x0002B524
		public static StagedSkyJumpTournamentLeaderboardResponse GetRootAsStagedSkyJumpTournamentLeaderboardResponse(ByteBuffer _bb)
		{
			return default(StagedSkyJumpTournamentLeaderboardResponse);
		}

		// Token: 0x060074BA RID: 29882 RVA: 0x0002D33C File Offset: 0x0002B53C
		public static StagedSkyJumpTournamentLeaderboardResponse GetRootAsStagedSkyJumpTournamentLeaderboardResponse(ByteBuffer _bb, StagedSkyJumpTournamentLeaderboardResponse obj)
		{
			return default(StagedSkyJumpTournamentLeaderboardResponse);
		}

		// Token: 0x060074BB RID: 29883 RVA: 0x000244CC File Offset: 0x000226CC
		public static bool VerifyStagedSkyJumpTournamentLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060074BC RID: 29884 RVA: 0x000244CF File Offset: 0x000226CF
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060074BD RID: 29885 RVA: 0x0002D354 File Offset: 0x0002B554
		public StagedSkyJumpTournamentLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(StagedSkyJumpTournamentLeaderboardResponse);
		}

		// Token: 0x170015A8 RID: 5544
		// (get) Token: 0x060074BE RID: 29886 RVA: 0x000244D1 File Offset: 0x000226D1
		public string TournamentId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060074BF RID: 29887 RVA: 0x0002D36C File Offset: 0x0002B56C
		public ArraySegment<byte>? GetTournamentIdBytes()
		{
			return null;
		}

		// Token: 0x060074C0 RID: 29888 RVA: 0x000244D4 File Offset: 0x000226D4
		public byte[] GetTournamentIdArray()
		{
			return null;
		}

		// Token: 0x170015A9 RID: 5545
		// (get) Token: 0x060074C1 RID: 29889 RVA: 0x000244D7 File Offset: 0x000226D7
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060074C2 RID: 29890 RVA: 0x0002D384 File Offset: 0x0002B584
		public SkyJumpStepDetail? UserDetailsBySteps(int j)
		{
			return null;
		}

		// Token: 0x170015AA RID: 5546
		// (get) Token: 0x060074C3 RID: 29891 RVA: 0x000244DB File Offset: 0x000226DB
		public int UserDetailsByStepsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060074C4 RID: 29892 RVA: 0x0002D39C File Offset: 0x0002B59C
		public StringKeyValuePair? PlayersImages(int j)
		{
			return null;
		}

		// Token: 0x170015AB RID: 5547
		// (get) Token: 0x060074C5 RID: 29893 RVA: 0x000244DE File Offset: 0x000226DE
		public int PlayersImagesLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015AC RID: 5548
		// (get) Token: 0x060074C6 RID: 29894 RVA: 0x000244E1 File Offset: 0x000226E1
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015AD RID: 5549
		// (get) Token: 0x060074C7 RID: 29895 RVA: 0x000244E5 File Offset: 0x000226E5
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015AE RID: 5550
		// (get) Token: 0x060074C8 RID: 29896 RVA: 0x000244E9 File Offset: 0x000226E9
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015AF RID: 5551
		// (get) Token: 0x060074C9 RID: 29897 RVA: 0x000244EC File Offset: 0x000226EC
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015B0 RID: 5552
		// (get) Token: 0x060074CA RID: 29898 RVA: 0x000244EF File Offset: 0x000226EF
		public long UserScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015B1 RID: 5553
		// (get) Token: 0x060074CB RID: 29899 RVA: 0x000244F3 File Offset: 0x000226F3
		public long Stage
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015B2 RID: 5554
		// (get) Token: 0x060074CC RID: 29900 RVA: 0x000244F7 File Offset: 0x000226F7
		public long UserMaxStepReached
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x060074CD RID: 29901 RVA: 0x0002D3B4 File Offset: 0x0002B5B4
		public static Offset<StagedSkyJumpTournamentLeaderboardResponse> CreateStagedSkyJumpTournamentLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournament_idOffset = default(StringOffset), long tournament_type = 0L, VectorOffset user_details_by_stepsOffset = default(VectorOffset), VectorOffset players_imagesOffset = default(VectorOffset), long start_time = 0L, long finish_time = 0L, bool is_claimed = false, bool is_finished = false, long user_score = 0L, long stage = 0L, long user_max_step_reached = 0L)
		{
			return default(Offset<StagedSkyJumpTournamentLeaderboardResponse>);
		}

		// Token: 0x060074CE RID: 29902 RVA: 0x000244FB File Offset: 0x000226FB
		public static void StartStagedSkyJumpTournamentLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060074CF RID: 29903 RVA: 0x000244FD File Offset: 0x000226FD
		public static void AddTournamentId(FlatBufferBuilder builder, StringOffset tournamentIdOffset)
		{
		}

		// Token: 0x060074D0 RID: 29904 RVA: 0x000244FF File Offset: 0x000226FF
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x060074D1 RID: 29905 RVA: 0x00024501 File Offset: 0x00022701
		public static void AddUserDetailsBySteps(FlatBufferBuilder builder, VectorOffset userDetailsByStepsOffset)
		{
		}

		// Token: 0x060074D2 RID: 29906 RVA: 0x0002D3CC File Offset: 0x0002B5CC
		public static VectorOffset CreateUserDetailsByStepsVector(FlatBufferBuilder builder, Offset<SkyJumpStepDetail>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074D3 RID: 29907 RVA: 0x0002D3E4 File Offset: 0x0002B5E4
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, Offset<SkyJumpStepDetail>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074D4 RID: 29908 RVA: 0x0002D3FC File Offset: 0x0002B5FC
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<SkyJumpStepDetail>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074D5 RID: 29909 RVA: 0x0002D414 File Offset: 0x0002B614
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074D6 RID: 29910 RVA: 0x00024503 File Offset: 0x00022703
		public static void StartUserDetailsByStepsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060074D7 RID: 29911 RVA: 0x00024505 File Offset: 0x00022705
		public static void AddPlayersImages(FlatBufferBuilder builder, VectorOffset playersImagesOffset)
		{
		}

		// Token: 0x060074D8 RID: 29912 RVA: 0x0002D42C File Offset: 0x0002B62C
		public static VectorOffset CreatePlayersImagesVector(FlatBufferBuilder builder, Offset<StringKeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074D9 RID: 29913 RVA: 0x0002D444 File Offset: 0x0002B644
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, Offset<StringKeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074DA RID: 29914 RVA: 0x0002D45C File Offset: 0x0002B65C
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<StringKeyValuePair>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074DB RID: 29915 RVA: 0x0002D474 File Offset: 0x0002B674
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060074DC RID: 29916 RVA: 0x00024507 File Offset: 0x00022707
		public static void StartPlayersImagesVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060074DD RID: 29917 RVA: 0x00024509 File Offset: 0x00022709
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x060074DE RID: 29918 RVA: 0x0002450B File Offset: 0x0002270B
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x060074DF RID: 29919 RVA: 0x0002450D File Offset: 0x0002270D
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x060074E0 RID: 29920 RVA: 0x0002450F File Offset: 0x0002270F
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x060074E1 RID: 29921 RVA: 0x00024511 File Offset: 0x00022711
		public static void AddUserScore(FlatBufferBuilder builder, long userScore)
		{
		}

		// Token: 0x060074E2 RID: 29922 RVA: 0x00024513 File Offset: 0x00022713
		public static void AddStage(FlatBufferBuilder builder, long stage)
		{
		}

		// Token: 0x060074E3 RID: 29923 RVA: 0x00024515 File Offset: 0x00022715
		public static void AddUserMaxStepReached(FlatBufferBuilder builder, long userMaxStepReached)
		{
		}

		// Token: 0x060074E4 RID: 29924 RVA: 0x0002D48C File Offset: 0x0002B68C
		public static Offset<StagedSkyJumpTournamentLeaderboardResponse> EndStagedSkyJumpTournamentLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<StagedSkyJumpTournamentLeaderboardResponse>);
		}

		// Token: 0x060074E5 RID: 29925 RVA: 0x00024517 File Offset: 0x00022717
		public static void FinishStagedSkyJumpTournamentLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<StagedSkyJumpTournamentLeaderboardResponse> offset)
		{
		}

		// Token: 0x060074E6 RID: 29926 RVA: 0x00024519 File Offset: 0x00022719
		public static void FinishSizePrefixedStagedSkyJumpTournamentLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<StagedSkyJumpTournamentLeaderboardResponse> offset)
		{
		}

		// Token: 0x04004044 RID: 16452
		private Table __p;
	}
}
