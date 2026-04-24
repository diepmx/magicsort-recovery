using System;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000311 RID: 785
	public class PlayOnView : MonoBehaviour
	{
		// Token: 0x06000E70 RID: 3696 RVA: 0x00005649 File Offset: 0x00003849
		public void Initialize()
		{
		}

		// Token: 0x06000E71 RID: 3697 RVA: 0x0000564B File Offset: 0x0000384B
		private void OnEnable()
		{
		}

		// Token: 0x06000E72 RID: 3698 RVA: 0x0000564D File Offset: 0x0000384D
		private void OnDisable()
		{
		}

		// Token: 0x040007CA RID: 1994
		[SerializeField]
		private GameObject _freeView;

		// Token: 0x040007CB RID: 1995
		[SerializeField]
		private GameObject _priceView;

		// Token: 0x040007CC RID: 1996
		[SerializeField]
		private TextMeshPro _priceText;
	}
}
