using System;
using Modules.Infrastructure.DI;
using UnityEngine;

namespace Modules.Contexts.Home.Journey.Scripts.UI
{
	// Token: 0x02000963 RID: 2403
	public class CollaborativeAnimationPlayer : MonoBehaviour, IIntervalUpdate
	{
		// Token: 0x06005014 RID: 20500 RVA: 0x0001A1CE File Offset: 0x000183CE
		private void Awake()
		{
		}

		// Token: 0x06005015 RID: 20501 RVA: 0x0001A1D0 File Offset: 0x000183D0
		private void OnDestroy()
		{
		}

		// Token: 0x06005016 RID: 20502 RVA: 0x0001A1D2 File Offset: 0x000183D2
		public void IntervalUpdate()
		{
		}

		// Token: 0x06005017 RID: 20503 RVA: 0x0001A1D4 File Offset: 0x000183D4
		private void PlayRandomAnimation()
		{
		}

		// Token: 0x06005018 RID: 20504 RVA: 0x0001A1D6 File Offset: 0x000183D6
		private int[] GenerateUniqueRandomNumbers(int min, int max, int count)
		{
			return null;
		}

		// Token: 0x04002DFD RID: 11773
		[SerializeField]
		private SimpleAnimation[] _animations;

		// Token: 0x04002DFE RID: 11774
		[SerializeField]
		private float _intervalAsSeconds;

		// Token: 0x04002DFF RID: 11775
		[SerializeField]
		private int _animationsToPlayAtSameTime;
	}
}
