using System;
using Modules.Infrastructure.DI;
using UnityEngine;

namespace Modules.Contexts.Home.ChampionsLeague.UI
{
	// Token: 0x02000AB0 RID: 2736
	public class ChampionsLeagueLobbyCupView : MonoBehaviour, IIntervalUpdate
	{
		// Token: 0x06005CDE RID: 23774 RVA: 0x0001E453 File Offset: 0x0001C653
		private void Awake()
		{
		}

		// Token: 0x06005CDF RID: 23775 RVA: 0x0001E455 File Offset: 0x0001C655
		private void OnEnable()
		{
		}

		// Token: 0x06005CE0 RID: 23776 RVA: 0x0001E457 File Offset: 0x0001C657
		private void OnDestroy()
		{
		}

		// Token: 0x06005CE1 RID: 23777 RVA: 0x0001E459 File Offset: 0x0001C659
		public void Activate(int elo, Transform transform1)
		{
		}

		// Token: 0x06005CE2 RID: 23778 RVA: 0x0001E45B File Offset: 0x0001C65B
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005CE3 RID: 23779 RVA: 0x0001E45D File Offset: 0x0001C65D
		public void ReparentMedal(Transform medal)
		{
		}

		// Token: 0x04003600 RID: 13824
		[SerializeField]
		private GameObject _parent;

		// Token: 0x04003601 RID: 13825
		[SerializeField]
		private int _elo;

		// Token: 0x04003602 RID: 13826
		[SerializeField]
		private Transform _medalParent;

		// Token: 0x04003603 RID: 13827
		[SerializeField]
		private AnimationPlayer _animationPlayer;

		// Token: 0x04003604 RID: 13828
		[SerializeField]
		private float _intervalAsSeconds;
	}
}
