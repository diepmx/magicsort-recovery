namespace Facebook.Unity
{
	internal class LocaleResult : ResultBase, ILocaleResult, IResult
	{
		public string Locale { get; private set; }

		internal LocaleResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
