using System;
using System.Collections.Generic;

namespace Modules.Infrastructure.Common.Scripts.CommandNS
{
	// Token: 0x020002C0 RID: 704
	public static class CommandPool
	{
		// Token: 0x06000CC4 RID: 3268 RVA: 0x00028264 File Offset: 0x00026464
		public static T GetCommand<T>() where T : ICommand, new()
		{
			return default(T);
		}

		// Token: 0x06000CC5 RID: 3269 RVA: 0x00005078 File Offset: 0x00003278
		public static void ReturnCommand(ICommand command)
		{
		}

		// Token: 0x06000CC6 RID: 3270 RVA: 0x0000507A File Offset: 0x0000327A
		private static ICommand CreateCommand<T>() where T : ICommand, new()
		{
			return null;
		}

		// Token: 0x040005FB RID: 1531
		private static Dictionary<Type, List<ICommand>> _cachedCommandsByType;
	}
}
