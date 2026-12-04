using System;

namespace GameClient.Entities
{
	// Token: 0x020001EC RID: 492
	public class CharacterEquip
	{
		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x06000C90 RID: 3216 RVA: 0x00010EB9 File Offset: 0x0000F0B9
		// (set) Token: 0x06000C91 RID: 3217 RVA: 0x00010EC1 File Offset: 0x0000F0C1
		public int ID { get; set; }

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x06000C92 RID: 3218 RVA: 0x00010ECA File Offset: 0x0000F0CA
		// (set) Token: 0x06000C93 RID: 3219 RVA: 0x00010ED2 File Offset: 0x0000F0D2
		public int CharacterID { get; set; }

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x06000C94 RID: 3220 RVA: 0x00010EDB File Offset: 0x0000F0DB
		// (set) Token: 0x06000C95 RID: 3221 RVA: 0x00010EE3 File Offset: 0x0000F0E3
		public int EquipID { get; set; }

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x06000C96 RID: 3222 RVA: 0x00010EEC File Offset: 0x0000F0EC
		// (set) Token: 0x06000C97 RID: 3223 RVA: 0x00010EF4 File Offset: 0x0000F0F4
		public int Type { get; set; }

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x06000C98 RID: 3224 RVA: 0x00010EFD File Offset: 0x0000F0FD
		// (set) Token: 0x06000C99 RID: 3225 RVA: 0x00010F05 File Offset: 0x0000F105
		public string AppendTime { get; set; }

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x06000C9A RID: 3226 RVA: 0x00010F0E File Offset: 0x0000F10E
		// (set) Token: 0x06000C9B RID: 3227 RVA: 0x00010F16 File Offset: 0x0000F116
		public string ModifyTime { get; set; }

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x06000C9C RID: 3228 RVA: 0x00010F1F File Offset: 0x0000F11F
		// (set) Token: 0x06000C9D RID: 3229 RVA: 0x00010F27 File Offset: 0x0000F127
		public int Inure { get; set; }

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x06000C9E RID: 3230 RVA: 0x00010F30 File Offset: 0x0000F130
		// (set) Token: 0x06000C9F RID: 3231 RVA: 0x00010F38 File Offset: 0x0000F138
		public int Effect { get; set; }
	}
}
