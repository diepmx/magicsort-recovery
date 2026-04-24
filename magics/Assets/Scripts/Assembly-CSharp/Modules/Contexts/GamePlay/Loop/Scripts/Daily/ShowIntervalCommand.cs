using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Daily
{
	// Token: 0x0200038B RID: 907
	public class ShowIntervalCommand : ICommand
	{
		// Token: 0x06001383 RID: 4995 RVA: 0x00006EA8 File Offset: 0x000050A8
		public ShowIntervalCommand(int durationInMs)
		{
		}

		// Token: 0x06001384 RID: 4996 RVA: 0x00006EB0 File Offset: 0x000050B0
		public void Dispose()
		{
		}

		// Token: 0x06001385 RID: 4997 RVA: 0x00006EB2 File Offset: 0x000050B2
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x04000A5C RID: 2652
		private readonly int _durationInMs;
	}
}
