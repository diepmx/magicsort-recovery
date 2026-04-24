namespace Facebook.Unity
{
	internal class SoftKeyboardOpenResult : ResultBase, ISoftKeyboardOpenResult, IResult
	{
		public string Success { get; private set; }

		internal SoftKeyboardOpenResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
