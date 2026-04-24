namespace Polly
{
	public enum FaultType
	{
		ExceptionHandledByThisPolicy = 0,
		UnhandledException = 1,
		ResultHandledByThisPolicy = 2
	}
}
