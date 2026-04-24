using System;
using System.Runtime.CompilerServices;
using Modules.Contexts.GamePlay.Levels.Scripts;
using Modules.Infrastructure.UI.Common.Scripts.ButtonNS;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.Contexts.GamePlay.UI.LevelStuckPopUpNs.Scripts
{
	// Token: 0x0200030F RID: 783
	public class PlayOnButton : MonoBehaviour
	{
		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06000E67 RID: 3687 RVA: 0x0000562B File Offset: 0x0000382B
		// (remove) Token: 0x06000E68 RID: 3688 RVA: 0x0000562D File Offset: 0x0000382D
		public event Action OnPlayOnUsed
		{
			[CompilerGenerated]
			add
			{
			}
			[CompilerGenerated]
			remove
			{
			}
		}

		// Token: 0x06000E69 RID: 3689 RVA: 0x0000562F File Offset: 0x0000382F
		public void Awake()
		{
		}

		// Token: 0x06000E6A RID: 3690 RVA: 0x00005631 File Offset: 0x00003831
		public void Show(StuckType stuckType)
		{
		}

		// Token: 0x06000E6B RID: 3691 RVA: 0x00005633 File Offset: 0x00003833
		private void PlayOn()
		{
		}

		// Token: 0x06000E6C RID: 3692 RVA: 0x00005635 File Offset: 0x00003835
		public void OnDestroy()
		{
		}

		// Token: 0x040007C2 RID: 1986
		[SerializeField]
		private Button _button;

		// Token: 0x040007C3 RID: 1987
		[FormerlySerializedAs("_playOnExtraBottleTagView")]
		[SerializeField]
		private PlayOnTagView _playOnTagView;
	}
}
