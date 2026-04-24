using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AAF RID: 2735
	public class ChampionsLeagueAreYouSureView : MonoBehaviour
	{
		// Token: 0x06005CDB RID: 23771 RVA: 0x0001E447 File Offset: 0x0001C647
		public void SetLeagueCupSprite(int eloIndex)
		{
		}

		// Token: 0x06005CDC RID: 23772 RVA: 0x0001E449 File Offset: 0x0001C649
		public void PlayAnimation()
		{
		}

		// Token: 0x040035FC RID: 13820
		[SerializeField]
		private List<Sprite> _leagueCups;

		// Token: 0x040035FD RID: 13821
		[SerializeField]
		private SpriteRenderer _cupRenderer;

		// Token: 0x040035FE RID: 13822
		[SerializeField]
		private Animation _areYouSureAnimation;

		// Token: 0x040035FF RID: 13823
		[SerializeField]
		private TextMeshPro _areYouSureText;
	}
}
