using System;
using System.Threading.Tasks;
using Modules.Infrastructure.Common.Scripts.CommandNS;

namespace Modules.Contexts.GamePlay.Loop.Scripts.Regular
{
	// Token: 0x02000365 RID: 869
	public class HomeSceneToGamePlaySceneCommand : ICommand
	{
		// Token: 0x060012C6 RID: 4806 RVA: 0x00006C30 File Offset: 0x00004E30
		public Task ExecuteAsync()
		{
			return null;
		}

		// Token: 0x060012C7 RID: 4807 RVA: 0x00006C33 File Offset: 0x00004E33
		public void Dispose()
		{
		}

		// Token: 0x04000A33 RID: 2611
		private const string _gamePlaySceneName = "GamePlayScene";
	}
}
