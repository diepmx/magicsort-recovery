using System;
using System.Threading.Tasks;
using Modules.Infrastructure.DI.Injection;
using UnityEngine;

namespace Modules.Contexts.GamePlay.UI.LevelFailPopUpNS.Scripts
{
	// Token: 0x020002F6 RID: 758
	public abstract class AreYouSureContainer : MonoBehaviour, IInitializable
	{
		// Token: 0x06000DE2 RID: 3554
		public abstract void Initialize();

		// Token: 0x06000DE3 RID: 3555
		public abstract bool ShouldShow();

		// Token: 0x06000DE4 RID: 3556
		public abstract Task<bool> Show();

		// Token: 0x06000DE5 RID: 3557
		public abstract void Hide();

		// Token: 0x06000DE6 RID: 3558 RVA: 0x00005478 File Offset: 0x00003678
		public int GetPriority()
		{
			return 0;
		}

		// Token: 0x06000DE7 RID: 3559 RVA: 0x0000547B File Offset: 0x0000367B
		protected Task<bool> WaitForResponse()
		{
			return null;
		}

		// Token: 0x040006F8 RID: 1784
		[SerializeField]
		protected int _priority;

		// Token: 0x040006F9 RID: 1785
		[SerializeField]
		private EndGameOfferButtonController _areYouSureButtonController;
	}
}
