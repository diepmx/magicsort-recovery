using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS
{
	// Token: 0x02000335 RID: 821
	public interface ISelectionAnimationHandler
	{
		// Token: 0x06000F9C RID: 3996
		void OnSelectAsOrigin(Selection selection);

		// Token: 0x06000F9D RID: 3997
		void OnSelectAsTarget(BottleItem targetBottle, Selection selection);

		// Token: 0x06000F9E RID: 3998
		void OnDeselect(Selection selection);

		// Token: 0x06000F9F RID: 3999
		Tween ReverseSelection(Selection selection, BottleItem originBottle, BottleItem targetBottle, SelectionResult selectionResult);

		// Token: 0x06000FA0 RID: 4000
		void ApplySelection(Selection selection);

		// Token: 0x06000FA1 RID: 4001
		void OnSelectionCompleted();
	}
}
