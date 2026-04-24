using System;
using Google.FlatBuffers;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C94 RID: 3220
	public struct TeamHelp : IFlatbufferObject
	{
		// Token: 0x170014EF RID: 5359
		// (get) Token: 0x06007192 RID: 29074 RVA: 0x00023F28 File Offset: 0x00022128
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007193 RID: 29075 RVA: 0x00023F2B File Offset: 0x0002212B
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007194 RID: 29076 RVA: 0x0002BB3C File Offset: 0x00029D3C
		public static TeamHelp GetRootAsTeamHelp(ByteBuffer _bb)
		{
			return default(TeamHelp);
		}

		// Token: 0x06007195 RID: 29077 RVA: 0x0002BB54 File Offset: 0x00029D54
		public static TeamHelp GetRootAsTeamHelp(ByteBuffer _bb, TeamHelp obj)
		{
			return default(TeamHelp);
		}

		// Token: 0x06007196 RID: 29078 RVA: 0x00023F2D File Offset: 0x0002212D
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007197 RID: 29079 RVA: 0x0002BB6C File Offset: 0x00029D6C
		public TeamHelp __assign(int _i, ByteBuffer _bb)
		{
			return default(TeamHelp);
		}

		// Token: 0x170014F0 RID: 5360
		// (get) Token: 0x06007198 RID: 29080 RVA: 0x00023F2F File Offset: 0x0002212F
		public string NickName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007199 RID: 29081 RVA: 0x0002BB84 File Offset: 0x00029D84
		public ArraySegment<byte>? GetNickNameBytes()
		{
			return null;
		}

		// Token: 0x0600719A RID: 29082 RVA: 0x00023F32 File Offset: 0x00022132
		public byte[] GetNickNameArray()
		{
			return null;
		}

		// Token: 0x170014F1 RID: 5361
		// (get) Token: 0x0600719B RID: 29083 RVA: 0x00023F35 File Offset: 0x00022135
		public string TeamID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600719C RID: 29084 RVA: 0x0002BB9C File Offset: 0x00029D9C
		public ArraySegment<byte>? GetTeamIDBytes()
		{
			return null;
		}

		// Token: 0x0600719D RID: 29085 RVA: 0x00023F38 File Offset: 0x00022138
		public byte[] GetTeamIDArray()
		{
			return null;
		}

		// Token: 0x170014F2 RID: 5362
		// (get) Token: 0x0600719E RID: 29086 RVA: 0x00023F3B File Offset: 0x0002213B
		public string HelperUserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x0600719F RID: 29087 RVA: 0x0002BBB4 File Offset: 0x00029DB4
		public ArraySegment<byte>? GetHelperUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x060071A0 RID: 29088 RVA: 0x00023F3E File Offset: 0x0002213E
		public byte[] GetHelperUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x170014F3 RID: 5363
		// (get) Token: 0x060071A1 RID: 29089 RVA: 0x00023F41 File Offset: 0x00022141
		public string MessageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071A2 RID: 29090 RVA: 0x0002BBCC File Offset: 0x00029DCC
		public ArraySegment<byte>? GetMessageIDBytes()
		{
			return null;
		}

		// Token: 0x060071A3 RID: 29091 RVA: 0x00023F44 File Offset: 0x00022144
		public byte[] GetMessageIDArray()
		{
			return null;
		}

		// Token: 0x170014F4 RID: 5364
		// (get) Token: 0x060071A4 RID: 29092 RVA: 0x00023F47 File Offset: 0x00022147
		public string HelpedUserPublicID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071A5 RID: 29093 RVA: 0x0002BBE4 File Offset: 0x00029DE4
		public ArraySegment<byte>? GetHelpedUserPublicIDBytes()
		{
			return null;
		}

		// Token: 0x060071A6 RID: 29094 RVA: 0x00023F4A File Offset: 0x0002214A
		public byte[] GetHelpedUserPublicIDArray()
		{
			return null;
		}

		// Token: 0x170014F5 RID: 5365
		// (get) Token: 0x060071A7 RID: 29095 RVA: 0x00023F4D File Offset: 0x0002214D
		public string HelperImageID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071A8 RID: 29096 RVA: 0x0002BBFC File Offset: 0x00029DFC
		public ArraySegment<byte>? GetHelperImageIDBytes()
		{
			return null;
		}

		// Token: 0x060071A9 RID: 29097 RVA: 0x00023F50 File Offset: 0x00022150
		public byte[] GetHelperImageIDArray()
		{
			return null;
		}

		// Token: 0x170014F6 RID: 5366
		// (get) Token: 0x060071AA RID: 29098 RVA: 0x00023F53 File Offset: 0x00022153
		public string HelperUserImageURL
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071AB RID: 29099 RVA: 0x0002BC14 File Offset: 0x00029E14
		public ArraySegment<byte>? GetHelperUserImageURLBytes()
		{
			return null;
		}

		// Token: 0x060071AC RID: 29100 RVA: 0x00023F56 File Offset: 0x00022156
		public byte[] GetHelperUserImageURLArray()
		{
			return null;
		}

		// Token: 0x170014F7 RID: 5367
		// (get) Token: 0x060071AD RID: 29101 RVA: 0x00023F59 File Offset: 0x00022159
		public string HelperFrameID
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071AE RID: 29102 RVA: 0x0002BC2C File Offset: 0x00029E2C
		public ArraySegment<byte>? GetHelperFrameIDBytes()
		{
			return null;
		}

		// Token: 0x060071AF RID: 29103 RVA: 0x00023F5C File Offset: 0x0002215C
		public byte[] GetHelperFrameIDArray()
		{
			return null;
		}

		// Token: 0x170014F8 RID: 5368
		// (get) Token: 0x060071B0 RID: 29104 RVA: 0x00023F5F File Offset: 0x0002215F
		public string HelperNameStyle
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060071B1 RID: 29105 RVA: 0x0002BC44 File Offset: 0x00029E44
		public ArraySegment<byte>? GetHelperNameStyleBytes()
		{
			return null;
		}

		// Token: 0x060071B2 RID: 29106 RVA: 0x00023F62 File Offset: 0x00022162
		public byte[] GetHelperNameStyleArray()
		{
			return null;
		}

		// Token: 0x060071B3 RID: 29107 RVA: 0x0002BC5C File Offset: 0x00029E5C
		public static Offset<TeamHelp> CreateTeamHelp(FlatBufferBuilder builder, StringOffset nickNameOffset = default(StringOffset), StringOffset teamIDOffset = default(StringOffset), StringOffset helperUserPublicIDOffset = default(StringOffset), StringOffset messageIDOffset = default(StringOffset), StringOffset helpedUserPublicIDOffset = default(StringOffset), StringOffset helperImageIDOffset = default(StringOffset), StringOffset helperUserImageURLOffset = default(StringOffset), StringOffset helperFrameIDOffset = default(StringOffset), StringOffset helperNameStyleOffset = default(StringOffset))
		{
			return default(Offset<TeamHelp>);
		}

		// Token: 0x060071B4 RID: 29108 RVA: 0x00023F65 File Offset: 0x00022165
		public static void StartTeamHelp(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060071B5 RID: 29109 RVA: 0x00023F67 File Offset: 0x00022167
		public static void AddNickName(FlatBufferBuilder builder, StringOffset nickNameOffset)
		{
		}

		// Token: 0x060071B6 RID: 29110 RVA: 0x00023F69 File Offset: 0x00022169
		public static void AddTeamID(FlatBufferBuilder builder, StringOffset teamIDOffset)
		{
		}

		// Token: 0x060071B7 RID: 29111 RVA: 0x00023F6B File Offset: 0x0002216B
		public static void AddHelperUserPublicID(FlatBufferBuilder builder, StringOffset helperUserPublicIDOffset)
		{
		}

		// Token: 0x060071B8 RID: 29112 RVA: 0x00023F6D File Offset: 0x0002216D
		public static void AddMessageID(FlatBufferBuilder builder, StringOffset messageIDOffset)
		{
		}

		// Token: 0x060071B9 RID: 29113 RVA: 0x00023F6F File Offset: 0x0002216F
		public static void AddHelpedUserPublicID(FlatBufferBuilder builder, StringOffset helpedUserPublicIDOffset)
		{
		}

		// Token: 0x060071BA RID: 29114 RVA: 0x00023F71 File Offset: 0x00022171
		public static void AddHelperImageID(FlatBufferBuilder builder, StringOffset helperImageIDOffset)
		{
		}

		// Token: 0x060071BB RID: 29115 RVA: 0x00023F73 File Offset: 0x00022173
		public static void AddHelperUserImageURL(FlatBufferBuilder builder, StringOffset helperUserImageURLOffset)
		{
		}

		// Token: 0x060071BC RID: 29116 RVA: 0x00023F75 File Offset: 0x00022175
		public static void AddHelperFrameID(FlatBufferBuilder builder, StringOffset helperFrameIDOffset)
		{
		}

		// Token: 0x060071BD RID: 29117 RVA: 0x00023F77 File Offset: 0x00022177
		public static void AddHelperNameStyle(FlatBufferBuilder builder, StringOffset helperNameStyleOffset)
		{
		}

		// Token: 0x060071BE RID: 29118 RVA: 0x0002BC74 File Offset: 0x00029E74
		public static Offset<TeamHelp> EndTeamHelp(FlatBufferBuilder builder)
		{
			return default(Offset<TeamHelp>);
		}

		// Token: 0x04004020 RID: 16416
		private Table __p;
	}
}
