using System;
using EasyButtons;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000ACF RID: 2767
	public class ChampionsLeaguePreJoinProgressBarController : MonoBehaviour
	{
		// Token: 0x06005D93 RID: 23955 RVA: 0x0001E712 File Offset: 0x0001C912
		[Button]
		public void SetProgress(float progress, float maxValue)
		{
		}

		// Token: 0x04003678 RID: 13944
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04003679 RID: 13945
		[SerializeField]
		private float _minWidth;

		// Token: 0x0400367A RID: 13946
		[SerializeField]
		private float _maxWidth;

		// Token: 0x0400367B RID: 13947
		[SerializeField]
		private float _minValue;

		// Token: 0x0400367C RID: 13948
		[SerializeField]
		private float _maxValue;

		// Token: 0x0400367D RID: 13949
		[SerializeField]
		private TextMeshPro _progressText;
	}
}
