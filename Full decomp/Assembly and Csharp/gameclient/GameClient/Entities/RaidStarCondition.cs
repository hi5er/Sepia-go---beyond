using System;

namespace GameClient.Entities
{
	// Token: 0x02000208 RID: 520
	public class RaidStarCondition
	{
		// Token: 0x17000348 RID: 840
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0001251A File Offset: 0x0001071A
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x00012522 File Offset: 0x00010722
		public int ID { get; set; }

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0001252B File Offset: 0x0001072B
		// (set) Token: 0x06000F50 RID: 3920 RVA: 0x00012533 File Offset: 0x00010733
		public int ConditionType { get; set; }

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000F51 RID: 3921 RVA: 0x0001253C File Offset: 0x0001073C
		// (set) Token: 0x06000F52 RID: 3922 RVA: 0x00012544 File Offset: 0x00010744
		public string ConditionDes { get; set; }

		// Token: 0x1700034B RID: 843
		// (get) Token: 0x06000F53 RID: 3923 RVA: 0x0001254D File Offset: 0x0001074D
		// (set) Token: 0x06000F54 RID: 3924 RVA: 0x00012555 File Offset: 0x00010755
		public int Parameter01 { get; set; }

		// Token: 0x1700034C RID: 844
		// (get) Token: 0x06000F55 RID: 3925 RVA: 0x0001255E File Offset: 0x0001075E
		// (set) Token: 0x06000F56 RID: 3926 RVA: 0x00012566 File Offset: 0x00010766
		public int Parameter02 { get; set; }

		// Token: 0x1700034D RID: 845
		// (get) Token: 0x06000F57 RID: 3927 RVA: 0x0001256F File Offset: 0x0001076F
		// (set) Token: 0x06000F58 RID: 3928 RVA: 0x00012577 File Offset: 0x00010777
		public int RewardCount { get; set; }

		// Token: 0x1700034E RID: 846
		// (get) Token: 0x06000F59 RID: 3929 RVA: 0x00012580 File Offset: 0x00010780
		// (set) Token: 0x06000F5A RID: 3930 RVA: 0x00012588 File Offset: 0x00010788
		public string AppendTime { get; set; }

		// Token: 0x1700034F RID: 847
		// (get) Token: 0x06000F5B RID: 3931 RVA: 0x00012591 File Offset: 0x00010791
		// (set) Token: 0x06000F5C RID: 3932 RVA: 0x00012599 File Offset: 0x00010799
		public string ModifyTime { get; set; }

		// Token: 0x17000350 RID: 848
		// (get) Token: 0x06000F5D RID: 3933 RVA: 0x000125A2 File Offset: 0x000107A2
		// (set) Token: 0x06000F5E RID: 3934 RVA: 0x000125AA File Offset: 0x000107AA
		public int Inure { get; set; }

		// Token: 0x17000351 RID: 849
		// (get) Token: 0x06000F5F RID: 3935 RVA: 0x000125B3 File Offset: 0x000107B3
		// (set) Token: 0x06000F60 RID: 3936 RVA: 0x000125BB File Offset: 0x000107BB
		public int Effect { get; set; }
	}
}
