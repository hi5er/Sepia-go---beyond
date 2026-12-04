using System;

namespace GameClient.Entities
{
	// Token: 0x0200020F RID: 527
	public class Skill
	{
		// Token: 0x1700037F RID: 895
		// (get) Token: 0x06000FC2 RID: 4034 RVA: 0x000128C1 File Offset: 0x00010AC1
		// (set) Token: 0x06000FC3 RID: 4035 RVA: 0x000128C9 File Offset: 0x00010AC9
		public int ID { get; set; }

		// Token: 0x17000380 RID: 896
		// (get) Token: 0x06000FC4 RID: 4036 RVA: 0x000128D2 File Offset: 0x00010AD2
		// (set) Token: 0x06000FC5 RID: 4037 RVA: 0x000128DA File Offset: 0x00010ADA
		public string Name { get; set; }

		// Token: 0x17000381 RID: 897
		// (get) Token: 0x06000FC6 RID: 4038 RVA: 0x000128E3 File Offset: 0x00010AE3
		// (set) Token: 0x06000FC7 RID: 4039 RVA: 0x000128EB File Offset: 0x00010AEB
		public string Desc { get; set; }

		// Token: 0x17000382 RID: 898
		// (get) Token: 0x06000FC8 RID: 4040 RVA: 0x000128F4 File Offset: 0x00010AF4
		// (set) Token: 0x06000FC9 RID: 4041 RVA: 0x000128FC File Offset: 0x00010AFC
		public int SkillEnum { get; set; }

		// Token: 0x17000383 RID: 899
		// (get) Token: 0x06000FCA RID: 4042 RVA: 0x00012905 File Offset: 0x00010B05
		// (set) Token: 0x06000FCB RID: 4043 RVA: 0x0001290D File Offset: 0x00010B0D
		public int SkillType { get; set; }

		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000FCC RID: 4044 RVA: 0x00012916 File Offset: 0x00010B16
		// (set) Token: 0x06000FCD RID: 4045 RVA: 0x0001291E File Offset: 0x00010B1E
		public int CostType { get; set; }

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x06000FCE RID: 4046 RVA: 0x00012927 File Offset: 0x00010B27
		// (set) Token: 0x06000FCF RID: 4047 RVA: 0x0001292F File Offset: 0x00010B2F
		public int CostNum { get; set; }

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x06000FD0 RID: 4048 RVA: 0x00012938 File Offset: 0x00010B38
		// (set) Token: 0x06000FD1 RID: 4049 RVA: 0x00012940 File Offset: 0x00010B40
		public float CostTime { get; set; }

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000FD2 RID: 4050 RVA: 0x00012949 File Offset: 0x00010B49
		// (set) Token: 0x06000FD3 RID: 4051 RVA: 0x00012951 File Offset: 0x00010B51
		public float KeepTime { get; set; }

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000FD4 RID: 4052 RVA: 0x0001295A File Offset: 0x00010B5A
		// (set) Token: 0x06000FD5 RID: 4053 RVA: 0x00012962 File Offset: 0x00010B62
		public float EffectTime { get; set; }

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000FD6 RID: 4054 RVA: 0x0001296B File Offset: 0x00010B6B
		// (set) Token: 0x06000FD7 RID: 4055 RVA: 0x00012973 File Offset: 0x00010B73
		public float RollDamage { get; set; }

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000FD8 RID: 4056 RVA: 0x0001297C File Offset: 0x00010B7C
		// (set) Token: 0x06000FD9 RID: 4057 RVA: 0x00012984 File Offset: 0x00010B84
		public int BuffID { get; set; }

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000FDA RID: 4058 RVA: 0x0001298D File Offset: 0x00010B8D
		// (set) Token: 0x06000FDB RID: 4059 RVA: 0x00012995 File Offset: 0x00010B95
		public int RangeL { get; set; }

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000FDC RID: 4060 RVA: 0x0001299E File Offset: 0x00010B9E
		// (set) Token: 0x06000FDD RID: 4061 RVA: 0x000129A6 File Offset: 0x00010BA6
		public int RangeW { get; set; }

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x06000FDE RID: 4062 RVA: 0x000129AF File Offset: 0x00010BAF
		// (set) Token: 0x06000FDF RID: 4063 RVA: 0x000129B7 File Offset: 0x00010BB7
		public int RangeH { get; set; }

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x06000FE0 RID: 4064 RVA: 0x000129C0 File Offset: 0x00010BC0
		// (set) Token: 0x06000FE1 RID: 4065 RVA: 0x000129C8 File Offset: 0x00010BC8
		public int FloatType { get; set; }

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x06000FE2 RID: 4066 RVA: 0x000129D1 File Offset: 0x00010BD1
		// (set) Token: 0x06000FE3 RID: 4067 RVA: 0x000129D9 File Offset: 0x00010BD9
		public string FloatRang { get; set; }

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000FE4 RID: 4068 RVA: 0x000129E2 File Offset: 0x00010BE2
		// (set) Token: 0x06000FE5 RID: 4069 RVA: 0x000129EA File Offset: 0x00010BEA
		public int SkillIcon { get; set; }

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000FE6 RID: 4070 RVA: 0x000129F3 File Offset: 0x00010BF3
		// (set) Token: 0x06000FE7 RID: 4071 RVA: 0x000129FB File Offset: 0x00010BFB
		public int SkillEffect1 { get; set; }

		// Token: 0x17000392 RID: 914
		// (get) Token: 0x06000FE8 RID: 4072 RVA: 0x00012A04 File Offset: 0x00010C04
		// (set) Token: 0x06000FE9 RID: 4073 RVA: 0x00012A0C File Offset: 0x00010C0C
		public int SkillEffect2 { get; set; }

		// Token: 0x17000393 RID: 915
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00012A15 File Offset: 0x00010C15
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00012A1D File Offset: 0x00010C1D
		public int SkillEffect3 { get; set; }

		// Token: 0x17000394 RID: 916
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00012A26 File Offset: 0x00010C26
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00012A2E File Offset: 0x00010C2E
		public string AppendTime { get; set; }

		// Token: 0x17000395 RID: 917
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x00012A37 File Offset: 0x00010C37
		// (set) Token: 0x06000FEF RID: 4079 RVA: 0x00012A3F File Offset: 0x00010C3F
		public string ModifyTime { get; set; }

		// Token: 0x17000396 RID: 918
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x00012A48 File Offset: 0x00010C48
		// (set) Token: 0x06000FF1 RID: 4081 RVA: 0x00012A50 File Offset: 0x00010C50
		public int Inure { get; set; }

		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x00012A59 File Offset: 0x00010C59
		// (set) Token: 0x06000FF3 RID: 4083 RVA: 0x00012A61 File Offset: 0x00010C61
		public int Effect { get; set; }
	}
}
