using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000217 RID: 535
	public class CharacterAchieveUpdater
	{
		// Token: 0x06001094 RID: 4244 RVA: 0x0004C73C File Offset: 0x0004A93C
		public static CharacterAchieve Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterAchieve characterAchieve = new CharacterAchieve();
			if (obj.ContainsKey("ID"))
			{
				characterAchieve.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterAchieve.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("AchieveBase"))
			{
				characterAchieve.AchieveBase = AchieveBaseUpdater.Convert(obj.GetSFSObject("AchieveBase"));
			}
			if (obj.ContainsKey("AchieveType"))
			{
				characterAchieve.AchieveType = obj.GetInt("AchieveType");
			}
			if (obj.ContainsKey("Value"))
			{
				characterAchieve.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("CompleteTime"))
			{
				characterAchieve.CompleteTime = obj.GetUtfString("CompleteTime");
			}
			if (obj.ContainsKey("Extract"))
			{
				characterAchieve.Extract = obj.GetInt("Extract");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterAchieve.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterAchieve.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterAchieve.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterAchieve.Effect = obj.GetInt("Effect");
			}
			return characterAchieve;
		}

		// Token: 0x06001095 RID: 4245 RVA: 0x0004C8C8 File Offset: 0x0004AAC8
		public static List<CharacterAchieve> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterAchieve> list = new List<CharacterAchieve>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterAchieve characterAchieve = CharacterAchieveUpdater.Convert(ary.GetSFSObject(i));
				if (characterAchieve != null)
				{
					list.Add(characterAchieve);
				}
			}
			return list;
		}

		// Token: 0x06001096 RID: 4246 RVA: 0x0004C918 File Offset: 0x0004AB18
		public static bool Update(CharacterAchieve model, ISFSObject obj)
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
			if (obj.ContainsKey("AchieveBase"))
			{
				flag = true;
				model.AchieveBase = AchieveBaseUpdater.Convert(obj.GetSFSObject("AchieveBase"));
			}
			if (obj.ContainsKey("AchieveType"))
			{
				flag = true;
				model.AchieveType = obj.GetInt("AchieveType");
			}
			if (obj.ContainsKey("Value"))
			{
				flag = true;
				model.Value = obj.GetInt("Value");
			}
			if (obj.ContainsKey("CompleteTime"))
			{
				flag = true;
				model.CompleteTime = obj.GetUtfString("CompleteTime");
			}
			if (obj.ContainsKey("Extract"))
			{
				flag = true;
				model.Extract = obj.GetInt("Extract");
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

		// Token: 0x06001097 RID: 4247 RVA: 0x0004CAD4 File Offset: 0x0004ACD4
		public static bool Update(List<CharacterAchieve> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterAchieve characterAchieve in list)
			{
				if (characterAchieve.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterAchieve);
						return true;
					}
					flag = true;
					return CharacterAchieveUpdater.Update(characterAchieve, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterAchieveUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x06001098 RID: 4248 RVA: 0x0004CBC0 File Offset: 0x0004ADC0
		public static bool Update(List<CharacterAchieve> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterAchieveUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
