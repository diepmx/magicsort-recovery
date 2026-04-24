using System;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x02000314 RID: 788
	public class PreStuckBannerView : MonoBehaviour
	{
		// Token: 0x06000E82 RID: 3714 RVA: 0x0000567F File Offset: 0x0000387F
		public void Show()
		{
		}

		// Token: 0x040007DE RID: 2014
		[SerializeField]
		private GameObject _regularBannerGameObject;

		// Token: 0x040007DF RID: 2015
		[SerializeField]
		private GameObject _hardLevelBannerGameObject;

		// Token: 0x040007E0 RID: 2016
		[SerializeField]
		private GameObject _superHardLevelBannerGameObject;
	}
}
