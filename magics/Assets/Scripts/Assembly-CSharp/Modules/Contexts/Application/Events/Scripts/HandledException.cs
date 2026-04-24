using System;

namespace Modules.Contexts.Application.Events.Scripts
{
	// Token: 0x02000BF2 RID: 3058
	public class HandledException : Exception
	{
		// Token: 0x06006B39 RID: 27449 RVA: 0x000229C7 File Offset: 0x00020BC7
		public HandledException(string message, string stackTrace)
		{
		}

		// Token: 0x17001430 RID: 5168
		// (get) Token: 0x06006B3A RID: 27450 RVA: 0x000229CF File Offset: 0x00020BCF
		public override string StackTrace
		{
			get
			{
				return null;
			}
		}

		// Token: 0x04003DB1 RID: 15793
		private readonly string _customStackTrace;
	}
}
