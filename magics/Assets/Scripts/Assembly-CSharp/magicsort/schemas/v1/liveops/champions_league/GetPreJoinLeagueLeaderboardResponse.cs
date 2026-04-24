using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.liveops.champions_league
{
	public struct GetPreJoinLeagueLeaderboardResponse : IFlatbufferObject
	{
		private Table __p;

		public ByteBuffer ByteBuffer => null;

		public string TournamentId => null;

		public long StartTime => 0L;

		public long FinishTime => 0L;

		public long JoinWindowEndEpoch => 0L;

		public long PreJoinScore => 0L;

		public LeagueStatus State => default(LeagueStatus);

		public long Elo => 0L;

		public static void ValidateVersion()
		{
		}

		public static GetPreJoinLeagueLeaderboardResponse GetRootAsGetPreJoinLeagueLeaderboardResponse(ByteBuffer _bb)
		{
			return default(GetPreJoinLeagueLeaderboardResponse);
		}

		public static GetPreJoinLeagueLeaderboardResponse GetRootAsGetPreJoinLeagueLeaderboardResponse(ByteBuffer _bb, GetPreJoinLeagueLeaderboardResponse obj)
		{
			return default(GetPreJoinLeagueLeaderboardResponse);
		}

		public void __init(int _i, ByteBuffer _bb)
		{
		}

		public GetPreJoinLeagueLeaderboardResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetPreJoinLeagueLeaderboardResponse);
		}

		public ArraySegment<byte>? GetTournamentIdBytes()
		{
			return null;
		}

		public byte[] GetTournamentIdArray()
		{
			return null;
		}

		public static Offset<GetPreJoinLeagueLeaderboardResponse> CreateGetPreJoinLeagueLeaderboardResponse(FlatBufferBuilder builder, StringOffset tournament_idOffset = default(StringOffset), long start_time = 0L, long finish_time = 0L, long join_window_end_epoch = 0L, long pre_join_score = 0L, LeagueStatus state = LeagueStatus.Unknown, long elo = 0L)
		{
			return default(Offset<GetPreJoinLeagueLeaderboardResponse>);
		}

		public static void StartGetPreJoinLeagueLeaderboardResponse(FlatBufferBuilder builder)
		{
		}

		public static void AddTournamentId(FlatBufferBuilder builder, StringOffset tournamentIdOffset)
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

		public static void AddPreJoinScore(FlatBufferBuilder builder, long preJoinScore)
		{
		}

		public static void AddState(FlatBufferBuilder builder, LeagueStatus state)
		{
		}

		public static void AddElo(FlatBufferBuilder builder, long elo)
		{
		}

		public static Offset<GetPreJoinLeagueLeaderboardResponse> EndGetPreJoinLeagueLeaderboardResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetPreJoinLeagueLeaderboardResponse>);
		}
	}
}
