using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000216 RID: 534
	public class CharacterAchieveRecordUpdater
	{
		// Token: 0x0600108E RID: 4238 RVA: 0x0004C2B4 File Offset: 0x0004A4B4
		public static CharacterAchieveRecord Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterAchieveRecord characterAchieveRecord = new CharacterAchieveRecord();
			if (obj.ContainsKey("ID"))
			{
				characterAchieveRecord.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterAchieveRecord.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("Desc"))
			{
				characterAchieveRecord.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Read"))
			{
				characterAchieveRecord.Read = obj.GetInt("Read");
			}
			if (obj.ContainsKey("Time"))
			{
				characterAchieveRecord.Time = obj.GetUtfString("Time");
			}
			if (obj.ContainsKey("DeleteTime"))
			{
				characterAchieveRecord.DeleteTime = obj.GetUtfString("DeleteTime");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterAchieveRecord.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterAchieveRecord.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterAchieveRecord.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterAchieveRecord.Effect = obj.GetInt("Effect");
			}
			return characterAchieveRecord;
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x0004C41C File Offset: 0x0004A61C
		public static List<CharacterAchieveRecord> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterAchieveRecord> list = new List<CharacterAchieveRecord>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterAchieveRecord characterAchieveRecord = CharacterAchieveRecordUpdater.Convert(ary.GetSFSObject(i));
				if (characterAchieveRecord != null)
				{
					list.Add(characterAchieveRecord);
				}
			}
			return list;
		}

		// Token: 0x06001090 RID: 4240 RVA: 0x0004C46C File Offset: 0x0004A66C
		public static bool Update(CharacterAchieveRecord model, ISFSObject obj)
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
			if (obj.ContainsKey("Desc"))
			{
				flag = true;
				model.Desc = obj.GetUtfString("Desc");
			}
			if (obj.ContainsKey("Read"))
			{
				flag = true;
				model.Read = obj.GetInt("Read");
			}
			if (obj.ContainsKey("Time"))
			{
				flag = true;
				model.Time = obj.GetUtfString("Time");
			}
			if (obj.ContainsKey("DeleteTime"))
			{
				flag = true;
				model.DeleteTime = obj.GetUtfString("DeleteTime");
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

		// Token: 0x06001091 RID: 4241 RVA: 0x0004C600 File Offset: 0x0004A800
		public static bool Update(List<CharacterAchieveRecord> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterAchieveRecord characterAchieveRecord in list)
			{
				if (characterAchieveRecord.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterAchieveRecord);
						return true;
					}
					flag = true;
					return CharacterAchieveRecordUpdater.Update(characterAchieveRecord, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterAchieveRecordUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x06001092 RID: 4242 RVA: 0x0004C6EC File Offset: 0x0004A8EC
		public static bool Update(List<CharacterAchieveRecord> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterAchieveRecordUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
