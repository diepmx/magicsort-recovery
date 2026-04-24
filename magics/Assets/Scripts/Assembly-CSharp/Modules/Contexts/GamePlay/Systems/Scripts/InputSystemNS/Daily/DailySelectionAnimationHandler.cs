using System;
using DG.Tweening;
using Modules.Contexts.GamePlay.BoardItemParts.Scripts.Blob;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Bottle;

namespace Modules.Contexts.GamePlay.Systems.Scripts.InputSystemNS.Daily
{
	// Token: 0x0200033A RID: 826
	public class DailySelectionAnimationHandler : ISelectionAnimationHandler
	{
		// Token: 0x17000182 RID: 386
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x00005A9E File Offset: 0x00003C9E
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x00005AA6 File Offset: 0x00003CA6
		public Tween OriginBottleUpTween { get; set; }

		// Token: 0x06000FC8 RID: 4040 RVA: 0x00005AAF File Offset: 0x00003CAF
		public void OnSelectAsOrigin(Selection selection)
		{
		}

		// Token: 0x06000FC9 RID: 4041 RVA: 0x00005AB1 File Offset: 0x00003CB1
		public void OnSelectAsTarget(BottleItem targetBottle, Selection selection)
		{
		}

		// Token: 0x06000FCA RID: 4042 RVA: 0x00005AB3 File Offset: 0x00003CB3
		public void OnDeselect(Selection selection)
		{
		}

		// Token: 0x06000FCB RID: 4043 RVA: 0x00005AB5 File Offset: 0x00003CB5
		public Tween ReverseSelection(Selection selection, BottleItem originBottle, BottleItem targetBottle, SelectionResult selectionResult)
		{
			return null;
		}

		// Token: 0x06000FCC RID: 4044 RVA: 0x00005AB8 File Offset: 0x00003CB8
		public void ApplySelection(Selection selection)
		{
		}

		// Token: 0x06000FCD RID: 4045 RVA: 0x00005ABA File Offset: 0x00003CBA
		public void OnSelectionCompleted()
		{
		}

		// Token: 0x040008CE RID: 2254
		private BlobItemPart _blobItemPart;

		// Token: 0x040008CF RID: 2255
		private BlobItemPart _dividedBlobComponent;
	}
}
