namespace Facebook.Unity
{
	internal class ProfileResult : ResultBase, IProfileResult, IResult
	{
		public const string ProfileKey = "profile";

		public Profile CurrentProfile { get; private set; }

		internal ProfileResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
