namespace Facebook.Unity
{
	internal class AbortDialogResult : ResultBase, IDialogResult, IResult
	{
		public bool Success { get; private set; }

		internal AbortDialogResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
