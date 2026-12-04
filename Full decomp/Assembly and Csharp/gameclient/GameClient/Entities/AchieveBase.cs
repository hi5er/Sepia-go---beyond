using System;

namespace GameClient.Entities
{
	// Token: 0x020001E1 RID: 481
	public class AchieveBase
	{
		// Token: 0x17000156 RID: 342
		// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00010408 File Offset: 0x0000E608
		// (set) Token: 0x06000B44 RID: 2884 RVA: 0x00010410 File Offset: 0x0000E610
		public int ID { get; set; }

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x06000B45 RID: 2885 RVA: 0x00010419 File Offset: 0x0000E619
		// (set) Token: 0x06000B46 RID: 2886 RVA: 0x00010421 File Offset: 0x0000E621
		public string Name { get; set; }

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000B47 RID: 2887 RVA: 0x0001042A File Offset: 0x0000E62A
		// (set) Token: 0x06000B48 RID: 2888 RVA: 0x00010432 File Offset: 0x0000E632
		public string Desc { get; set; }

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000B49 RID: 2889 RVA: 0x0001043B File Offset: 0x0000E63B
		// (set) Token: 0x06000B4A RID: 2890 RVA: 0x00010443 File Offset: 0x0000E643
		public int Type { get; set; }

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000B4B RID: 2891 RVA: 0x0001044C File Offset: 0x0000E64C
		// (set) Token: 0x06000B4C RID: 2892 RVA: 0x00010454 File Offset: 0x0000E654
		public int Level { get; set; }

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000B4D RID: 2893 RVA: 0x0001045D File Offset: 0x0000E65D
		// (set) Token: 0x06000B4E RID: 2894 RVA: 0x00010465 File Offset: 0x0000E665
		public int Icon { get; set; }

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000B4F RID: 2895 RVA: 0x0001046E File Offset: 0x0000E66E
		// (set) Token: 0x06000B50 RID: 2896 RVA: 0x00010476 File Offset: 0x0000E676
		public int NeedGrade { get; set; }

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000B51 RID: 2897 RVA: 0x0001047F File Offset: 0x0000E67F
		// (set) Token: 0x06000B52 RID: 2898 RVA: 0x00010487 File Offset: 0x0000E687
		public string Title { get; set; }

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00010490 File Offset: 0x0000E690
		// (set) Token: 0x06000B54 RID: 2900 RVA: 0x00010498 File Offset: 0x0000E698
		public int Achievement { get; set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000B55 RID: 2901 RVA: 0x000104A1 File Offset: 0x0000E6A1
		// (set) Token: 0x06000B56 RID: 2902 RVA: 0x000104A9 File Offset: 0x0000E6A9
		public int ConditionType { get; set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000B57 RID: 2903 RVA: 0x000104B2 File Offset: 0x0000E6B2
		// (set) Token: 0x06000B58 RID: 2904 RVA: 0x000104BA File Offset: 0x0000E6BA
		public int ConditionValue { get; set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000B59 RID: 2905 RVA: 0x000104C3 File Offset: 0x0000E6C3
		// (set) Token: 0x06000B5A RID: 2906 RVA: 0x000104CB File Offset: 0x0000E6CB
		public int RewardType1 { get; set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000B5B RID: 2907 RVA: 0x000104D4 File Offset: 0x0000E6D4
		// (set) Token: 0x06000B5C RID: 2908 RVA: 0x000104DC File Offset: 0x0000E6DC
		public int RewardParam1 { get; set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000B5D RID: 2909 RVA: 0x000104E5 File Offset: 0x0000E6E5
		// (set) Token: 0x06000B5E RID: 2910 RVA: 0x000104ED File Offset: 0x0000E6ED
		public int RewardValue1 { get; set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000B5F RID: 2911 RVA: 0x000104F6 File Offset: 0x0000E6F6
		// (set) Token: 0x06000B60 RID: 2912 RVA: 0x000104FE File Offset: 0x0000E6FE
		public int RewardType2 { get; set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000B61 RID: 2913 RVA: 0x00010507 File Offset: 0x0000E707
		// (set) Token: 0x06000B62 RID: 2914 RVA: 0x0001050F File Offset: 0x0000E70F
		public int RewardParam2 { get; set; }

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000B63 RID: 2915 RVA: 0x00010518 File Offset: 0x0000E718
		// (set) Token: 0x06000B64 RID: 2916 RVA: 0x00010520 File Offset: 0x0000E720
		public int RewardValue2 { get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000B65 RID: 2917 RVA: 0x00010529 File Offset: 0x0000E729
		// (set) Token: 0x06000B66 RID: 2918 RVA: 0x00010531 File Offset: 0x0000E731
		public int RewardType3 { get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000B67 RID: 2919 RVA: 0x0001053A File Offset: 0x0000E73A
		// (set) Token: 0x06000B68 RID: 2920 RVA: 0x00010542 File Offset: 0x0000E742
		public int RewardParam3 { get; set; }

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000B69 RID: 2921 RVA: 0x0001054B File Offset: 0x0000E74B
		// (set) Token: 0x06000B6A RID: 2922 RVA: 0x00010553 File Offset: 0x0000E753
		public int RewardValue3 { get; set; }

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000B6B RID: 2923 RVA: 0x0001055C File Offset: 0x0000E75C
		// (set) Token: 0x06000B6C RID: 2924 RVA: 0x00010564 File Offset: 0x0000E764
		public int Record { get; set; }

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000B6D RID: 2925 RVA: 0x0001056D File Offset: 0x0000E76D
		// (set) Token: 0x06000B6E RID: 2926 RVA: 0x00010575 File Offset: 0x0000E775
		public string AppendTime { get; set; }

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000B6F RID: 2927 RVA: 0x0001057E File Offset: 0x0000E77E
		// (set) Token: 0x06000B70 RID: 2928 RVA: 0x00010586 File Offset: 0x0000E786
		public string ModifyTime { get; set; }

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x06000B71 RID: 2929 RVA: 0x0001058F File Offset: 0x0000E78F
		// (set) Token: 0x06000B72 RID: 2930 RVA: 0x00010597 File Offset: 0x0000E797
		public int Inure { get; set; }

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x06000B73 RID: 2931 RVA: 0x000105A0 File Offset: 0x0000E7A0
		// (set) Token: 0x06000B74 RID: 2932 RVA: 0x000105A8 File Offset: 0x0000E7A8
		public int Effect { get; set; }
	}
}
