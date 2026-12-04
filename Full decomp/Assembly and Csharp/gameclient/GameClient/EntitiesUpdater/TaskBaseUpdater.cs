using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000227 RID: 551
	public class TaskBaseUpdater
	{
		// Token: 0x060010F4 RID: 4340 RVA: 0x000520C8 File Offset: 0x000502C8
		public static TaskBase Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			TaskBase taskBase = new TaskBase();
			if (obj.ContainsKey("ID"))
			{
				taskBase.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("Index"))
			{
				taskBase.Index = obj.GetUtfString("Index");
			}
			if (obj.ContainsKey("Name"))
			{
				taskBase.Name = obj.GetUtfString("Name");
			}
			if (obj.ContainsKey("Desc"))
			{
				taskBase.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Icon"))
			{
				taskBase.Icon = obj.GetUtfString("Icon");
			}
			if (obj.ContainsKey("Grade"))
			{
				taskBase.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("Type"))
			{
				taskBase.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("Value"))
			{
				taskBase.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("Liveness"))
			{
				taskBase.Liveness = obj.GetInt("Liveness");
			}
			if (obj.ContainsKey("Exp"))
			{
				taskBase.Exp = obj.GetInt("Exp");
			}
			if (obj.ContainsKey("RewardType1"))
			{
				taskBase.RewardType1 = obj.GetInt("RewardType1");
			}
			if (obj.ContainsKey("RewardParam1"))
			{
				taskBase.RewardParam1 = obj.GetInt("RewardParam1");
			}
			if (obj.ContainsKey("RewardValue1"))
			{
				taskBase.RewardValue1 = obj.GetInt("RewardValue1");
			}
			if (obj.ContainsKey("RewardType2"))
			{
				taskBase.RewardType2 = obj.GetInt("RewardType2");
			}
			if (obj.ContainsKey("RewardParam2"))
			{
				taskBase.RewardParam2 = obj.GetInt("RewardParam2");
			}
			if (obj.ContainsKey("RewardValue2"))
			{
				taskBase.RewardValue2 = obj.GetInt("RewardValue2");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				taskBase.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				taskBase.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				taskBase.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				taskBase.Effect = obj.GetInt("Effect");
			}
			return taskBase;
		}

		// Token: 0x060010F5 RID: 4341 RVA: 0x00052378 File Offset: 0x00050578
		public static List<TaskBase> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<TaskBase> list = new List<TaskBase>();
			for (int i = 0; i < ary.Count; i++)
			{
				TaskBase taskBase = TaskBaseUpdater.Convert(ary.GetSFSObject(i));
				if (taskBase != null)
				{
					list.Add(taskBase);
				}
			}
			return list;
		}

		// Token: 0x060010F6 RID: 4342 RVA: 0x000523C8 File Offset: 0x000505C8
		public static bool Update(TaskBase model, ISFSObject obj)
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
			if (obj.ContainsKey("Index"))
			{
				flag = true;
				model.Index = obj.GetUtfString("Index");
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
			if (obj.ContainsKey("Icon"))
			{
				flag = true;
				model.Icon = obj.GetUtfString("Icon");
			}
			if (obj.ContainsKey("Grade"))
			{
				flag = true;
				model.Grade = obj.GetInt("Grade");
			}
			if (obj.ContainsKey("Type"))
			{
				flag = true;
				model.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("Value"))
			{
				flag = true;
				model.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("Liveness"))
			{
				flag = true;
				model.Liveness = obj.GetInt("Liveness");
			}
			if (obj.ContainsKey("Exp"))
			{
				flag = true;
				model.Exp = obj.GetInt("Exp");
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

		// Token: 0x060010F7 RID: 4343 RVA: 0x000526B8 File Offset: 0x000508B8
		public static bool Update(List<TaskBase> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (TaskBase taskBase in list)
			{
				if (taskBase.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(taskBase);
						return true;
					}
					flag = true;
					return TaskBaseUpdater.Update(taskBase, obj);
				}
			}
			if (!flag)
			{
				list.Add(TaskBaseUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010F8 RID: 4344 RVA: 0x000527A4 File Offset: 0x000509A4
		public static bool Update(List<TaskBase> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = TaskBaseUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
