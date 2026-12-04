using System;

namespace GameClient.Entities
{
	// Token: 0x0200020A RID: 522
	public class RoomInfo
	{
		// Token: 0x1700035C RID: 860
		// (get) Token: 0x06000F77 RID: 3959 RVA: 0x0001266E File Offset: 0x0001086E
		// (set) Token: 0x06000F78 RID: 3960 RVA: 0x00012676 File Offset: 0x00010876
		public int ID { get; set; }

		// Token: 0x1700035D RID: 861
		// (get) Token: 0x06000F79 RID: 3961 RVA: 0x0001267F File Offset: 0x0001087F
		// (set) Token: 0x06000F7A RID: 3962 RVA: 0x00012687 File Offset: 0x00010887
		public int GameOwnerId { get; set; }

		// Token: 0x1700035E RID: 862
		// (get) Token: 0x06000F7B RID: 3963 RVA: 0x00012690 File Offset: 0x00010890
		// (set) Token: 0x06000F7C RID: 3964 RVA: 0x00012698 File Offset: 0x00010898
		public int Num { get; set; }

		// Token: 0x1700035F RID: 863
		// (get) Token: 0x06000F7D RID: 3965 RVA: 0x000126A1 File Offset: 0x000108A1
		// (set) Token: 0x06000F7E RID: 3966 RVA: 0x000126A9 File Offset: 0x000108A9
		public string AppendTime { get; set; }

		// Token: 0x17000360 RID: 864
		// (get) Token: 0x06000F7F RID: 3967 RVA: 0x000126B2 File Offset: 0x000108B2
		// (set) Token: 0x06000F80 RID: 3968 RVA: 0x000126BA File Offset: 0x000108BA
		public string ModifyTime { get; set; }

		// Token: 0x17000361 RID: 865
		// (get) Token: 0x06000F81 RID: 3969 RVA: 0x000126C3 File Offset: 0x000108C3
		// (set) Token: 0x06000F82 RID: 3970 RVA: 0x000126CB File Offset: 0x000108CB
		public int Inure { get; set; }

		// Token: 0x17000362 RID: 866
		// (get) Token: 0x06000F83 RID: 3971 RVA: 0x000126D4 File Offset: 0x000108D4
		// (set) Token: 0x06000F84 RID: 3972 RVA: 0x000126DC File Offset: 0x000108DC
		public int Effect { get; set; }
	}
}
