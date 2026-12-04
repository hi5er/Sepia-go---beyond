using System;

namespace GameClient.Entities
{
	// Token: 0x020001ED RID: 493
	public class CharacterEvent
	{
		// Token: 0x170001FF RID: 511
		// (get) Token: 0x06000CA1 RID: 3233 RVA: 0x00010F41 File Offset: 0x0000F141
		// (set) Token: 0x06000CA2 RID: 3234 RVA: 0x00010F49 File Offset: 0x0000F149
		public int ID { get; set; }

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x06000CA3 RID: 3235 RVA: 0x00010F52 File Offset: 0x0000F152
		// (set) Token: 0x06000CA4 RID: 3236 RVA: 0x00010F5A File Offset: 0x0000F15A
		public int CharacterID { get; set; }

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000CA5 RID: 3237 RVA: 0x00010F63 File Offset: 0x0000F163
		// (set) Token: 0x06000CA6 RID: 3238 RVA: 0x00010F6B File Offset: 0x0000F16B
		public int SourceID { get; set; }

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x06000CA7 RID: 3239 RVA: 0x00010F74 File Offset: 0x0000F174
		// (set) Token: 0x06000CA8 RID: 3240 RVA: 0x00010F7C File Offset: 0x0000F17C
		public int TargetID { get; set; }

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x06000CA9 RID: 3241 RVA: 0x00010F85 File Offset: 0x0000F185
		// (set) Token: 0x06000CAA RID: 3242 RVA: 0x00010F8D File Offset: 0x0000F18D
		public string Desc { get; set; }

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x06000CAB RID: 3243 RVA: 0x00010F96 File Offset: 0x0000F196
		// (set) Token: 0x06000CAC RID: 3244 RVA: 0x00010F9E File Offset: 0x0000F19E
		public int Type { get; set; }

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000CAD RID: 3245 RVA: 0x00010FA7 File Offset: 0x0000F1A7
		// (set) Token: 0x06000CAE RID: 3246 RVA: 0x00010FAF File Offset: 0x0000F1AF
		public int Read { get; set; }

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000CAF RID: 3247 RVA: 0x00010FB8 File Offset: 0x0000F1B8
		// (set) Token: 0x06000CB0 RID: 3248 RVA: 0x00010FC0 File Offset: 0x0000F1C0
		public string DelTime { get; set; }

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000CB1 RID: 3249 RVA: 0x00010FC9 File Offset: 0x0000F1C9
		// (set) Token: 0x06000CB2 RID: 3250 RVA: 0x00010FD1 File Offset: 0x0000F1D1
		public string AppendTime { get; set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000CB3 RID: 3251 RVA: 0x00010FDA File Offset: 0x0000F1DA
		// (set) Token: 0x06000CB4 RID: 3252 RVA: 0x00010FE2 File Offset: 0x0000F1E2
		public string ModifyTime { get; set; }

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000CB5 RID: 3253 RVA: 0x00010FEB File Offset: 0x0000F1EB
		// (set) Token: 0x06000CB6 RID: 3254 RVA: 0x00010FF3 File Offset: 0x0000F1F3
		public int Inure { get; set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x00010FFC File Offset: 0x0000F1FC
		// (set) Token: 0x06000CB8 RID: 3256 RVA: 0x00011004 File Offset: 0x0000F204
		public int Effect { get; set; }
	}
}
