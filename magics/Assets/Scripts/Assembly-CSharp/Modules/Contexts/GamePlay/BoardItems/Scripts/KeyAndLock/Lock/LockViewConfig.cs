using System;
using UnityEngine;
using UnityEngine.U2D.Animation;

namespace Modules.Contexts.GamePlay.BoardItems.Scripts.KeyAndLock.Lock
{
	// Token: 0x020003E6 RID: 998
	[CreateAssetMenu(fileName = "LockViewConfig", menuName = "Configs/LockViewConfig")]
	public class LockViewConfig : ScriptableObject
	{
		// Token: 0x1700033C RID: 828
		// (get) Token: 0x060016EB RID: 5867 RVA: 0x00007F4B File Offset: 0x0000614B
		// (set) Token: 0x060016EC RID: 5868 RVA: 0x00007F53 File Offset: 0x00006153
		public SpriteLibraryAsset SoloGoldLockSpriteLibrary { get; private set; }

		// Token: 0x1700033D RID: 829
		// (get) Token: 0x060016ED RID: 5869 RVA: 0x00007F5C File Offset: 0x0000615C
		// (set) Token: 0x060016EE RID: 5870 RVA: 0x00007F64 File Offset: 0x00006164
		public SpriteLibraryAsset DoubleGoldLockSpriteLibrary { get; private set; }

		// Token: 0x1700033E RID: 830
		// (get) Token: 0x060016EF RID: 5871 RVA: 0x00007F6D File Offset: 0x0000616D
		// (set) Token: 0x060016F0 RID: 5872 RVA: 0x00007F75 File Offset: 0x00006175
		public SpriteLibraryAsset SoloMetalLockSpriteLibrary { get; private set; }

		// Token: 0x1700033F RID: 831
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00007F7E File Offset: 0x0000617E
		// (set) Token: 0x060016F2 RID: 5874 RVA: 0x00007F86 File Offset: 0x00006186
		public SpriteLibraryAsset DoubleMetalLockSpriteLibrary { get; private set; }

		// Token: 0x17000340 RID: 832
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00007F8F File Offset: 0x0000618F
		// (set) Token: 0x060016F4 RID: 5876 RVA: 0x00007F97 File Offset: 0x00006197
		public SpriteLibraryAsset SoloWoodLockSpriteLibrary { get; private set; }

		// Token: 0x17000341 RID: 833
		// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00007FA0 File Offset: 0x000061A0
		// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00007FA8 File Offset: 0x000061A8
		public SpriteLibraryAsset DoubleWoodLockSpriteLibrary { get; private set; }

		// Token: 0x17000342 RID: 834
		// (get) Token: 0x060016F7 RID: 5879 RVA: 0x00007FB1 File Offset: 0x000061B1
		// (set) Token: 0x060016F8 RID: 5880 RVA: 0x00007FB9 File Offset: 0x000061B9
		public SpriteLibraryAsset Solo5WoodLockSpriteLibrary { get; private set; }

		// Token: 0x17000343 RID: 835
		// (get) Token: 0x060016F9 RID: 5881 RVA: 0x00007FC2 File Offset: 0x000061C2
		// (set) Token: 0x060016FA RID: 5882 RVA: 0x00007FCA File Offset: 0x000061CA
		public SpriteLibraryAsset Solo5MetalLockSpriteLibrary { get; private set; }

		// Token: 0x17000344 RID: 836
		// (get) Token: 0x060016FB RID: 5883 RVA: 0x00007FD3 File Offset: 0x000061D3
		// (set) Token: 0x060016FC RID: 5884 RVA: 0x00007FDB File Offset: 0x000061DB
		public SpriteLibraryAsset Solo5GoldLockSpriteLibrary { get; private set; }

		// Token: 0x17000345 RID: 837
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x00007FE4 File Offset: 0x000061E4
		// (set) Token: 0x060016FE RID: 5886 RVA: 0x00007FEC File Offset: 0x000061EC
		public SpriteLibraryAsset Double5GoldLockSpriteLibrary { get; private set; }

		// Token: 0x17000346 RID: 838
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x00007FF5 File Offset: 0x000061F5
		// (set) Token: 0x06001700 RID: 5888 RVA: 0x00007FFD File Offset: 0x000061FD
		public SpriteLibraryAsset Double5MetalLockSpriteLibrary { get; private set; }

		// Token: 0x17000347 RID: 839
		// (get) Token: 0x06001701 RID: 5889 RVA: 0x00008006 File Offset: 0x00006206
		// (set) Token: 0x06001702 RID: 5890 RVA: 0x0000800E File Offset: 0x0000620E
		public SpriteLibraryAsset Double5WoodLockSpriteLibrary { get; private set; }

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00008017 File Offset: 0x00006217
		// (set) Token: 0x06001704 RID: 5892 RVA: 0x0000801F File Offset: 0x0000621F
		public float ParticlePlayTime { get; private set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06001705 RID: 5893 RVA: 0x00008028 File Offset: 0x00006228
		// (set) Token: 0x06001706 RID: 5894 RVA: 0x00008030 File Offset: 0x00006230
		public float UnlockTime { get; private set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06001707 RID: 5895 RVA: 0x00008039 File Offset: 0x00006239
		// (set) Token: 0x06001708 RID: 5896 RVA: 0x00008041 File Offset: 0x00006241
		public float HideTime { get; private set; }
	}
}
