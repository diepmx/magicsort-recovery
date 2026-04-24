namespace Facebook.Unity
{
	internal class GetTournamentsResult : ResultBase, IGetTournamentsResult, IResult
	{
		public TournamentResult[] Tournaments { get; private set; }

		internal GetTournamentsResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
