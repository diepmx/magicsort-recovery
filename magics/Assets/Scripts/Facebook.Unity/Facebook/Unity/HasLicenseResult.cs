namespace Facebook.Unity
{
	internal class HasLicenseResult : ResultBase, IHasLicenseResult, IResult
	{
		public bool HasLicense { get; private set; }

		public HasLicenseResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
