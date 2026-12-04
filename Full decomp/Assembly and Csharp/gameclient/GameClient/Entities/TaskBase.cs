using System;

namespace GameClient.Entities
{
	// Token: 0x02000212 RID: 530
	public class TaskBase
	{
		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06001041 RID: 4161 RVA: 0x00012CDF File Offset: 0x00010EDF
		// (set) Token: 0x06001042 RID: 4162 RVA: 0x00012CE7 File Offset: 0x00010EE7
		public int ID { get; set; }

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06001043 RID: 4163 RVA: 0x00012CF0 File Offset: 0x00010EF0
		// (set) Token: 0x06001044 RID: 4164 RVA: 0x00012CF8 File Offset: 0x00010EF8
		public string Index { get; set; }

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06001045 RID: 4165 RVA: 0x00012D01 File Offset: 0x00010F01
		// (set) Token: 0x06001046 RID: 4166 RVA: 0x00012D09 File Offset: 0x00010F09
		public string Name { get; set; }

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x06001047 RID: 4167 RVA: 0x00012D12 File Offset: 0x00010F12
		// (set) Token: 0x06001048 RID: 4168 RVA: 0x00012D1A File Offset: 0x00010F1A
		public string Desc { get; set; }

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x06001049 RID: 4169 RVA: 0x00012D23 File Offset: 0x00010F23
		// (set) Token: 0x0600104A RID: 4170 RVA: 0x00012D2B File Offset: 0x00010F2B
		public string Icon { get; set; }

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600104B RID: 4171 RVA: 0x00012D34 File Offset: 0x00010F34
		// (set) Token: 0x0600104C RID: 4172 RVA: 0x00012D3C File Offset: 0x00010F3C
		public int Grade { get; set; }

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x0600104D RID: 4173 RVA: 0x00012D45 File Offset: 0x00010F45
		// (set) Token: 0x0600104E RID: 4174 RVA: 0x00012D4D File Offset: 0x00010F4D
		public int Type { get; set; }

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x0600104F RID: 4175 RVA: 0x00012D56 File Offset: 0x00010F56
		// (set) Token: 0x06001050 RID: 4176 RVA: 0x00012D5E File Offset: 0x00010F5E
		public int Value { get; set; }

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x06001051 RID: 4177 RVA: 0x00012D67 File Offset: 0x00010F67
		// (set) Token: 0x06001052 RID: 4178 RVA: 0x00012D6F File Offset: 0x00010F6F
		public int Liveness { get; set; }

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x06001053 RID: 4179 RVA: 0x00012D78 File Offset: 0x00010F78
		// (set) Token: 0x06001054 RID: 4180 RVA: 0x00012D80 File Offset: 0x00010F80
		public int Exp { get; set; }

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x06001055 RID: 4181 RVA: 0x00012D89 File Offset: 0x00010F89
		// (set) Token: 0x06001056 RID: 4182 RVA: 0x00012D91 File Offset: 0x00010F91
		public int RewardType1 { get; set; }

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x00012D9A File Offset: 0x00010F9A
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x00012DA2 File Offset: 0x00010FA2
		public int RewardParam1 { get; set; }

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x00012DAB File Offset: 0x00010FAB
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x00012DB3 File Offset: 0x00010FB3
		public int RewardValue1 { get; set; }

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x00012DBC File Offset: 0x00010FBC
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x00012DC4 File Offset: 0x00010FC4
		public int RewardType2 { get; set; }

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x00012DCD File Offset: 0x00010FCD
		// (set) Token: 0x0600105E RID: 4190 RVA: 0x00012DD5 File Offset: 0x00010FD5
		public int RewardParam2 { get; set; }

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x0600105F RID: 4191 RVA: 0x00012DDE File Offset: 0x00010FDE
		// (set) Token: 0x06001060 RID: 4192 RVA: 0x00012DE6 File Offset: 0x00010FE6
		public int RewardValue2 { get; set; }

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06001061 RID: 4193 RVA: 0x00012DEF File Offset: 0x00010FEF
		// (set) Token: 0x06001062 RID: 4194 RVA: 0x00012DF7 File Offset: 0x00010FF7
		public string AppendTime { get; set; }

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06001063 RID: 4195 RVA: 0x00012E00 File Offset: 0x00011000
		// (set) Token: 0x06001064 RID: 4196 RVA: 0x00012E08 File Offset: 0x00011008
		public string ModifyTime { get; set; }

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06001065 RID: 4197 RVA: 0x00012E11 File Offset: 0x00011011
		// (set) Token: 0x06001066 RID: 4198 RVA: 0x00012E19 File Offset: 0x00011019
		public int Inure { get; set; }

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06001067 RID: 4199 RVA: 0x00012E22 File Offset: 0x00011022
		// (set) Token: 0x06001068 RID: 4200 RVA: 0x00012E2A File Offset: 0x0001102A
		public int Effect { get; set; }
	}
}
