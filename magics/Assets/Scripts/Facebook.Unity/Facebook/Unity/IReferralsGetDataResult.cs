namespace Facebook.Unity
{
	public interface IReferralsGetDataResult : IResult
	{
		string Raw { get; }

		string Payload { get; }
	}
}
