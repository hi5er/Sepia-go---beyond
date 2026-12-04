using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000222 RID: 546
	public class CharacterTaskUpdater
	{
		// Token: 0x060010D6 RID: 4310 RVA: 0x0004FBF0 File Offset: 0x0004DDF0
		public static CharacterTask Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterTask characterTask = new CharacterTask();
			if (obj.ContainsKey("ID"))
			{
				characterTask.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterTask.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("TaskBase"))
			{
				characterTask.TaskBase = TaskBaseUpdater.Convert(obj.GetSFSObject("TaskBase"));
			}
			if (obj.ContainsKey("Value"))
			{
				characterTask.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("IsReceive"))
			{
				characterTask.IsReceive = obj.GetInt("IsReceive");
			}
			if (obj.ContainsKey("OperateTime"))
			{
				characterTask.OperateTime = obj.GetUtfString("OperateTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterTask.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterTask.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterTask.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterTask.Effect = obj.GetInt("Effect");
			}
			return characterTask;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0004FD5C File Offset: 0x0004DF5C
		public static List<CharacterTask> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterTask> list = new List<CharacterTask>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterTask characterTask = CharacterTaskUpdater.Convert(ary.GetSFSObject(i));
				if (characterTask != null)
				{
					list.Add(characterTask);
				}
			}
			return list;
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0004FDAC File Offset: 0x0004DFAC
		public static bool Update(CharacterTask model, ISFSObject obj)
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
			if (obj.ContainsKey("CharacterID"))
			{
				flag = true;
				model.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("TaskBase"))
			{
				flag = true;
				model.TaskBase = TaskBaseUpdater.Convert(obj.GetSFSObject("TaskBase"));
			}
			if (obj.ContainsKey("Value"))
			{
				flag = true;
				model.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("IsReceive"))
			{
				flag = true;
				model.IsReceive = obj.GetInt("IsReceive");
			}
			if (obj.ContainsKey("OperateTime"))
			{
				flag = true;
				model.OperateTime = obj.GetUtfString("OperateTime");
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

		// Token: 0x060010D9 RID: 4313 RVA: 0x0004FF44 File Offset: 0x0004E144
		public static bool Update(List<CharacterTask> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterTask characterTask in list)
			{
				if (characterTask.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterTask);
						return true;
					}
					flag = true;
					return CharacterTaskUpdater.Update(characterTask, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterTaskUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x00050030 File Offset: 0x0004E230
		public static bool Update(List<CharacterTask> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterTaskUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
