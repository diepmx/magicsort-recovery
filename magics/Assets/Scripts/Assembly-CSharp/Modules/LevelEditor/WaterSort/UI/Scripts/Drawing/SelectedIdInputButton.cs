using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace Modules.LevelEditor.WaterSort.UI.Scripts.Drawing
{
	// Token: 0x02000051 RID: 81
	public class SelectedIdInputButton : MonoBehaviour
	{
		// Token: 0x06000180 RID: 384 RVA: 0x000026DD File Offset: 0x000008DD
		public void OnClick()
		{
		}

		// Token: 0x04000178 RID: 376
		[SerializeField]
		[FormerlySerializedAs("_curtainId")]
		private int _id;
	}
}
