using System;

namespace GameClient.Entities
{
	// Token: 0x020001EA RID: 490
	public class CharacterAchieve
	{
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00010D54 File Offset: 0x0000EF54
		// (set) Token: 0x06000C65 RID: 3173 RVA: 0x00010D5C File Offset: 0x0000EF5C
		public int ID { get; set; }

		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00010D65 File Offset: 0x0000EF65
		// (set) Token: 0x06000C67 RID: 3175 RVA: 0x00010D6D File Offset: 0x0000EF6D
		public int CharacterID { get; set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000C68 RID: 3176 RVA: 0x00010D76 File Offset: 0x0000EF76
		// (set) Token: 0x06000C69 RID: 3177 RVA: 0x00010D7E File Offset: 0x0000EF7E
		public AchieveBase AchieveBase { get; set; }

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000C6A RID: 3178 RVA: 0x00010D87 File Offset: 0x0000EF87
		// (set) Token: 0x06000C6B RID: 3179 RVA: 0x00010D8F File Offset: 0x0000EF8F
		public int AchieveType { get; set; }

		// Token: 0x170001E6 RID: 486
		// (get) Token: 0x06000C6C RID: 3180 RVA: 0x00010D98 File Offset: 0x0000EF98
		// (set) Token: 0x06000C6D RID: 3181 RVA: 0x00010DA0 File Offset: 0x0000EFA0
		public int Value { get; set; }

		// Token: 0x170001E7 RID: 487
		// (get) Token: 0x06000C6E RID: 3182 RVA: 0x00010DA9 File Offset: 0x0000EFA9
		// (set) Token: 0x06000C6F RID: 3183 RVA: 0x00010DB1 File Offset: 0x0000EFB1
		public string CompleteTime { get; set; }

		// Token: 0x170001E8 RID: 488
		// (get) Token: 0x06000C70 RID: 3184 RVA: 0x00010DBA File Offset: 0x0000EFBA
		// (set) Token: 0x06000C71 RID: 3185 RVA: 0x00010DC2 File Offset: 0x0000EFC2
		public int Extract { get; set; }

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x06000C72 RID: 3186 RVA: 0x00010DCB File Offset: 0x0000EFCB
		// (set) Token: 0x06000C73 RID: 3187 RVA: 0x00010DD3 File Offset: 0x0000EFD3
		public string AppendTime { get; set; }

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x06000C74 RID: 3188 RVA: 0x00010DDC File Offset: 0x0000EFDC
		// (set) Token: 0x06000C75 RID: 3189 RVA: 0x00010DE4 File Offset: 0x0000EFE4
		public string ModifyTime { get; set; }

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x06000C76 RID: 3190 RVA: 0x00010DED File Offset: 0x0000EFED
		// (set) Token: 0x06000C77 RID: 3191 RVA: 0x00010DF5 File Offset: 0x0000EFF5
		public int Inure { get; set; }

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x06000C78 RID: 3192 RVA: 0x00010DFE File Offset: 0x0000EFFE
		// (set) Token: 0x06000C79 RID: 3193 RVA: 0x00010E06 File Offset: 0x0000F006
		public int Effect { get; set; }
	}
}
