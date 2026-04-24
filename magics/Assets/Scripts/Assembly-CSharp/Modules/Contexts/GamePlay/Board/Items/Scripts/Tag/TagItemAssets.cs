using System;
using Modules.Contexts.GamePlay.BoardItems.Scripts.Common.ColorNS;
using UnityEngine;

namespace Modules.Contexts.GamePlay.Board.Items.Scripts.Tag
{
	// Token: 0x0200043F RID: 1087
	[CreateAssetMenu(fileName = "TagItemAssets", menuName = "Custom/TagItemAssets")]
	public class TagItemAssets : ScriptableObject
	{
		// Token: 0x17000445 RID: 1093
		// (get) Token: 0x06001B8A RID: 7050 RVA: 0x00009697 File Offset: 0x00007897
		// (set) Token: 0x06001B8B RID: 7051 RVA: 0x0000969F File Offset: 0x0000789F
		public Sprite BrownRope1 { get; private set; }

		// Token: 0x17000446 RID: 1094
		// (get) Token: 0x06001B8C RID: 7052 RVA: 0x000096A8 File Offset: 0x000078A8
		// (set) Token: 0x06001B8D RID: 7053 RVA: 0x000096B0 File Offset: 0x000078B0
		public Sprite BrownRope2 { get; private set; }

		// Token: 0x17000447 RID: 1095
		// (get) Token: 0x06001B8E RID: 7054 RVA: 0x000096B9 File Offset: 0x000078B9
		// (set) Token: 0x06001B8F RID: 7055 RVA: 0x000096C1 File Offset: 0x000078C1
		public Sprite DarkBlueRope1 { get; private set; }

		// Token: 0x17000448 RID: 1096
		// (get) Token: 0x06001B90 RID: 7056 RVA: 0x000096CA File Offset: 0x000078CA
		// (set) Token: 0x06001B91 RID: 7057 RVA: 0x000096D2 File Offset: 0x000078D2
		public Sprite DarkBlueRope2 { get; private set; }

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x06001B92 RID: 7058 RVA: 0x000096DB File Offset: 0x000078DB
		// (set) Token: 0x06001B93 RID: 7059 RVA: 0x000096E3 File Offset: 0x000078E3
		public Sprite DarkGreenRope1 { get; private set; }

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x06001B94 RID: 7060 RVA: 0x000096EC File Offset: 0x000078EC
		// (set) Token: 0x06001B95 RID: 7061 RVA: 0x000096F4 File Offset: 0x000078F4
		public Sprite DarkGreenRope2 { get; private set; }

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x06001B96 RID: 7062 RVA: 0x000096FD File Offset: 0x000078FD
		// (set) Token: 0x06001B97 RID: 7063 RVA: 0x00009705 File Offset: 0x00007905
		public Sprite LightBlueRope1 { get; private set; }

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x06001B98 RID: 7064 RVA: 0x0000970E File Offset: 0x0000790E
		// (set) Token: 0x06001B99 RID: 7065 RVA: 0x00009716 File Offset: 0x00007916
		public Sprite LightBlueRope2 { get; private set; }

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x06001B9A RID: 7066 RVA: 0x0000971F File Offset: 0x0000791F
		// (set) Token: 0x06001B9B RID: 7067 RVA: 0x00009727 File Offset: 0x00007927
		public Sprite LightGreenRope1 { get; private set; }

		// Token: 0x1700044E RID: 1102
		// (get) Token: 0x06001B9C RID: 7068 RVA: 0x00009730 File Offset: 0x00007930
		// (set) Token: 0x06001B9D RID: 7069 RVA: 0x00009738 File Offset: 0x00007938
		public Sprite LightGreenRope2 { get; private set; }

		// Token: 0x1700044F RID: 1103
		// (get) Token: 0x06001B9E RID: 7070 RVA: 0x00009741 File Offset: 0x00007941
		// (set) Token: 0x06001B9F RID: 7071 RVA: 0x00009749 File Offset: 0x00007949
		public Sprite OrangeRope1 { get; private set; }

		// Token: 0x17000450 RID: 1104
		// (get) Token: 0x06001BA0 RID: 7072 RVA: 0x00009752 File Offset: 0x00007952
		// (set) Token: 0x06001BA1 RID: 7073 RVA: 0x0000975A File Offset: 0x0000795A
		public Sprite OrangeRope2 { get; private set; }

		// Token: 0x17000451 RID: 1105
		// (get) Token: 0x06001BA2 RID: 7074 RVA: 0x00009763 File Offset: 0x00007963
		// (set) Token: 0x06001BA3 RID: 7075 RVA: 0x0000976B File Offset: 0x0000796B
		public Sprite PinkRope1 { get; private set; }

		// Token: 0x17000452 RID: 1106
		// (get) Token: 0x06001BA4 RID: 7076 RVA: 0x00009774 File Offset: 0x00007974
		// (set) Token: 0x06001BA5 RID: 7077 RVA: 0x0000977C File Offset: 0x0000797C
		public Sprite PinkRope2 { get; private set; }

		// Token: 0x17000453 RID: 1107
		// (get) Token: 0x06001BA6 RID: 7078 RVA: 0x00009785 File Offset: 0x00007985
		// (set) Token: 0x06001BA7 RID: 7079 RVA: 0x0000978D File Offset: 0x0000798D
		public Sprite RedRope1 { get; private set; }

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06001BA8 RID: 7080 RVA: 0x00009796 File Offset: 0x00007996
		// (set) Token: 0x06001BA9 RID: 7081 RVA: 0x0000979E File Offset: 0x0000799E
		public Sprite RedRope2 { get; private set; }

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06001BAA RID: 7082 RVA: 0x000097A7 File Offset: 0x000079A7
		// (set) Token: 0x06001BAB RID: 7083 RVA: 0x000097AF File Offset: 0x000079AF
		public Sprite VioletRope1 { get; private set; }

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06001BAC RID: 7084 RVA: 0x000097B8 File Offset: 0x000079B8
		// (set) Token: 0x06001BAD RID: 7085 RVA: 0x000097C0 File Offset: 0x000079C0
		public Sprite VioletRope2 { get; private set; }

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x06001BAE RID: 7086 RVA: 0x000097C9 File Offset: 0x000079C9
		// (set) Token: 0x06001BAF RID: 7087 RVA: 0x000097D1 File Offset: 0x000079D1
		public Sprite WhiteRope1 { get; private set; }

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x06001BB0 RID: 7088 RVA: 0x000097DA File Offset: 0x000079DA
		// (set) Token: 0x06001BB1 RID: 7089 RVA: 0x000097E2 File Offset: 0x000079E2
		public Sprite WhiteRope2 { get; private set; }

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x06001BB2 RID: 7090 RVA: 0x000097EB File Offset: 0x000079EB
		// (set) Token: 0x06001BB3 RID: 7091 RVA: 0x000097F3 File Offset: 0x000079F3
		public Sprite WineRope1 { get; private set; }

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x06001BB4 RID: 7092 RVA: 0x000097FC File Offset: 0x000079FC
		// (set) Token: 0x06001BB5 RID: 7093 RVA: 0x00009804 File Offset: 0x00007A04
		public Sprite WineRope2 { get; private set; }

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06001BB6 RID: 7094 RVA: 0x0000980D File Offset: 0x00007A0D
		// (set) Token: 0x06001BB7 RID: 7095 RVA: 0x00009815 File Offset: 0x00007A15
		public Sprite YellowRope1 { get; private set; }

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06001BB8 RID: 7096 RVA: 0x0000981E File Offset: 0x00007A1E
		// (set) Token: 0x06001BB9 RID: 7097 RVA: 0x00009826 File Offset: 0x00007A26
		public Sprite YellowRope2 { get; private set; }

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06001BBA RID: 7098 RVA: 0x0000982F File Offset: 0x00007A2F
		// (set) Token: 0x06001BBB RID: 7099 RVA: 0x00009837 File Offset: 0x00007A37
		public Sprite DPinkRope1 { get; private set; }

		// Token: 0x1700045E RID: 1118
		// (get) Token: 0x06001BBC RID: 7100 RVA: 0x00009840 File Offset: 0x00007A40
		// (set) Token: 0x06001BBD RID: 7101 RVA: 0x00009848 File Offset: 0x00007A48
		public Sprite DPinkRope2 { get; private set; }

		// Token: 0x1700045F RID: 1119
		// (get) Token: 0x06001BBE RID: 7102 RVA: 0x00009851 File Offset: 0x00007A51
		// (set) Token: 0x06001BBF RID: 7103 RVA: 0x00009859 File Offset: 0x00007A59
		public Sprite EmeraldRope1 { get; private set; }

		// Token: 0x17000460 RID: 1120
		// (get) Token: 0x06001BC0 RID: 7104 RVA: 0x00009862 File Offset: 0x00007A62
		// (set) Token: 0x06001BC1 RID: 7105 RVA: 0x0000986A File Offset: 0x00007A6A
		public Sprite EmeraldRope2 { get; private set; }

		// Token: 0x17000461 RID: 1121
		// (get) Token: 0x06001BC2 RID: 7106 RVA: 0x00009873 File Offset: 0x00007A73
		// (set) Token: 0x06001BC3 RID: 7107 RVA: 0x0000987B File Offset: 0x00007A7B
		public Sprite LavenderRope1 { get; private set; }

		// Token: 0x17000462 RID: 1122
		// (get) Token: 0x06001BC4 RID: 7108 RVA: 0x00009884 File Offset: 0x00007A84
		// (set) Token: 0x06001BC5 RID: 7109 RVA: 0x0000988C File Offset: 0x00007A8C
		public Sprite LavenderRope2 { get; private set; }

		// Token: 0x17000463 RID: 1123
		// (get) Token: 0x06001BC6 RID: 7110 RVA: 0x00009895 File Offset: 0x00007A95
		// (set) Token: 0x06001BC7 RID: 7111 RVA: 0x0000989D File Offset: 0x00007A9D
		public Sprite MintRope1 { get; private set; }

		// Token: 0x17000464 RID: 1124
		// (get) Token: 0x06001BC8 RID: 7112 RVA: 0x000098A6 File Offset: 0x00007AA6
		// (set) Token: 0x06001BC9 RID: 7113 RVA: 0x000098AE File Offset: 0x00007AAE
		public Sprite MintRope2 { get; private set; }

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x06001BCA RID: 7114 RVA: 0x000098B7 File Offset: 0x00007AB7
		// (set) Token: 0x06001BCB RID: 7115 RVA: 0x000098BF File Offset: 0x00007ABF
		public Sprite MustardRope1 { get; private set; }

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x06001BCC RID: 7116 RVA: 0x000098C8 File Offset: 0x00007AC8
		// (set) Token: 0x06001BCD RID: 7117 RVA: 0x000098D0 File Offset: 0x00007AD0
		public Sprite MustardRope2 { get; private set; }

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x06001BCE RID: 7118 RVA: 0x000098D9 File Offset: 0x00007AD9
		// (set) Token: 0x06001BCF RID: 7119 RVA: 0x000098E1 File Offset: 0x00007AE1
		public Sprite BrownTag { get; private set; }

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x06001BD0 RID: 7120 RVA: 0x000098EA File Offset: 0x00007AEA
		// (set) Token: 0x06001BD1 RID: 7121 RVA: 0x000098F2 File Offset: 0x00007AF2
		public Sprite DarkBlueTag { get; private set; }

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x06001BD2 RID: 7122 RVA: 0x000098FB File Offset: 0x00007AFB
		// (set) Token: 0x06001BD3 RID: 7123 RVA: 0x00009903 File Offset: 0x00007B03
		public Sprite DarkGreenTag { get; private set; }

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x06001BD4 RID: 7124 RVA: 0x0000990C File Offset: 0x00007B0C
		// (set) Token: 0x06001BD5 RID: 7125 RVA: 0x00009914 File Offset: 0x00007B14
		public Sprite LightBlueTag { get; private set; }

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x06001BD6 RID: 7126 RVA: 0x0000991D File Offset: 0x00007B1D
		// (set) Token: 0x06001BD7 RID: 7127 RVA: 0x00009925 File Offset: 0x00007B25
		public Sprite LightGreenTag { get; private set; }

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x06001BD8 RID: 7128 RVA: 0x0000992E File Offset: 0x00007B2E
		// (set) Token: 0x06001BD9 RID: 7129 RVA: 0x00009936 File Offset: 0x00007B36
		public Sprite OrangeTag { get; private set; }

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x06001BDA RID: 7130 RVA: 0x0000993F File Offset: 0x00007B3F
		// (set) Token: 0x06001BDB RID: 7131 RVA: 0x00009947 File Offset: 0x00007B47
		public Sprite PinkTag { get; private set; }

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x06001BDC RID: 7132 RVA: 0x00009950 File Offset: 0x00007B50
		// (set) Token: 0x06001BDD RID: 7133 RVA: 0x00009958 File Offset: 0x00007B58
		public Sprite RedTag { get; private set; }

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x06001BDE RID: 7134 RVA: 0x00009961 File Offset: 0x00007B61
		// (set) Token: 0x06001BDF RID: 7135 RVA: 0x00009969 File Offset: 0x00007B69
		public Sprite VioletTag { get; private set; }

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x06001BE0 RID: 7136 RVA: 0x00009972 File Offset: 0x00007B72
		// (set) Token: 0x06001BE1 RID: 7137 RVA: 0x0000997A File Offset: 0x00007B7A
		public Sprite WhiteTag { get; private set; }

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x06001BE2 RID: 7138 RVA: 0x00009983 File Offset: 0x00007B83
		// (set) Token: 0x06001BE3 RID: 7139 RVA: 0x0000998B File Offset: 0x00007B8B
		public Sprite WineTag { get; private set; }

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x06001BE4 RID: 7140 RVA: 0x00009994 File Offset: 0x00007B94
		// (set) Token: 0x06001BE5 RID: 7141 RVA: 0x0000999C File Offset: 0x00007B9C
		public Sprite YellowTag { get; private set; }

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x06001BE6 RID: 7142 RVA: 0x000099A5 File Offset: 0x00007BA5
		// (set) Token: 0x06001BE7 RID: 7143 RVA: 0x000099AD File Offset: 0x00007BAD
		public Sprite DPinkTag { get; private set; }

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x06001BE8 RID: 7144 RVA: 0x000099B6 File Offset: 0x00007BB6
		// (set) Token: 0x06001BE9 RID: 7145 RVA: 0x000099BE File Offset: 0x00007BBE
		public Sprite EmeraldTag { get; private set; }

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x06001BEA RID: 7146 RVA: 0x000099C7 File Offset: 0x00007BC7
		// (set) Token: 0x06001BEB RID: 7147 RVA: 0x000099CF File Offset: 0x00007BCF
		public Sprite LavenderTag { get; private set; }

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x06001BEC RID: 7148 RVA: 0x000099D8 File Offset: 0x00007BD8
		// (set) Token: 0x06001BED RID: 7149 RVA: 0x000099E0 File Offset: 0x00007BE0
		public Sprite MintTag { get; private set; }

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x000099E9 File Offset: 0x00007BE9
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x000099F1 File Offset: 0x00007BF1
		public Sprite MustardTag { get; private set; }

		// Token: 0x06001BF0 RID: 7152 RVA: 0x000099FA File Offset: 0x00007BFA
		public Sprite GetRope1Sprite(ColorId colorId)
		{
			return null;
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000099FD File Offset: 0x00007BFD
		public Sprite GetRope2Sprite(ColorId colorId)
		{
			return null;
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x00009A00 File Offset: 0x00007C00
		public Sprite GetTagSprite(ColorId colorId)
		{
			return null;
		}
	}
}
