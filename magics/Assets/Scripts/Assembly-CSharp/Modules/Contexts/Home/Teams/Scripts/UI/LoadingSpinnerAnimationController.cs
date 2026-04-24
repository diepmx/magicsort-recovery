using System;
using Modules.Contexts.Application.Loading.Scripts;
using UnityEngine;

namespace Modules.Contexts.Home.Teams.Scripts.UI
{
	// Token: 0x02000557 RID: 1367
	public class LoadingSpinnerAnimationController : MonoBehaviour
	{
		// Token: 0x0600293A RID: 10554 RVA: 0x0000DF2F File Offset: 0x0000C12F
		private void OnEnable()
		{
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x0000DF31 File Offset: 0x0000C131
		private void OnDisable()
		{
		}

		// Token: 0x04001600 RID: 5632
		[SerializeField]
		private LoadingAnimationConfig _animationConfig;

		// Token: 0x04001601 RID: 5633
		[SerializeField]
		private GameObject _circleObject;
	}
}
