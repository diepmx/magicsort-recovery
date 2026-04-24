namespace Facebook.Unity
{
	internal class ReferralsGetDataResult : ResultBase, IReferralsGetDataResult, IResult
	{
		public string Raw { get; private set; }

		public string Payload { get; private set; }

		internal ReferralsGetDataResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
