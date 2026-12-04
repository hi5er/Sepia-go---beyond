using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000219 RID: 537
	public class CharacterEventUpdater
	{
		// Token: 0x060010A0 RID: 4256 RVA: 0x0004D00C File Offset: 0x0004B20C
		public static CharacterEvent Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterEvent characterEvent = new CharacterEvent();
			if (obj.ContainsKey("ID"))
			{
				characterEvent.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterEvent.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("SourceID"))
			{
				characterEvent.SourceID = obj.GetInt("SourceID");
			}
			if (obj.ContainsKey("TargetID"))
			{
				characterEvent.TargetID = obj.GetInt("TargetID");
			}
			if (obj.ContainsKey("Desc"))
			{
				characterEvent.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Type"))
			{
				characterEvent.Type = obj.GetInt("Type");
			}
			if (obj.ContainsKey("Read"))
			{
				characterEvent.Read = obj.GetInt("Read");
			}
			if (obj.ContainsKey("DelTime"))
			{
				characterEvent.DelTime = obj.GetUtfString("DelTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterEvent.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterEvent.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterEvent.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterEvent.Effect = obj.GetInt("Effect");
			}
			return characterEvent;
		}

		// Token: 0x060010A1 RID: 4257 RVA: 0x0004D1B4 File Offset: 0x0004B3B4
		public static List<CharacterEvent> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterEvent> list = new List<CharacterEvent>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterEvent characterEvent = CharacterEventUpdater.Convert(ary.GetSFSObject(i));
				if (characterEvent != null)
				{
					list.Add(characterEvent);
				}
			}
			return list;
		}

		// Token: 0x060010A2 RID: 4258 RVA: 0x0004D204 File Offset: 0x0004B404
		public static bool Update(CharacterEvent model, ISFSObject obj)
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
			if (obj.ContainsKey("SourceID"))
			{
				flag = true;
				model.SourceID = obj.GetInt("SourceID");
			}
			if (obj.ContainsKey("TargetID"))
			{
				flag = true;
				model.TargetID = obj.GetInt("TargetID");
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
			if (obj.ContainsKey("Read"))
			{
				flag = true;
				model.Read = obj.GetInt("Read");
			}
			if (obj.ContainsKey("DelTime"))
			{
				flag = true;
				model.DelTime = obj.GetUtfString("DelTime");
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

		// Token: 0x060010A3 RID: 4259 RVA: 0x0004D3DC File Offset: 0x0004B5DC
		public static bool Update(List<CharacterEvent> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterEvent characterEvent in list)
			{
				if (characterEvent.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterEvent);
						return true;
					}
					flag = true;
					return CharacterEventUpdater.Update(characterEvent, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterEventUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010A4 RID: 4260 RVA: 0x0004D4C8 File Offset: 0x0004B6C8
		public static bool Update(List<CharacterEvent> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterEventUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
