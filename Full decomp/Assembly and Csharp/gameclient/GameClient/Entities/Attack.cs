using System;

namespace GameClient.Entities
{
	// Token: 0x020001E6 RID: 486
	public class Attack
	{
		// Token: 0x17000196 RID: 406
		// (get) Token: 0x06000BC8 RID: 3016 RVA: 0x00010848 File Offset: 0x0000EA48
		// (set) Token: 0x06000BC9 RID: 3017 RVA: 0x00010850 File Offset: 0x0000EA50
		public int ID { get; set; }

		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000BCA RID: 3018 RVA: 0x00010859 File Offset: 0x0000EA59
		// (set) Token: 0x06000BCB RID: 3019 RVA: 0x00010861 File Offset: 0x0000EA61
		public float Head { get; set; }

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000BCC RID: 3020 RVA: 0x0001086A File Offset: 0x0000EA6A
		// (set) Token: 0x06000BCD RID: 3021 RVA: 0x00010872 File Offset: 0x0000EA72
		public float Hand { get; set; }

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000BCE RID: 3022 RVA: 0x0001087B File Offset: 0x0000EA7B
		// (set) Token: 0x06000BCF RID: 3023 RVA: 0x00010883 File Offset: 0x0000EA83
		public float Body { get; set; }

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000BD0 RID: 3024 RVA: 0x0001088C File Offset: 0x0000EA8C
		// (set) Token: 0x06000BD1 RID: 3025 RVA: 0x00010894 File Offset: 0x0000EA94
		public float Leg { get; set; }

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000BD2 RID: 3026 RVA: 0x0001089D File Offset: 0x0000EA9D
		// (set) Token: 0x06000BD3 RID: 3027 RVA: 0x000108A5 File Offset: 0x0000EAA5
		public string AppendTime { get; set; }

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000BD4 RID: 3028 RVA: 0x000108AE File Offset: 0x0000EAAE
		// (set) Token: 0x06000BD5 RID: 3029 RVA: 0x000108B6 File Offset: 0x0000EAB6
		public string ModifyTime { get; set; }

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000BD6 RID: 3030 RVA: 0x000108BF File Offset: 0x0000EABF
		// (set) Token: 0x06000BD7 RID: 3031 RVA: 0x000108C7 File Offset: 0x0000EAC7
		public int Inure { get; set; }

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000BD8 RID: 3032 RVA: 0x000108D0 File Offset: 0x0000EAD0
		// (set) Token: 0x06000BD9 RID: 3033 RVA: 0x000108D8 File Offset: 0x0000EAD8
		public int Effect { get; set; }
	}
}
