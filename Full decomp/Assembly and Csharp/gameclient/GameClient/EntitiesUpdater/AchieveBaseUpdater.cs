using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000215 RID: 533
	public class AchieveBaseUpdater
	{
		// Token: 0x06001088 RID: 4232 RVA: 0x0004BA30 File Offset: 0x00049C30
		public static AchieveBase Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			AchieveBase achieveBase = new AchieveBase();
			if (obj.ContainsKey("ID"))
			{
				achieveBase.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("Name"))
			{
				achieveBase.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Desc"))
			{
				achieveBase.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Type"))
			{
				achieveBase.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("Level"))
			{
				achieveBase.Level = obj.GetInt("Level");
			}
			if (obj.ContainsKey("Icon"))
			{
				achieveBase.Icon = obj.GetInt("Icon");
			}
			if (obj.ContainsKey("NeedGrade"))
			{
				achieveBase.NeedGrade = obj.GetInt("NeedGrade");
			}
			if (obj.ContainsKey("Title"))
			{
				achieveBase.Title = obj.GetUtfString("Title");
			}
			if (obj.ContainsKey("Achievement"))
			{
				achieveBase.Achievement = obj.GetInt("Achievement");
			}
			if (obj.ContainsKey("ConditionType"))
			{
				achieveBase.ConditionType = obj.GetInt("ConditionType");
			}
			if (obj.ContainsKey("ConditionValue"))
			{
				achieveBase.ConditionValue = obj.GetInt("ConditionValue");
			}
			if (obj.ContainsKey("RewardType1"))
			{
				achieveBase.RewardType1 = obj.GetInt("RewardType1");
			}
			if (obj.ContainsKey("RewardParam1"))
			{
				achieveBase.RewardParam1 = obj.GetInt("RewardParam1");
			}
			if (obj.ContainsKey("RewardValue1"))
			{
				achieveBase.RewardValue1 = obj.GetInt("RewardValue1");
			}
			if (obj.ContainsKey("RewardType2"))
			{
				achieveBase.RewardType2 = obj.GetInt("RewardType2");
			}
			if (obj.ContainsKey("RewardParam2"))
			{
				achieveBase.RewardParam2 = obj.GetInt("RewardParam2");
			}
			if (obj.ContainsKey("RewardValue2"))
			{
				achieveBase.RewardValue2 = obj.GetInt("RewardValue2");
			}
			if (obj.ContainsKey("RewardType3"))
			{
				achieveBase.RewardType3 = obj.GetInt("RewardType3");
			}
			if (obj.ContainsKey("RewardParam3"))
			{
				achieveBase.RewardParam3 = obj.GetInt("RewardParam3");
			}
			if (obj.ContainsKey("RewardValue3"))
			{
				achieveBase.RewardValue3 = obj.GetInt("RewardValue3");
			}
			if (obj.ContainsKey("Record"))
			{
				achieveBase.Record = obj.GetInt("Record");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				achieveBase.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				achieveBase.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				achieveBase.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				achieveBase.Effect = obj.GetInt("Effect");
			}
			return achieveBase;
		}

		// Token: 0x06001089 RID: 4233 RVA: 0x0004BD88 File Offset: 0x00049F88
		public static List<AchieveBase> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<AchieveBase> list = new List<AchieveBase>();
			for (int i = 0; i < ary.Count; i++)
			{
				AchieveBase achieveBase = AchieveBaseUpdater.Convert(ary.GetSFSObject(i));
				if (achieveBase != null)
				{
					list.Add(achieveBase);
				}
			}
			return list;
		}

		// Token: 0x0600108A RID: 4234 RVA: 0x0004BDD8 File Offset: 0x00049FD8
		public static bool Update(AchieveBase model, ISFSObject obj)
		{
			if (model == null || obj == null || model.ID != obj.GetInt("ID"))
			{
				return false;
			}
			bool flag = false;
			if (obj.ContainsKey("ID"))
			{
				flag = true;
				model.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("Name"))
			{
				flag = true;
				model.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Desc"))
			{
				flag = true;
				model.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Type"))
			{
				flag = true;
				model.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("Level"))
			{
				flag = true;
				model.Level = obj.GetInt("Level");
			}
			if (obj.ContainsKey("Icon"))
			{
				flag = true;
				model.Icon = obj.GetInt("Icon");
			}
			if (obj.ContainsKey("NeedGrade"))
			{
				flag = true;
				model.NeedGrade = obj.GetInt("NeedGrade");
			}
			if (obj.ContainsKey("Title"))
			{
				flag = true;
				model.Title = obj.GetUtfString("Title");
			}
			if (obj.ContainsKey("Achievement"))
			{
				flag = true;
				model.Achievement = obj.GetInt("Achievement");
			}
			if (obj.ContainsKey("ConditionType"))
			{
				flag = true;
				model.ConditionType = obj.GetInt("ConditionType");
			}
			if (obj.ContainsKey("ConditionValue"))
			{
				flag = true;
				model.ConditionValue = obj.GetInt("ConditionValue");
			}
			if (obj.ContainsKey("RewardType1"))
			{
				flag = true;
				model.RewardType1 = obj.GetInt("RewardType1");
			}
			if (obj.ContainsKey("RewardParam1"))
			{
				flag = true;
				model.RewardParam1 = obj.GetInt("RewardParam1");
			}
			if (obj.ContainsKey("RewardValue1"))
			{
				flag = true;
				model.RewardValue1 = obj.GetInt("RewardValue1");
			}
			if (obj.ContainsKey("RewardType2"))
			{
				flag = true;
				model.RewardType2 = obj.GetInt("RewardType2");
			}
			if (obj.ContainsKey("RewardParam2"))
			{
				flag = true;
				model.RewardParam2 = obj.GetInt("RewardParam2");
			}
			if (obj.ContainsKey("RewardValue2"))
			{
				flag = true;
				model.RewardValue2 = obj.GetInt("RewardValue2");
			}
			if (obj.ContainsKey("RewardType3"))
			{
				flag = true;
				model.RewardType3 = obj.GetInt("RewardType3");
			}
			if (obj.ContainsKey("RewardParam3"))
			{
				flag = true;
				model.RewardParam3 = obj.GetInt("RewardParam3");
			}
			if (obj.ContainsKey("RewardValue3"))
			{
				flag = true;
				model.RewardValue3 = obj.GetInt("RewardValue3");
			}
			if (obj.ContainsKey("Record"))
			{
				flag = true;
				model.Record = obj.GetInt("Record");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				flag = true;
				model.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				flag = true;
				model.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				flag = true;
				model.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				flag = true;
				model.Effect = obj.GetInt("Effect");
			}
			return flag;
		}

		// Token: 0x0600108B RID: 4235 RVA: 0x0004C178 File Offset: 0x0004A378
		public static bool Update(List<AchieveBase> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (AchieveBase achieveBase in list)
			{
				if (achieveBase.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(achieveBase);
						return true;
					}
					flag = true;
					return AchieveBaseUpdater.Update(achieveBase, obj);
				}
			}
			if (!flag)
			{
				list.Add(AchieveBaseUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x0600108C RID: 4236 RVA: 0x0004C264 File Offset: 0x0004A464
		public static bool Update(List<AchieveBase> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = AchieveBaseUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
