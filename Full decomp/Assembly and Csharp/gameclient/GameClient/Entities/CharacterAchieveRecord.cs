using System;

namespace GameClient.Entities
{
	// Token: 0x020001EB RID: 491
	public class CharacterAchieveRecord
	{
		// Token: 0x170001ED RID: 493
		// (get) Token: 0x06000C7B RID: 3195 RVA: 0x00010E0F File Offset: 0x0000F00F
		// (set) Token: 0x06000C7C RID: 3196 RVA: 0x00010E17 File Offset: 0x0000F017
		public int ID { get; set; }

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x06000C7D RID: 3197 RVA: 0x00010E20 File Offset: 0x0000F020
		// (set) Token: 0x06000C7E RID: 3198 RVA: 0x00010E28 File Offset: 0x0000F028
		public int CharacterID { get; set; }

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x06000C7F RID: 3199 RVA: 0x00010E31 File Offset: 0x0000F031
		// (set) Token: 0x06000C80 RID: 3200 RVA: 0x00010E39 File Offset: 0x0000F039
		public string Desc { get; set; }

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x06000C81 RID: 3201 RVA: 0x00010E42 File Offset: 0x0000F042
		// (set) Token: 0x06000C82 RID: 3202 RVA: 0x00010E4A File Offset: 0x0000F04A
		public int Read { get; set; }

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x06000C83 RID: 3203 RVA: 0x00010E53 File Offset: 0x0000F053
		// (set) Token: 0x06000C84 RID: 3204 RVA: 0x00010E5B File Offset: 0x0000F05B
		public string Time { get; set; }

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00010E64 File Offset: 0x0000F064
		// (set) Token: 0x06000C86 RID: 3206 RVA: 0x00010E6C File Offset: 0x0000F06C
		public string DeleteTime { get; set; }

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x06000C87 RID: 3207 RVA: 0x00010E75 File Offset: 0x0000F075
		// (set) Token: 0x06000C88 RID: 3208 RVA: 0x00010E7D File Offset: 0x0000F07D
		public string AppendTime { get; set; }

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x06000C89 RID: 3209 RVA: 0x00010E86 File Offset: 0x0000F086
		// (set) Token: 0x06000C8A RID: 3210 RVA: 0x00010E8E File Offset: 0x0000F08E
		public string ModifyTime { get; set; }

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x06000C8B RID: 3211 RVA: 0x00010E97 File Offset: 0x0000F097
		// (set) Token: 0x06000C8C RID: 3212 RVA: 0x00010E9F File Offset: 0x0000F09F
		public int Inure { get; set; }

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x06000C8D RID: 3213 RVA: 0x00010EA8 File Offset: 0x0000F0A8
		// (set) Token: 0x06000C8E RID: 3214 RVA: 0x00010EB0 File Offset: 0x0000F0B0
		public int Effect { get; set; }
	}
}
