using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.champions_league
{
	public struct GetChampionsLeagueLeaderboardResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string TournamentId => null;

		public string LeaderboardId => null;

		public int PlayersLength => 0;

		public long StartTime => 0L;

		public long FinishTime => 0L;

		public long JoinWindowEndEpoch => 0L;

		public int EloPromotedUserCountMapLength => 0;

		public int EloDemotedUserCountMapLength => 0;

		public long Capacity => 0L;

		public long Elo => 0L;

		public LeagueStatus State => default(LeagueStatus);

		public static void ValidateVersion()
		{
		}

		public static GetChampionsLeagueLeaderboardResponse GetRootAsGetChampionsLeagueLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetChampionsLeagueLeaderboardResponse);
		}

		public static GetChampionsLeagueLeaderboardResponse GetRootAsGetChampionsLeagueLeaderboardResponse(ByteBuffer _bb, GetChampionsLeagueLeaderboardResponse obj)
		{
			return default(GetChampionsLeagueLeaderboardResponse);
		}

		public static bool VerifyGetChampionsLeagueLeaderboardResponse(ByteBuffer _bb)
		{
			return false;
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public GetChampionsLeagueLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetChampionsLeagueLeaderboardResponse);
		}

		public ArraySegment<byte>? GetTournamentIdBytes()
		{
			return null;
		}

		public byte[] GetTournamentIdArray()
		{
			return null;
		}

		public ArraySegment<byte>? GetLeaderboardIdBytes()
		{
			return null;
		}

		public byte[] GetLeaderboardIdArray()
		{
			return null;
		}

		public ChampionsLeagueLeaderboardPlayer? Players(int j)
		{
			return null;
		}

		public Int64KeyValuePair? EloPromotedUserCountMap(int j)
		{
			return null;
		}

		public Int64KeyValuePair? EloDemotedUserCountMap(int j)
		{
			return null;
		}

		public static Offset<GetChampionsLeagueLeaderboardResponse> CreateGetChampionsLeagueLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournament_idOffset = default(StringOffset), StringOffset leaderboard_idOffset = default(StringOffset), VectorOffset playersOffset = default(VectorOffset), long start_time = 0L, long finish_time = 0L, long join_window_end_epoch = 0L, VectorOffset elo_promoted_user_count_mapOffset = default(VectorOffset), VectorOffset elo_demoted_user_count_mapOffset = default(VectorOffset), long capacity = 0L, long elo = 0L, LeagueStatus state = LeagueStatus.Unknown)
		{
			return default(Offset<GetChampionsLeagueLeaderboardResponse>);
		}

		public static void StartGetChampionsLeagueLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddTournamentId(FlatBufferBuilder builder, StringOffset tournamentIdOffset)
		{
		}

		public static void AddLeaderboardId(FlatBufferBuilder builder, StringOffset leaderboardIdOffset)
		{
		}

		public static void AddPlayers(FlatBufferBuilder builder, VectorOffset playersOffset)
		{
		}

		public static VectorOffset CreatePlayersVector(FlatBufferBuilder builder, Offset<ChampionsLeagueLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, Offset<ChampionsLeagueLeaderboardPlayer>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ChampionsLeagueLeaderboardPlayer>> data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreatePlayersVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		public static void StartPlayersVector(FlatBufferBuilder builder, int numElems)
		{
		}

		public static void AddStartTime(FlatBufferBuilder builder, long startTime)
		{
		}

		public static void AddFinishTime(FlatBufferBuilder builder, long finishTime)
		{
		}

		public static void AddJoinWindowEndEpoch(FlatBufferBuilder builder, long joinWindowEndEpoch)
		{
		}

		public static void AddEloPromotedUserCountMap(FlatBufferBuilder builder, VectorOffset eloPromotedUserCountMapOffset)
		{
		}

		public static VectorOffset CreateEloPromotedUserCountMapVector(FlatBufferBuilder builder, Offset<Int64KeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloPromotedUserCountMapVectorBlock(FlatBufferBuilder builder, Offset<Int64KeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloPromotedUserCountMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Int64KeyValuePair>> data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloPromotedUserCountMapVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		public static void StartEloPromotedUserCountMapVector(FlatBufferBuilder builder, int numElems)
		{
		}

		public static void AddEloDemotedUserCountMap(FlatBufferBuilder builder, VectorOffset eloDemotedUserCountMapOffset)
		{
		}

		public static VectorOffset CreateEloDemotedUserCountMapVector(FlatBufferBuilder builder, Offset<Int64KeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloDemotedUserCountMapVectorBlock(FlatBufferBuilder builder, Offset<Int64KeyValuePair>[] data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloDemotedUserCountMapVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Int64KeyValuePair>> data)
		{
			return default(VectorOffset);
		}

		public static VectorOffset CreateEloDemotedUserCountMapVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		public static void StartEloDemotedUserCountMapVector(FlatBufferBuilder builder, int numElems)
		{
		}

		public static void AddCapacity(FlatBufferBuilder builder, long capacity)
		{
		}

		public static void AddElo(FlatBufferBuilder builder, long elo)
		{
		}

		public static void AddState(FlatBufferBuilder builder, LeagueStatus state)
		{
		}

		public static Offset<GetChampionsLeagueLeaderboardResponse> EndGetChampionsLeagueLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetChampionsLeagueLeaderboardResponse>);
		}

		public static void FinishGetChampionsLeagueLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetChampionsLeagueLeaderboardResponse> offset)
		{
		}

		public static void FinishSizePrefixedGetChampionsLeagueLeaderboardResponseBuffer(FlatBufferBuilder builder, Offset<GetChampionsLeagueLeaderboardResponse> offset)
		{
		}
	}
}
