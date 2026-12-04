using System;

namespace GameClient.Entities
{
	// Token: 0x02000201 RID: 513
	public class LiveReward
	{
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x00011E87 File Offset: 0x00010087
		// (set) Token: 0x06000E81 RID: 3713 RVA: 0x00011E8F File Offset: 0x0001008F
		public int ID { get; set; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x00011E98 File Offset: 0x00010098
		// (set) Token: 0x06000E83 RID: 3715 RVA: 0x00011EA0 File Offset: 0x000100A0
		public int NeedLiveness { get; set; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000E84 RID: 3716 RVA: 0x00011EA9 File Offset: 0x000100A9
		// (set) Token: 0x06000E85 RID: 3717 RVA: 0x00011EB1 File Offset: 0x000100B1
		public string Rewards { get; set; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00011EBA File Offset: 0x000100BA
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00011EC2 File Offset: 0x000100C2
		public string AppendTime { get; set; }

		// Token: 0x170002E9 RID: 745
		// (get) Token: 0x06000E88 RID: 3720 RVA: 0x00011ECB File Offset: 0x000100CB
		// (set) Token: 0x06000E89 RID: 3721 RVA: 0x00011ED3 File Offset: 0x000100D3
		public string ModifyTime { get; set; }

		// Token: 0x170002EA RID: 746
		// (get) Token: 0x06000E8A RID: 3722 RVA: 0x00011EDC File Offset: 0x000100DC
		// (set) Token: 0x06000E8B RID: 3723 RVA: 0x00011EE4 File Offset: 0x000100E4
		public int Inure { get; set; }

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000E8C RID: 3724 RVA: 0x00011EED File Offset: 0x000100ED
		// (set) Token: 0x06000E8D RID: 3725 RVA: 0x00011EF5 File Offset: 0x000100F5
		public int Effect { get; set; }
	}
}
