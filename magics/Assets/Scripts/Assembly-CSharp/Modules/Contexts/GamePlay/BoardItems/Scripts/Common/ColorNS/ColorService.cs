using System;
using System.Collections.Generic;
using Modules.Infrastructure.DI.Injection;
using Modules.Infrastructure.Service;
using UnityEngine;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS
{
	// Token: 0x02000421 RID: 1057
	public class ColorService : MonoBehaviour, IService, IInitializable, IDisposable
	{
		// Token: 0x060019A8 RID: 6568 RVA: 0x00008C70 File Offset: 0x00006E70
		public void Initialize()
		{
		}

		// Token: 0x060019A9 RID: 6569 RVA: 0x00008C72 File Offset: 0x00006E72
		public ColorAndColorId GetColorAndColorId(int index)
		{
			return null;
		}

		// Token: 0x060019AA RID: 6570 RVA: 0x00008C75 File Offset: 0x00006E75
		public ColorAndColorId GetColorAndColorId(ColorId colorId)
		{
			return null;
		}

		// Token: 0x060019AB RID: 6571 RVA: 0x00008C78 File Offset: 0x00006E78
		public ColorAndColorId GetBlackColorAndColorId()
		{
			return null;
		}

		// Token: 0x060019AC RID: 6572 RVA: 0x00008C7B File Offset: 0x00006E7B
		public void Dispose()
		{
		}

		// Token: 0x060019AD RID: 6573 RVA: 0x00008C7D File Offset: 0x00006E7D
		public List<ColorId> GetAvailableColorsForEditorMode(List<ColorId> colorsInLevel, int blackColorToDistributeToDifferentColor)
		{
			return null;
		}

		// Token: 0x04000DF2 RID: 3570
		[SerializeField]
		private ColorPalette _colorPalettes;

		// Token: 0x04000DF3 RID: 3571
		[SerializeField]
		private ColorPalette _colorPalettesVariantA;

		// Token: 0x04000DF4 RID: 3572
		[SerializeField]
		private ColorPalette _colorPalettesVariantB;

		// Token: 0x04000DF5 RID: 3573
		private ColorPalette _currentColorPalette;
	}
}
