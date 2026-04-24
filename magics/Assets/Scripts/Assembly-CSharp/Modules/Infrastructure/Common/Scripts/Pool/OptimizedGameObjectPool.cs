using System;
using Modules.Contexts.GamePlay.Board.Common.Scripts;

namespace Modules.Infrastructure.Common.Scripts.Pool
{
	// Token: 0x020002AB RID: 683
	public class OptimizedGameObjectPool : Pool<OptimizedGameObject>
	{
		// Token: 0x06000C2B RID: 3115 RVA: 0x00004E98 File Offset: 0x00003098
		public OptimizedGameObjectPool(IGenerator<OptimizedGameObject> generator, int initialSize) : base(null, 0)
		{
		}
	}
}
