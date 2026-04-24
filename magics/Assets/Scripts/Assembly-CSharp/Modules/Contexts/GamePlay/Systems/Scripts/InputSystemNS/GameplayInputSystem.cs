using System;
using System.Threading.Tasks;
using Modules.Contexts.GamePlay.Board.Common.Scripts;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000332 RID: 818
	public class GameplayInputSystem : IInputSystem, ITouchable
	{
		// Token: 0x06000F78 RID: 3960 RVA: 0x00005974 File Offset: 0x00003B74
		public GameplayInputSystem(BottleCollections bottleCollections, SelectionSystem selectionSystem)
		{
		}

		// Token: 0x06000F79 RID: 3961 RVA: 0x0000597C File Offset: 0x00003B7C
		public void OnTouchDown(Vector2 worldPosition)
		{
		}

		// Token: 0x06000F7A RID: 3962 RVA: 0x0000597E File Offset: 0x00003B7E
		private void OnClickedToUIOnBottleSelection()
		{
		}

		// Token: 0x06000F7B RID: 3963 RVA: 0x00005980 File Offset: 0x00003B80
		private void OnLevelStuck()
		{
		}

		// Token: 0x06000F7C RID: 3964 RVA: 0x00005982 File Offset: 0x00003B82
		public Task<BottleItem> WaitForSelection(InputMode inputMode)
		{
			return null;
		}

		// Token: 0x06000F7D RID: 3965 RVA: 0x00005985 File Offset: 0x00003B85
		public void OnTouchUp(Vector2 worldPosition)
		{
		}

		// Token: 0x06000F7E RID: 3966 RVA: 0x00005987 File Offset: 0x00003B87
		public void OnTouchCancel(Vector2 position)
		{
		}

		// Token: 0x06000F7F RID: 3967 RVA: 0x00005989 File Offset: 0x00003B89
		public void Activate()
		{
		}

		// Token: 0x06000F80 RID: 3968 RVA: 0x0000598B File Offset: 0x00003B8B
		public void Deactivate()
		{
		}

		// Token: 0x06000F81 RID: 3969 RVA: 0x0000598D File Offset: 0x00003B8D
		public void Deinitialize()
		{
		}

		// Token: 0x06000F82 RID: 3970 RVA: 0x0000598F File Offset: 0x00003B8F
		public string GetInputHistory()
		{
			return null;
		}

		// Token: 0x04000880 RID: 2176
		private readonly BottleCollections _bottleCollections;

		// Token: 0x04000881 RID: 2177
		private readonly SelectionSystem _selectionSystem;

		// Token: 0x04000882 RID: 2178
		private bool _isActive;

		// Token: 0x04000883 RID: 2179
		private InputMode _inputMode;

		// Token: 0x04000884 RID: 2180
		private TaskCompletionSource<BottleItem> _bottleSelectionTaskCompletionSource;

		// Token: 0x04000885 RID: 2181
		private GamePlayInputHistory _gamePlayInputHistory;
	}
}
