using System;
using System.Collections.Generic;
using UnityEngine;

namespace Modules.Contexts.Home.UI.Toolbar.Scripts
{
	// Token: 0x020006E2 RID: 1762
	[CreateAssetMenu(fileName = "ToolbarConfig", menuName = "Configs/ToolbarConfig")]
	public class ToolbarConfig : ScriptableObject
	{
		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06003735 RID: 14133 RVA: 0x000124EF File Offset: 0x000106EF
		// (set) Token: 0x06003736 RID: 14134 RVA: 0x000124F7 File Offset: 0x000106F7
		public float XDistanceBetweenContents { get; private set; }

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06003737 RID: 14135 RVA: 0x00012500 File Offset: 0x00010700
		// (set) Token: 0x06003738 RID: 14136 RVA: 0x00012508 File Offset: 0x00010708
		public float YDistanceBetweenContents { get; private set; }

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06003739 RID: 14137 RVA: 0x00012511 File Offset: 0x00010711
		// (set) Token: 0x0600373A RID: 14138 RVA: 0x00012519 File Offset: 0x00010719
		public Vector3 ContentEndScale { get; private set; }

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600373B RID: 14139 RVA: 0x00012522 File Offset: 0x00010722
		// (set) Token: 0x0600373C RID: 14140 RVA: 0x0001252A File Offset: 0x0001072A
		public Vector3 JetpackContentEndScale { get; private set; }

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x0600373D RID: 14141 RVA: 0x00012533 File Offset: 0x00010733
		// (set) Token: 0x0600373E RID: 14142 RVA: 0x0001253B File Offset: 0x0001073B
		public Vector3 DoubleRowJetpackTextPosition { get; private set; }

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x0600373F RID: 14143 RVA: 0x00012544 File Offset: 0x00010744
		// (set) Token: 0x06003740 RID: 14144 RVA: 0x0001254C File Offset: 0x0001074C
		public Vector3 SingleRowJetpackTextPositionOffset { get; private set; }

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06003741 RID: 14145 RVA: 0x00012555 File Offset: 0x00010755
		// (set) Token: 0x06003742 RID: 14146 RVA: 0x0001255D File Offset: 0x0001075D
		public Vector3 PlusSignScale { get; set; }

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06003743 RID: 14147 RVA: 0x00012566 File Offset: 0x00010766
		// (set) Token: 0x06003744 RID: 14148 RVA: 0x0001256E File Offset: 0x0001076E
		public float XSizeFor1Content { get; private set; }

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06003745 RID: 14149 RVA: 0x00012577 File Offset: 0x00010777
		// (set) Token: 0x06003746 RID: 14150 RVA: 0x0001257F File Offset: 0x0001077F
		public float XSizeFor2Content { get; private set; }

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x06003747 RID: 14151 RVA: 0x00012588 File Offset: 0x00010788
		// (set) Token: 0x06003748 RID: 14152 RVA: 0x00012590 File Offset: 0x00010790
		public float XSizeFor3Content { get; private set; }

		// Token: 0x17000A11 RID: 2577
		// (get) Token: 0x06003749 RID: 14153 RVA: 0x00012599 File Offset: 0x00010799
		// (set) Token: 0x0600374A RID: 14154 RVA: 0x000125A1 File Offset: 0x000107A1
		public float XSizeFor4Content { get; private set; }

		// Token: 0x17000A12 RID: 2578
		// (get) Token: 0x0600374B RID: 14155 RVA: 0x000125AA File Offset: 0x000107AA
		// (set) Token: 0x0600374C RID: 14156 RVA: 0x000125B2 File Offset: 0x000107B2
		public float YSizeFor1Row { get; private set; }

		// Token: 0x17000A13 RID: 2579
		// (get) Token: 0x0600374D RID: 14157 RVA: 0x000125BB File Offset: 0x000107BB
		// (set) Token: 0x0600374E RID: 14158 RVA: 0x000125C3 File Offset: 0x000107C3
		public float YSizeFor2Row { get; private set; }

		// Token: 0x17000A14 RID: 2580
		// (get) Token: 0x0600374F RID: 14159 RVA: 0x000125CC File Offset: 0x000107CC
		// (set) Token: 0x06003750 RID: 14160 RVA: 0x000125D4 File Offset: 0x000107D4
		public Vector3 PostToolBarElementsOffset { get; private set; }

		// Token: 0x17000A15 RID: 2581
		// (get) Token: 0x06003751 RID: 14161 RVA: 0x000125DD File Offset: 0x000107DD
		// (set) Token: 0x06003752 RID: 14162 RVA: 0x000125E5 File Offset: 0x000107E5
		public Vector2 ToolbarConstantSize { get; private set; }

		// Token: 0x17000A16 RID: 2582
		// (get) Token: 0x06003753 RID: 14163 RVA: 0x000125EE File Offset: 0x000107EE
		// (set) Token: 0x06003754 RID: 14164 RVA: 0x000125F6 File Offset: 0x000107F6
		public Vector2 ToolbarConstantSizeDoubleRow { get; private set; }

		// Token: 0x17000A17 RID: 2583
		// (get) Token: 0x06003755 RID: 14165 RVA: 0x000125FF File Offset: 0x000107FF
		// (set) Token: 0x06003756 RID: 14166 RVA: 0x00012607 File Offset: 0x00010807
		public float OutOfScreenOffsetFactor { get; private set; }

		// Token: 0x17000A18 RID: 2584
		// (get) Token: 0x06003757 RID: 14167 RVA: 0x00012610 File Offset: 0x00010810
		// (set) Token: 0x06003758 RID: 14168 RVA: 0x00012618 File Offset: 0x00010818
		public AnimationCurve ToolbarWithTextScaleEase { get; private set; }

		// Token: 0x17000A19 RID: 2585
		// (get) Token: 0x06003759 RID: 14169 RVA: 0x00012621 File Offset: 0x00010821
		// (set) Token: 0x0600375A RID: 14170 RVA: 0x00012629 File Offset: 0x00010829
		public float ToolbarWithTextScaleDuration { get; private set; }

		// Token: 0x17000A1A RID: 2586
		// (get) Token: 0x0600375B RID: 14171 RVA: 0x00012632 File Offset: 0x00010832
		// (set) Token: 0x0600375C RID: 14172 RVA: 0x0001263A File Offset: 0x0001083A
		public float StartScale { get; private set; }

		// Token: 0x17000A1B RID: 2587
		// (get) Token: 0x0600375D RID: 14173 RVA: 0x00012643 File Offset: 0x00010843
		// (set) Token: 0x0600375E RID: 14174 RVA: 0x0001264B File Offset: 0x0001084B
		public List<ToolbarTextModel> ToolbarTextModels { get; set; }

		// Token: 0x17000A1C RID: 2588
		// (get) Token: 0x0600375F RID: 14175 RVA: 0x00012654 File Offset: 0x00010854
		// (set) Token: 0x06003760 RID: 14176 RVA: 0x0001265C File Offset: 0x0001085C
		public float ConstantArrowHeightDownwards { get; private set; }

		// Token: 0x17000A1D RID: 2589
		// (get) Token: 0x06003761 RID: 14177 RVA: 0x00012665 File Offset: 0x00010865
		// (set) Token: 0x06003762 RID: 14178 RVA: 0x0001266D File Offset: 0x0001086D
		public float ConstantArrowHeightUpwards { get; private set; }

		// Token: 0x17000A1E RID: 2590
		// (get) Token: 0x06003763 RID: 14179 RVA: 0x00012676 File Offset: 0x00010876
		// (set) Token: 0x06003764 RID: 14180 RVA: 0x0001267E File Offset: 0x0001087E
		public List<ToolbarAssetType> ToolbarAssetTypes { get; private set; }

		// Token: 0x06003765 RID: 14181 RVA: 0x00012687 File Offset: 0x00010887
		public ToolbarAssetType GetToolbarAssetTypeOfColor(ToolbarAssetColor color)
		{
			return null;
		}
	}
}
