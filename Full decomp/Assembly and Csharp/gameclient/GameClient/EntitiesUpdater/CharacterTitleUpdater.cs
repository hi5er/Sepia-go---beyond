using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000223 RID: 547
	public class CharacterTitleUpdater
	{
		// Token: 0x060010DC RID: 4316 RVA: 0x00050080 File Offset: 0x0004E280
		public static CharacterTitle Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterTitle characterTitle = new CharacterTitle();
			if (obj.ContainsKey("ID"))
			{
				characterTitle.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterTitle.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("TitleName"))
			{
				characterTitle.TitleName = obj.GetUtfString("TitleName");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterTitle.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterTitle.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterTitle.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterTitle.Effect = obj.GetInt("Effect");
			}
			return characterTitle;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x00050184 File Offset: 0x0004E384
		public static List<CharacterTitle> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterTitle> list = new List<CharacterTitle>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterTitle characterTitle = CharacterTitleUpdater.Convert(ary.GetSFSObject(i));
				if (characterTitle != null)
				{
					list.Add(characterTitle);
				}
			}
			return list;
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x000501D4 File Offset: 0x0004E3D4
		public static bool Update(CharacterTitle model, ISFSObject obj)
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
			if (obj.ContainsKey("TitleName"))
			{
				flag = true;
				model.TitleName = obj.GetUtfString("TitleName");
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

		// Token: 0x060010DF RID: 4319 RVA: 0x00050300 File Offset: 0x0004E500
		public static bool Update(List<CharacterTitle> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterTitle characterTitle in list)
			{
				if (characterTitle.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterTitle);
						return true;
					}
					flag = true;
					return CharacterTitleUpdater.Update(characterTitle, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterTitleUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x000503EC File Offset: 0x0004E5EC
		public static bool Update(List<CharacterTitle> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterTitleUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
