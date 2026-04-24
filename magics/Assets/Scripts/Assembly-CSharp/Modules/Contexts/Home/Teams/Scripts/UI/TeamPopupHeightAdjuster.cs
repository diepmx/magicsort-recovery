using System;
using EasyButtons;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x0200057F RID: 1407
	public class TeamPopupHeightAdjuster : MonoBehaviour
	{
		// Token: 0x06002A80 RID: 10880 RVA: 0x0000E332 File Offset: 0x0000C532
		[Button]
		public void SetHeight(float height)
		{
		}

		// Token: 0x04001731 RID: 5937
		[SerializeField]
		private SpriteRenderer[] _adjustSpriteRenderers;

		// Token: 0x04001732 RID: 5938
		[SerializeField]
		private RectTransform[] _adjustRects;
	}
}
