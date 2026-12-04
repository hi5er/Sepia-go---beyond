using System;
using System.Collections.Generic;

namespace GameClient.Entities
{
	// Token: 0x020001F0 RID: 496
	public class CharacterHero
	{
		// Token: 0x17000226 RID: 550
		// (get) Token: 0x06000CF2 RID: 3314 RVA: 0x000111D8 File Offset: 0x0000F3D8
		// (set) Token: 0x06000CF3 RID: 3315 RVA: 0x000111E0 File Offset: 0x0000F3E0
		public int ID { get; set; }

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000CF4 RID: 3316 RVA: 0x000111E9 File Offset: 0x0000F3E9
		// (set) Token: 0x06000CF5 RID: 3317 RVA: 0x000111F1 File Offset: 0x0000F3F1
		public int CharacterID { get; set; }

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x06000CF6 RID: 3318 RVA: 0x000111FA File Offset: 0x0000F3FA
		// (set) Token: 0x06000CF7 RID: 3319 RVA: 0x00011202 File Offset: 0x0000F402
		public int HeroID { get; set; }

		// Token: 0x17000229 RID: 553
		// (get) Token: 0x06000CF8 RID: 3320 RVA: 0x0001120B File Offset: 0x0000F40B
		// (set) Token: 0x06000CF9 RID: 3321 RVA: 0x00011213 File Offset: 0x0000F413
		public string AppendTime { get; set; }

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000CFA RID: 3322 RVA: 0x0001121C File Offset: 0x0000F41C
		// (set) Token: 0x06000CFB RID: 3323 RVA: 0x00011224 File Offset: 0x0000F424
		public string ModifyTime { get; set; }

		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000CFC RID: 3324 RVA: 0x0001122D File Offset: 0x0000F42D
		// (set) Token: 0x06000CFD RID: 3325 RVA: 0x00011235 File Offset: 0x0000F435
		public int Inure { get; set; }

		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000CFE RID: 3326 RVA: 0x0001123E File Offset: 0x0000F43E
		// (set) Token: 0x06000CFF RID: 3327 RVA: 0x00011246 File Offset: 0x0000F446
		public int Effect { get; set; }

		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000D00 RID: 3328 RVA: 0x0001124F File Offset: 0x0000F44F
		// (set) Token: 0x06000D01 RID: 3329 RVA: 0x00011257 File Offset: 0x0000F457
		public List<CharacterHeroEquip> CharacterHeroEquipList { get; set; }
	}
}
