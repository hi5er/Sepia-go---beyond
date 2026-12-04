using System;

namespace GameClient.Entities
{
	// Token: 0x020001E5 RID: 485
	public class ArtResource
	{
		// Token: 0x1700018F RID: 399
		// (get) Token: 0x06000BB9 RID: 3001 RVA: 0x000107D1 File Offset: 0x0000E9D1
		// (set) Token: 0x06000BBA RID: 3002 RVA: 0x000107D9 File Offset: 0x0000E9D9
		public int ID { get; set; }

		// Token: 0x17000190 RID: 400
		// (get) Token: 0x06000BBB RID: 3003 RVA: 0x000107E2 File Offset: 0x0000E9E2
		// (set) Token: 0x06000BBC RID: 3004 RVA: 0x000107EA File Offset: 0x0000E9EA
		public string Url { get; set; }

		// Token: 0x17000191 RID: 401
		// (get) Token: 0x06000BBD RID: 3005 RVA: 0x000107F3 File Offset: 0x0000E9F3
		// (set) Token: 0x06000BBE RID: 3006 RVA: 0x000107FB File Offset: 0x0000E9FB
		public string Param { get; set; }

		// Token: 0x17000192 RID: 402
		// (get) Token: 0x06000BBF RID: 3007 RVA: 0x00010804 File Offset: 0x0000EA04
		// (set) Token: 0x06000BC0 RID: 3008 RVA: 0x0001080C File Offset: 0x0000EA0C
		public string AppendTime { get; set; }

		// Token: 0x17000193 RID: 403
		// (get) Token: 0x06000BC1 RID: 3009 RVA: 0x00010815 File Offset: 0x0000EA15
		// (set) Token: 0x06000BC2 RID: 3010 RVA: 0x0001081D File Offset: 0x0000EA1D
		public string ModifyTime { get; set; }

		// Token: 0x17000194 RID: 404
		// (get) Token: 0x06000BC3 RID: 3011 RVA: 0x00010826 File Offset: 0x0000EA26
		// (set) Token: 0x06000BC4 RID: 3012 RVA: 0x0001082E File Offset: 0x0000EA2E
		public int Inure { get; set; }

		// Token: 0x17000195 RID: 405
		// (get) Token: 0x06000BC5 RID: 3013 RVA: 0x00010837 File Offset: 0x0000EA37
		// (set) Token: 0x06000BC6 RID: 3014 RVA: 0x0001083F File Offset: 0x0000EA3F
		public int Effect { get; set; }
	}
}
