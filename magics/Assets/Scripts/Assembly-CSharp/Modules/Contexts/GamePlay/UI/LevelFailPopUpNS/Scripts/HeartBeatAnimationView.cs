using System;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002FA RID: 762
	public class HeartBeatAnimationView : MonoBehaviour
	{
		// Token: 0x06000DFD RID: 3581 RVA: 0x000054D1 File Offset: 0x000036D1
		[Button]
		public void Play()
		{
		}

		// Token: 0x06000DFE RID: 3582 RVA: 0x000054D3 File Offset: 0x000036D3
		public void OnDestroy()
		{
		}

		// Token: 0x04000706 RID: 1798
		[SerializeField]
		private GameObject _heartImage;

		// Token: 0x04000707 RID: 1799
		[SerializeField]
		private HeartBeatAnimationConfig _heartBeatAnimationConfig;

		// Token: 0x04000708 RID: 1800
		private Sequence _sequence;
	}
}
