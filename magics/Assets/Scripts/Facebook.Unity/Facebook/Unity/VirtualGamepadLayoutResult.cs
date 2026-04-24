namespace Facebook.Unity
{
	internal class VirtualGamepadLayoutResult : ResultBase, IVirtualGamepadLayoutResult, IResult
	{
		public string Success { get; private set; }

		internal VirtualGamepadLayoutResult(ResultContainer resultContainer)
			: base(null)
		{
		}
	}
}
