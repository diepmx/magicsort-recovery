using System;
using Google.FlatBuffers;
using magicsort.schemas.v1.common;

namespace magicsort.schemas.v1.liveops.task_station
{
	// Token: 0x02000CBE RID: 3262
	public struct TaskStationPlayerStage : IFlatbufferObject
	{
		// Token: 0x17001582 RID: 5506
		// (get) Token: 0x06007413 RID: 29715 RVA: 0x000243AF File Offset: 0x000225AF
		public ByteBuffer ByteBuffer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06007414 RID: 29716 RVA: 0x000243B2 File Offset: 0x000225B2
		public static void ValidateVersion()
		{
		}

		// Token: 0x06007415 RID: 29717 RVA: 0x0002CDCC File Offset: 0x0002AFCC
		public static TaskStationPlayerStage GetRootAsTaskStationPlayerStage(ByteBuffer _bb)
		{
			return default(TaskStationPlayerStage);
		}

		// Token: 0x06007416 RID: 29718 RVA: 0x0002CDE4 File Offset: 0x0002AFE4
		public static TaskStationPlayerStage GetRootAsTaskStationPlayerStage(ByteBuffer _bb, TaskStationPlayerStage obj)
		{
			return default(TaskStationPlayerStage);
		}

		// Token: 0x06007417 RID: 29719 RVA: 0x000243B4 File Offset: 0x000225B4
		public void __init(int _i, ByteBuffer _bb)
		{
		}

		// Token: 0x06007418 RID: 29720 RVA: 0x0002CDFC File Offset: 0x0002AFFC
		public TaskStationPlayerStage __assign(int _i, ByteBuffer _bb)
		{
			return default(TaskStationPlayerStage);
		}

		// Token: 0x17001583 RID: 5507
		// (get) Token: 0x06007419 RID: 29721 RVA: 0x000243B6 File Offset: 0x000225B6
		public int Id
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600741A RID: 29722 RVA: 0x0002CE14 File Offset: 0x0002B014
		public ClientRewardModel? Rewards(int j)
		{
			return null;
		}

		// Token: 0x17001584 RID: 5508
		// (get) Token: 0x0600741B RID: 29723 RVA: 0x000243B9 File Offset: 0x000225B9
		public int RewardsLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600741C RID: 29724 RVA: 0x0002CE2C File Offset: 0x0002B02C
		public Task? Tasks(int j)
		{
			return null;
		}

		// Token: 0x17001585 RID: 5509
		// (get) Token: 0x0600741D RID: 29725 RVA: 0x000243BC File Offset: 0x000225BC
		public int TasksLength
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600741E RID: 29726 RVA: 0x0002CE44 File Offset: 0x0002B044
		public static Offset<TaskStationPlayerStage> CreateTaskStationPlayerStage(FlatBufferBuilder builder, int id = 0, VectorOffset rewardsOffset = default(VectorOffset), VectorOffset tasksOffset = default(VectorOffset))
		{
			return default(Offset<TaskStationPlayerStage>);
		}

		// Token: 0x0600741F RID: 29727 RVA: 0x000243BF File Offset: 0x000225BF
		public static void StartTaskStationPlayerStage(FlatBufferBuilder builder)
		{
		}

		// Token: 0x06007420 RID: 29728 RVA: 0x000243C1 File Offset: 0x000225C1
		public static void AddId(FlatBufferBuilder builder, int id)
		{
		}

		// Token: 0x06007421 RID: 29729 RVA: 0x000243C3 File Offset: 0x000225C3
		public static void AddRewards(FlatBufferBuilder builder, VectorOffset rewardsOffset)
		{
		}

		// Token: 0x06007422 RID: 29730 RVA: 0x0002CE5C File Offset: 0x0002B05C
		public static VectorOffset CreateRewardsVector(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007423 RID: 29731 RVA: 0x0002CE74 File Offset: 0x0002B074
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, Offset<ClientRewardModel>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007424 RID: 29732 RVA: 0x0002CE8C File Offset: 0x0002B08C
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<ClientRewardModel>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007425 RID: 29733 RVA: 0x0002CEA4 File Offset: 0x0002B0A4
		public static VectorOffset CreateRewardsVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007426 RID: 29734 RVA: 0x000243C5 File Offset: 0x000225C5
		public static void StartRewardsVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x06007427 RID: 29735 RVA: 0x000243C7 File Offset: 0x000225C7
		public static void AddTasks(FlatBufferBuilder builder, VectorOffset tasksOffset)
		{
		}

		// Token: 0x06007428 RID: 29736 RVA: 0x0002CEBC File Offset: 0x0002B0BC
		public static VectorOffset CreateTasksVector(FlatBufferBuilder builder, Offset<Task>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x06007429 RID: 29737 RVA: 0x0002CED4 File Offset: 0x0002B0D4
		public static VectorOffset CreateTasksVectorBlock(FlatBufferBuilder builder, Offset<Task>[] data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600742A RID: 29738 RVA: 0x0002CEEC File Offset: 0x0002B0EC
		public static VectorOffset CreateTasksVectorBlock(FlatBufferBuilder builder, ArraySegment<Offset<Task>> data)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600742B RID: 29739 RVA: 0x0002CF04 File Offset: 0x0002B104
		public static VectorOffset CreateTasksVectorBlock(FlatBufferBuilder builder, IntPtr dataPtr, int sizeInBytes)
		{
			return default(VectorOffset);
		}

		// Token: 0x0600742C RID: 29740 RVA: 0x000243C9 File Offset: 0x000225C9
		public static void StartTasksVector(FlatBufferBuilder builder, int numElems)
		{
		}

		// Token: 0x0600742D RID: 29741 RVA: 0x0002CF1C File Offset: 0x0002B11C
		public static Offset<TaskStationPlayerStage> EndTaskStationPlayerStage(FlatBufferBuilder builder)
		{
			return default(Offset<TaskStationPlayerStage>);
		}

		// Token: 0x04004038 RID: 16440
		private Table __p;
	}
}
