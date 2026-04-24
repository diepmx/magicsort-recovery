using System;
using DG.Tweening;
using Modules.Infrastructure.UI.Common.Scripts.Touch;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.MiniGame.Scripts.Board
{
	// Token: 0x0200086C RID: 2156
	public class MiniGameTutorialController : MonoBehaviour
	{
		// Token: 0x060045C0 RID: 17856 RVA: 0x00016DBC File Offset: 0x00014FBC
		public void Initialize(MiniGameBoardCell targetCell)
		{
		}

		// Token: 0x060045C1 RID: 17857 RVA: 0x00016DBE File Offset: 0x00014FBE
		public Tween PlayTutorialSequence()
		{
			return null;
		}

		// Token: 0x060045C2 RID: 17858 RVA: 0x00016DC1 File Offset: 0x00014FC1
		private void OnTutorialCellClicked()
		{
		}

		// Token: 0x060045C3 RID: 17859 RVA: 0x00029EBC File Offset: 0x000280BC
		private Vector3 GetDynamicTutorialInfoTextPosition()
		{
			return default(Vector3);
		}

		// Token: 0x060045C4 RID: 17860 RVA: 0x00016DC3 File Offset: 0x00014FC3
		public void Hide()
		{
		}

		// Token: 0x060045C5 RID: 17861 RVA: 0x00016DC5 File Offset: 0x00014FC5
		public void Dispose()
		{
		}

		// Token: 0x040027EA RID: 10218
		[SerializeField]
		private MiniGameAnimationConfig _animationConfig;

		// Token: 0x040027EB RID: 10219
		[SerializeField]
		private SpriteRenderer _arrow;

		// Token: 0x040027EC RID: 10220
		[SerializeField]
		private SpriteRenderer _background;

		// Token: 0x040027ED RID: 10221
		[SerializeField]
		private UITouchBlockerElement _backgroundBlocker;

		// Token: 0x040027EE RID: 10222
		[SerializeField]
		private TextMeshPro _infoText;

		// Token: 0x040027EF RID: 10223
		private MiniGameBoardCell _targetCell;

		// Token: 0x040027F0 RID: 10224
		private int _targetCellDefaultRaycastOrder;

		// Token: 0x040027F1 RID: 10225
		private int _targetCellDefaultSortingOrder;

		// Token: 0x040027F2 RID: 10226
		private Sequence _tutorialSequence;
	}
}
