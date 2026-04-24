using System;
using Modules.Contexts.GamePlay.PlayOn.Scripts;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000313 RID: 787
	public class PlayOnWithRewardedView : MonoBehaviour
	{
		// Token: 0x06000E7F RID: 3711 RVA: 0x00005673 File Offset: 0x00003873
		public void UpdateView(int currentProgress, int progressTarget, PlayOnBehaviourType playOnBehaviours)
		{
		}

		// Token: 0x06000E80 RID: 3712 RVA: 0x00005675 File Offset: 0x00003875
		public void UpdateProgressBar(int current, int target, bool instant = false)
		{
		}

		// Token: 0x040007D6 RID: 2006
		[SerializeField]
		private TMP_Text _addText;

		// Token: 0x040007D7 RID: 2007
		[SerializeField]
		private SpriteRenderer _tagRenderer;

		// Token: 0x040007D8 RID: 2008
		[SerializeField]
		private Sprite _extraBottleTagSprite;

		// Token: 0x040007D9 RID: 2009
		[SerializeField]
		private Sprite _tinyBottleTagSprite;

		// Token: 0x040007DA RID: 2010
		[SerializeField]
		private GameObject _progressBarContainer;

		// Token: 0x040007DB RID: 2011
		[SerializeField]
		private SpriteRenderer _fillSpriteRenderer;

		// Token: 0x040007DC RID: 2012
		[SerializeField]
		private float _progressBarFullWidth;

		// Token: 0x040007DD RID: 2013
		[SerializeField]
		private TMP_Text _progressText;
	}
}
