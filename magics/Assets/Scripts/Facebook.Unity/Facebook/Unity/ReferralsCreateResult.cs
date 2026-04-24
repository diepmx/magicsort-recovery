namespace Facebook.Unity
{
	internal class ReferralsCreateResult : ResultBase, IReferralsCreateResult, IResult
	{
		public string Raw { get; private set; }

		public string ReferralLink { get; private set; }

		internal ReferralsCreateResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
