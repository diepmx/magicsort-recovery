using System;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB8 RID: 2744
	public class ChampionsLeagueLeaderboardCupView : MonoBehaviour
	{
		// Token: 0x06005D00 RID: 23808 RVA: 0x0001E4CC File Offset: 0x0001C6CC
		public void SetActive(int userElo)
		{
		}

		// Token: 0x06005D01 RID: 23809 RVA: 0x0001E4CE File Offset: 0x0001C6CE
		public void SetXPosition(float xPos)
		{
		}

		// Token: 0x06005D02 RID: 23810 RVA: 0x0001E4D0 File Offset: 0x0001C6D0
		public void SetScale(float scale)
		{
		}

		// Token: 0x04003620 RID: 13856
		[SerializeField]
		private SpriteRenderer _spriteRenderer;

		// Token: 0x04003621 RID: 13857
		[SerializeField]
		private Transform _parent;

		// Token: 0x04003622 RID: 13858
		[SerializeField]
		private Transform _pivot;

		// Token: 0x04003623 RID: 13859
		[SerializeField]
		private int _elo;

		// Token: 0x04003624 RID: 13860
		[SerializeField]
		private ParticleSystem _particleSystem;
	}
}
