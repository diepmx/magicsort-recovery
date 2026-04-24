namespace Facebook.Unity
{
	public interface IReferralsCreateResult : IResult
	{
		string Raw { get; }

		string ReferralLink { get; }
	}
}
