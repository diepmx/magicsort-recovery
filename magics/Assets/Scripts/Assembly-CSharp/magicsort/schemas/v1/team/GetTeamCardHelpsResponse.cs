using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.team
{
	// Token: 0x02000C84 RID: 3204
	public struct GetTeamCardHelpsResponse : IFlatbufferObject
	{
		// Token: 0x170014CC RID: 5324
		// (get) Token: 0x060070BA RID: 28858 RVA: 0x00023E03 File Offset: 0x00022003
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070BB RID: 28859 RVA: 0x00023E06 File Offset: 0x00022006
		public static void ValidateVersion()
		{
		}

		// Token: 0x060070BC RID: 28860 RVA: 0x0002B254 File Offset: 0x00029454
		public static GetTeamCardHelpsResponse GetRootAsGetTeamCardHelpsResponse(ByteBuffer _bb)
		{
			return default(GetTeamCardHelpsResponse);
		}

		// Token: 0x060070BD RID: 28861 RVA: 0x0002B26C File Offset: 0x0002946C
		public static GetTeamCardHelpsResponse GetRootAsGetTeamCardHelpsResponse(ByteBuffer _bb, GetTeamCardHelpsResponse obj)
		{
			return default(GetTeamCardHelpsResponse);
		}

		// Token: 0x060070BE RID: 28862 RVA: 0x00023E08 File Offset: 0x00022008
		public static bool VerifyGetTeamCardHelpsResponse(ByteBuffer _bb)
		{
			return false;
		}

		// Token: 0x060070BF RID: 28863 RVA: 0x00023E0B File Offset: 0x0002200B
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x060070C0 RID: 28864 RVA: 0x0002B284 File Offset: 0x00029484
		public GetTeamCardHelpsResponse __assign(int _i, ByteBuffer _bb)
		{
			return default(GetTeamCardHelpsResponse);
		}

		// Token: 0x060070C1 RID: 28865 RVA: 0x0002B29C File Offset: 0x0002949C
		public TeamCardHelp? ReceivedHelps(int j)
		{
			return null;
		}

		// Token: 0x170014CD RID: 5325
		// (get) Token: 0x060070C2 RID: 28866 RVA: 0x00023E0D File Offset: 0x0002200D
		public int ReceivedHelpsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x060070C3 RID: 28867 RVA: 0x0002B2B4 File Offset: 0x000294B4
		public TeamCardHelp? SentHelps(int j)
		{
			return null;
		}

		// Token: 0x170014CE RID: 5326
		// (get) Token: 0x060070C4 RID: 28868 RVA: 0x00023E10 File Offset: 0x00022010
		public int SentHelpsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x170014CF RID: 5327
		// (get) Token: 0x060070C5 RID: 28869 RVA: 0x0002B2CC File Offset: 0x000294CC
		public BaseResponse? BaseResponse
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060070C6 RID: 28870 RVA: 0x0002B2E4 File Offset: 0x000294E4
		public static Offset<GetTeamCardHelpsResponse> CreateGetTeamCardHelpsResponse(FlatBufferBuilder builder, VectorOffset received_helpsOffset = default(VectorOffset), VectorOffset sent_helpsOffset = default(VectorOffset), Offset<BaseResponse> baseResponseOffset = default(Offset<BaseResponse>))
		{
			return default(Offset<GetTeamCardHelpsResponse>);
		}

		// Token: 0x060070C7 RID: 28871 RVA: 0x00023E13 File Offset: 0x00022013
		public static void StartGetTeamCardHelpsResponse(FlatBufferBuilder builder)
		{
		}

		// Token: 0x060070C8 RID: 28872 RVA: 0x00023E15 File Offset: 0x00022015
		public static void AddReceivedHelps(FlatBufferBuilder builder, VectorOffset receivedHelpsOffset)
		{
		}

		// Token: 0x060070C9 RID: 28873 RVA: 0x0002B2FC File Offset: 0x000294FC
		public static VectorOffset CreateReceivedHelpsVector(FlatBufferBuilder builder, Offset<TeamCardHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070CA RID: 28874 RVA: 0x0002B314 File Offset: 0x00029514
		public static VectorOffset CreateReceivedHelpsVectorBlock(FlatBufferBuilder builder, Offset<TeamCardHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070CB RID: 28875 RVA: 0x0002B32C File Offset: 0x0002952C
		public static VectorOffset CreateReceivedHelpsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamCardHelp>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070CC RID: 28876 RVA: 0x0002B344 File Offset: 0x00029544
		public static VectorOffset CreateReceivedHelpsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070CD RID: 28877 RVA: 0x00023E17 File Offset: 0x00022017
		public static void StartReceivedHelpsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060070CE RID: 28878 RVA: 0x00023E19 File Offset: 0x00022019
		public static void AddSentHelps(FlatBufferBuilder builder, VectorOffset sentHelpsOffset)
		{
		}

		// Token: 0x060070CF RID: 28879 RVA: 0x0002B35C File Offset: 0x0002955C
		public static VectorOffset CreateSentHelpsVector(FlatBufferBuilder builder, Offset<TeamCardHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070D0 RID: 28880 RVA: 0x0002B374 File Offset: 0x00029574
		public static VectorOffset CreateSentHelpsVectorBlock(FlatBufferBuilder builder, Offset<TeamCardHelp>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070D1 RID: 28881 RVA: 0x0002B38C File Offset: 0x0002958C
		public static VectorOffset CreateSentHelpsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<TeamCardHelp>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070D2 RID: 28882 RVA: 0x0002B3A4 File Offset: 0x000295A4
		public static VectorOffset CreateSentHelpsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x060070D3 RID: 28883 RVA: 0x00023E1B File Offset: 0x0002201B
		public static void StartSentHelpsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x060070D4 RID: 28884 RVA: 0x00023E1D File Offset: 0x0002201D
		public static void AddBaseResponse(FlatBufferBuilder builder, Offset<BaseResponse> baseResponseOffset)
		{
		}

		// Token: 0x060070D5 RID: 28885 RVA: 0x0002B3BC File Offset: 0x000295BC
		public static Offset<GetTeamCardHelpsResponse> EndGetTeamCardHelpsResponse(FlatBufferBuilder builder)
		{
			return default(Offset<GetTeamCardHelpsResponse>);
		}

		// Token: 0x060070D6 RID: 28886 RVA: 0x00023E1F File Offset: 0x0002201F
		public static void FinishGetTeamCardHelpsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamCardHelpsResponse> offset)
		{
		}

		// Token: 0x060070D7 RID: 28887 RVA: 0x00023E21 File Offset: 0x00022021
		public static void FinishSizePrefixedGetTeamCardHelpsResponseBuffer(FlatBufferBuilder builder, Offset<GetTeamCardHelpsResponse> offset)
		{
		}

		// Token: 0x04004018 RID: 16408
		private Table __p;
	}
}
