using System;
using System.Collections.Generic;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Common.Scripts
{
	// Token: 0x020006FA RID: 1786
	public class LobbyEventsPositionManager : MonoBehaviour, IService, IInitializable, IDisposable
	{
		// Token: 0x0600383C RID: 14396 RVA: 0x00012A4C File Offset: 0x00010C4C
		public void Initialize()
		{
		}

		// Token: 0x0600383D RID: 14397 RVA: 0x00012A4E File Offset: 0x00010C4E
		private void OnEventStateChanged()
		{
		}

		// Token: 0x0600383E RID: 14398 RVA: 0x00012A50 File Offset: 0x00010C50
		private void RepositionButtons(List<Transform> buttons, List<Transform> positions)
		{
		}

		// Token: 0x0600383F RID: 14399 RVA: 0x00012A52 File Offset: 0x00010C52
		private void RepositionButton(Transform button, Transform buttonPosition)
		{
		}

		// Token: 0x06003840 RID: 14400 RVA: 0x00012A54 File Offset: 0x00010C54
		private void OnDestroy()
		{
		}

		// Token: 0x06003841 RID: 14401 RVA: 0x00012A56 File Offset: 0x00010C56
		public void Dispose()
		{
		}

		// Token: 0x04001FBD RID: 8125
		[SerializeField]
		private List<Transform> _leftEventButtonPositions;

		// Token: 0x04001FBE RID: 8126
		[SerializeField]
		private List<Transform> _leftButtons;

		// Token: 0x04001FBF RID: 8127
		[SerializeField]
		private List<Transform> _rightEventButtonPositions;

		// Token: 0x04001FC0 RID: 8128
		[SerializeField]
		private List<Transform> _rightButtons;

		// Token: 0x04001FC1 RID: 8129
		[SerializeField]
		private Transform _iconsLeft;

		// Token: 0x04001FC2 RID: 8130
		[SerializeField]
		private Transform _iconsRight;

		// Token: 0x04001FC3 RID: 8131
		[SerializeField]
		private Transform _magicStreakGaeProgressbar;

		// Token: 0x04001FC4 RID: 8132
		[SerializeField]
		private Transform _rightFixedButton;

		// Token: 0x04001FC5 RID: 8133
		[SerializeField]
		private Transform _rightFixedPosition;

		// Token: 0x04001FC6 RID: 8134
		[SerializeField]
		private Vector3 _iconsLeftPosition;

		// Token: 0x04001FC7 RID: 8135
		[SerializeField]
		private Vector3 _iconsRightPosition;

		// Token: 0x04001FC8 RID: 8136
		[SerializeField]
		private Vector3 _iconsLeftPositionWithMagicStreakGae;

		// Token: 0x04001FC9 RID: 8137
		[SerializeField]
		private Vector3 _iconsRightPositionWithMagicStreakGae;
	}
}
