using System;
using System.Collections.Generic;
using DG.Tweening;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.WheelOfFortune.Scripts.UI
{
	// Token: 0x020004AC RID: 1196
	public class WheelOfFortuneHeaderLightsController : MonoBehaviour
	{
		// Token: 0x06002229 RID: 8745 RVA: 0x0000B9DE File Offset: 0x00009BDE
		public void Initialize()
		{
		}

		// Token: 0x0600222A RID: 8746 RVA: 0x0000B9E0 File Offset: 0x00009BE0
		private void CloseAllLights()
		{
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x0000B9E2 File Offset: 0x00009BE2
		[Button]
		public Sequence PlayLightAnimation()
		{
			return null;
		}

		// Token: 0x0600222C RID: 8748 RVA: 0x0000B9E5 File Offset: 0x00009BE5
		private void Reset()
		{
		}

		// Token: 0x0400121C RID: 4636
		[SerializeField]
		private List<WheelOfFortuneHeaderLight> _headerLightsBatch1;

		// Token: 0x0400121D RID: 4637
		[SerializeField]
		private List<WheelOfFortuneHeaderLight> _headerLightsBatch2;

		// Token: 0x0400121E RID: 4638
		[SerializeField]
		private float _lightWaitInterval;

		// Token: 0x0400121F RID: 4639
		[SerializeField]
		private float _lightCircleInterval;

		// Token: 0x04001220 RID: 4640
		[SerializeField]
		private int _lightCycleCount;

		// Token: 0x04001221 RID: 4641
		private List<List<WheelOfFortuneHeaderLight>> _headerLightsBatches;

		// Token: 0x04001222 RID: 4642
		[SerializeField]
		private List<WheelOfFortuneHeaderLight> _allLights;

		// Token: 0x04001223 RID: 4643
		private int _batchIndex;
	}
}
