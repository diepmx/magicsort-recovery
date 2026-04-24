using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Infrastructure.Common.Scripts.Pool;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Generation
{
	// Token: 0x02000411 RID: 1041
	public class OptimizedGameObjectFactory : IService, IInitializable, IDisposable
	{
		// Token: 0x0600196D RID: 6509 RVA: 0x00008B7D File Offset: 0x00006D7D
		public void Initialize()
		{
		}

		// Token: 0x0600196E RID: 6510 RVA: 0x00008B7F File Offset: 0x00006D7F
		public OptimizedGameObject GetObject(ITransform parent)
		{
			return null;
		}

		// Token: 0x0600196F RID: 6511 RVA: 0x00008B82 File Offset: 0x00006D82
		private void ReturnObject(OptimizedGameObject obj)
		{
		}

		// Token: 0x06001970 RID: 6512 RVA: 0x00008B84 File Offset: 0x00006D84
		public void Dispose()
		{
		}

		// Token: 0x04000DC1 RID: 3521
		private OptimizedGameObjectPool _optimizedGameObjectPool;

		// Token: 0x04000DC2 RID: 3522
		private BasicGameObject _optimizedGameObjectsParent;
	}
}
