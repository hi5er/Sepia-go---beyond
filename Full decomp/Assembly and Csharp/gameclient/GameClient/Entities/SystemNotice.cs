using System;

namespace GameClient.Entities
{
	// Token: 0x02000211 RID: 529
	public class SystemNotice
	{
		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001028 RID: 4136 RVA: 0x00012C13 File Offset: 0x00010E13
		// (set) Token: 0x06001029 RID: 4137 RVA: 0x00012C1B File Offset: 0x00010E1B
		public int ID { get; set; }

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x0600102A RID: 4138 RVA: 0x00012C24 File Offset: 0x00010E24
		// (set) Token: 0x0600102B RID: 4139 RVA: 0x00012C2C File Offset: 0x00010E2C
		public string Name { get; set; }

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00012C35 File Offset: 0x00010E35
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x00012C3D File Offset: 0x00010E3D
		public string Content { get; set; }

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x0600102E RID: 4142 RVA: 0x00012C46 File Offset: 0x00010E46
		// (set) Token: 0x0600102F RID: 4143 RVA: 0x00012C4E File Offset: 0x00010E4E
		public string StartTime { get; set; }

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001030 RID: 4144 RVA: 0x00012C57 File Offset: 0x00010E57
		// (set) Token: 0x06001031 RID: 4145 RVA: 0x00012C5F File Offset: 0x00010E5F
		public string EndTime { get; set; }

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001032 RID: 4146 RVA: 0x00012C68 File Offset: 0x00010E68
		// (set) Token: 0x06001033 RID: 4147 RVA: 0x00012C70 File Offset: 0x00010E70
		public int Interval { get; set; }

		// Token: 0x170003B7 RID: 951
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x00012C79 File Offset: 0x00010E79
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00012C81 File Offset: 0x00010E81
		public int Type { get; set; }

		// Token: 0x170003B8 RID: 952
		// (get) Token: 0x06001036 RID: 4150 RVA: 0x00012C8A File Offset: 0x00010E8A
		// (set) Token: 0x06001037 RID: 4151 RVA: 0x00012C92 File Offset: 0x00010E92
		public string AppendTime { get; set; }

		// Token: 0x170003B9 RID: 953
		// (get) Token: 0x06001038 RID: 4152 RVA: 0x00012C9B File Offset: 0x00010E9B
		// (set) Token: 0x06001039 RID: 4153 RVA: 0x00012CA3 File Offset: 0x00010EA3
		public string ModifyTime { get; set; }

		// Token: 0x170003BA RID: 954
		// (get) Token: 0x0600103A RID: 4154 RVA: 0x00012CAC File Offset: 0x00010EAC
		// (set) Token: 0x0600103B RID: 4155 RVA: 0x00012CB4 File Offset: 0x00010EB4
		public int Inure { get; set; }

		// Token: 0x170003BB RID: 955
		// (get) Token: 0x0600103C RID: 4156 RVA: 0x00012CBD File Offset: 0x00010EBD
		// (set) Token: 0x0600103D RID: 4157 RVA: 0x00012CC5 File Offset: 0x00010EC5
		public int Effect { get; set; }

		// Token: 0x170003BC RID: 956
		// (get) Token: 0x0600103E RID: 4158 RVA: 0x00012CCE File Offset: 0x00010ECE
		// (set) Token: 0x0600103F RID: 4159 RVA: 0x00012CD6 File Offset: 0x00010ED6
		public string ServerFlag { get; set; }
	}
}
