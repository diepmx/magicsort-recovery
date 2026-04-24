using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.lava_leaderboard
{
	// Token: 0x02000CD3 RID: 3283
	public struct LavaTournamentData : IFlatbufferObject
	{
		// Token: 0x170015C8 RID: 5576
		// (get) Token: 0x06007548 RID: 30024 RVA: 0x000245C5 File Offset: 0x000227C5
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007549 RID: 30025 RVA: 0x000245C8 File Offset: 0x000227C8
		public static void ValidateVersion()
		{
		}

		// Token: 0x0600754A RID: 30026 RVA: 0x0002D7A4 File Offset: 0x0002B9A4
		public static LavaTournamentData GetRootAsLavaTournamentData(ByteBuffer _bb)
		{
			return default(LavaTournamentData);
		}

		// Token: 0x0600754B RID: 30027 RVA: 0x0002D7BC File Offset: 0x0002B9BC
		public static LavaTournamentData GetRootAsLavaTournamentData(ByteBuffer _bb, LavaTournamentData obj)
		{
			return default(LavaTournamentData);
		}

		// Token: 0x0600754C RID: 30028 RVA: 0x000245CA File Offset: 0x000227CA
		public static bool VerifyLavaTournamentData(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x0600754D RID: 30029 RVA: 0x000245CD File Offset: 0x000227CD
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x0600754E RID: 30030 RVA: 0x0002D7D4 File Offset: 0x0002B9D4
		public LavaTournamentData __assign(int _i, ByteBuffer _bb)
		{
			return default(LavaTournamentData);
		}

		// Token: 0x170015C9 RID: 5577
		// (get) Token: 0x0600754F RID: 30031 RVA: 0x000245CF File Offset: 0x000227CF
		public string TournamentId
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007550 RID: 30032 RVA: 0x0002D7EC File Offset: 0x0002B9EC
		public ArraySegment<byte>? GetTournamentIdBytes()
		{
			return null;
		}

		// Token: 0x06007551 RID: 30033 RVA: 0x000245D2 File Offset: 0x000227D2
		public byte[] GetTournamentIdArray()
		{
			return null;
		}

		// Token: 0x170015CA RID: 5578
		// (get) Token: 0x06007552 RID: 30034 RVA: 0x000245D5 File Offset: 0x000227D5
		public long TournamentType
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x06007553 RID: 30035 RVA: 0x0002D804 File Offset: 0x0002BA04
		public LavaDummyStepDetail? UserDetailsBySteps(int j)
		{
			return null;
		}

		// Token: 0x170015CB RID: 5579
		// (get) Token: 0x06007554 RID: 30036 RVA: 0x000245D9 File Offset: 0x000227D9
		public int UserDetailsByStepsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06007555 RID: 30037 RVA: 0x0002D81C File Offset: 0x0002BA1C
		public StringKeyValuePair? PlayersImages(int j)
		{
			return null;
		}

		// Token: 0x170015CC RID: 5580
		// (get) Token: 0x06007556 RID: 30038 RVA: 0x000245DC File Offset: 0x000227DC
		public int PlayersImagesLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170015CD RID: 5581
		// (get) Token: 0x06007557 RID: 30039 RVA: 0x000245DF File Offset: 0x000227DF
		public long StartTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015CE RID: 5582
		// (get) Token: 0x06007558 RID: 30040 RVA: 0x000245E3 File Offset: 0x000227E3
		public long FinishTime
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015CF RID: 5583
		// (get) Token: 0x06007559 RID: 30041 RVA: 0x000245E7 File Offset: 0x000227E7
		public bool IsClaimed
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015D0 RID: 5584
		// (get) Token: 0x0600755A RID: 30042 RVA: 0x000245EA File Offset: 0x000227EA
		public bool IsFinished
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170015D1 RID: 5585
		// (get) Token: 0x0600755B RID: 30043 RVA: 0x000245ED File Offset: 0x000227ED
		public long UserScore
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x170015D2 RID: 5586
		// (get) Token: 0x0600755C RID: 30044 RVA: 0x000245F1 File Offset: 0x000227F1
		public long UserMaxStepReached
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x0600755D RID: 30045 RVA: 0x0002D834 File Offset: 0x0002BA34
		public static Offset<LavaTournamentData> CreateLavaTournamentData(FlatBufferBuilder builder, StringOffset tournament_idOffset = default(StringOffset), long tournament_type = 0L, VectorOffset user_details_by_stepsOffset = default(VectorOffset), VectorOffset players_imagesOffset = default(VectorOffset), long start_time = 0L, long finish_time = 0L, bool is_claimed = false, bool is_finished = false, long user_score = 0L, long user_max_step_reached = 0L)
		{
			return default(Offset<LavaTournamentData>);
		}

		// Token: 0x0600755E RID: 30046 RVA: 0x000245F5 File Offset: 0x000227F5
		public static void StartLavaTournamentData(FlatBufferBuilder builder)
		{
		}

		// Token: 0x0600755F RID: 30047 RVA: 0x000245F7 File Offset: 0x000227F7
		public static void AddTournamentId(FlatBufferBuilder builder, StringOffset tournamentIdOffset)
		{
		}

		// Token: 0x06007560 RID: 30048 RVA: 0x000245F9 File Offset: 0x000227F9
		public static void AddTournamentType(FlatBufferBuilder builder, long tournamentType)
		{
		}

		// Token: 0x06007561 RID: 30049 RVA: 0x000245FB File Offset: 0x000227FB
		public static void AddUserDetailsBySteps(FlatBufferBuilder builder, VectorOffset userDetailsByStepsOffset)
		{
		}

		// Token: 0x06007562 RID: 30050 RVA: 0x0002D84C File Offset: 0x0002BA4C
		public static VectorOffset CreateUserDetailsByStepsVector(FlatBufferBuilder builder, Offset<LavaDummyStepDetail>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007563 RID: 30051 RVA: 0x0002D864 File Offset: 0x0002BA64
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, Offset<LavaDummyStepDetail>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007564 RID: 30052 RVA: 0x0002D87C File Offset: 0x0002BA7C
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<LavaDummyStepDetail>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007565 RID: 30053 RVA: 0x0002D894 File Offset: 0x0002BA94
		public static VectorOffset CreateUserDetailsByStepsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007566 RID: 30054 RVA: 0x000245FD File Offset: 0x000227FD
		public static void StartUserDetailsByStepsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007567 RID: 30055 RVA: 0x000245FF File Offset: 0x000227FF
		public static void AddPlayersImages(FlatBufferBuilder builder, VectorOffset playersImagesOffset)
		{
		}

		// Token: 0x06007568 RID: 30056 RVA: 0x0002D8AC File Offset: 0x0002BAAC
		public static VectorOffset CreatePlayersImagesVector(FlatBufferBuilder builder, Offset<StringKeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007569 RID: 30057 RVA: 0x0002D8C4 File Offset: 0x0002BAC4
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, Offset<StringKeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600756A RID: 30058 RVA: 0x0002D8DC File Offset: 0x0002BADC
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<StringKeyValuePair>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600756B RID: 30059 RVA: 0x0002D8F4 File Offset: 0x0002BAF4
		public static VectorOffset CreatePlayersImagesVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600756C RID: 30060 RVA: 0x00024601 File Offset: 0x00022801
		public static void StartPlayersImagesVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600756D RID: 30061 RVA: 0x00024603 File Offset: 0x00022803
		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		// Token: 0x0600756E RID: 30062 RVA: 0x00024605 File Offset: 0x00022805
		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		// Token: 0x0600756F RID: 30063 RVA: 0x00024607 File Offset: 0x00022807
		public static void AddIsClaimed(FlatBufferBuilder builder, bool isClaimed)
		{
		}

		// Token: 0x06007570 RID: 30064 RVA: 0x00024609 File Offset: 0x00022809
		public static void AddIsFinished(FlatBufferBuilder builder, bool isFinished)
		{
		}

		// Token: 0x06007571 RID: 30065 RVA: 0x0002460B File Offset: 0x0002280B
		public static void AddUserScore(FlatBufferBuilder builder, long userScore)
		{
		}

		// Token: 0x06007572 RID: 30066 RVA: 0x0002460D File Offset: 0x0002280D
		public static void AddUserMaxStepReached(FlatBufferBuilder builder, long userMaxStepReached)
		{
		}

		// Token: 0x06007573 RID: 30067 RVA: 0x0002D90C File Offset: 0x0002BB0C
		public static Offset<LavaTournamentData> EndLavaTournamentData(FlatBufferBuilder builder)
		{
			return default(Offset<LavaTournamentData>);
		}

		// Token: 0x06007574 RID: 30068 RVA: 0x0002460F File Offset: 0x0002280F
		public static void FinishLavaTournamentDataBuffer(FlatBufferBuilder builder, Offset<LavaTournamentData> offset)
		{
		}

		// Token: 0x06007575 RID: 30069 RVA: 0x00024611 File Offset: 0x00022811
		public static void FinishSizePrefixedLavaTournamentDataBuffer(FlatBufferBuilder builder, Offset<LavaTournamentData> offset)
		{
		}

		// Token: 0x04004048 RID: 16456
		private Table __p;
	}
}
