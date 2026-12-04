using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x0200021F RID: 543
	public class CharacterMailAttachmentsUpdater
	{
		// Token: 0x060010C4 RID: 4292 RVA: 0x0004ED28 File Offset: 0x0004CF28
		public static CharacterMailAttachments Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterMailAttachments characterMailAttachments = new CharacterMailAttachments();
			if (obj.ContainsKey("ID"))
			{
				characterMailAttachments.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterMailID"))
			{
				characterMailAttachments.CharacterMailID = obj.GetInt("CharacterMailID");
			}
			if (obj.ContainsKey("ItemID"))
			{
				characterMailAttachments.ItemID = obj.GetInt("ItemID");
			}
			if (obj.ContainsKey("Time"))
			{
				characterMailAttachments.Time = obj.GetInt("Time");
			}
			if (obj.ContainsKey("Num"))
			{
				characterMailAttachments.Num = obj.GetInt("Num");
			}
			if (obj.ContainsKey("Extract"))
			{
				characterMailAttachments.Extract = obj.GetInt("Extract");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterMailAttachments.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterMailAttachments.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterMailAttachments.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterMailAttachments.Effect = obj.GetInt("Effect");
			}
			return characterMailAttachments;
		}

		// Token: 0x060010C5 RID: 4293 RVA: 0x0004EE90 File Offset: 0x0004D090
		public static List<CharacterMailAttachments> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterMailAttachments> list = new List<CharacterMailAttachments>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterMailAttachments characterMailAttachments = CharacterMailAttachmentsUpdater.Convert(ary.GetSFSObject(i));
				if (characterMailAttachments != null)
				{
					list.Add(characterMailAttachments);
				}
			}
			return list;
		}

		// Token: 0x060010C6 RID: 4294 RVA: 0x0004EEE0 File Offset: 0x0004D0E0
		public static bool Update(CharacterMailAttachments model, ISFSObject obj)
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
			if (obj.ContainsKey("CharacterMailID"))
			{
				flag = true;
				model.CharacterMailID = obj.GetInt("CharacterMailID");
			}
			if (obj.ContainsKey("ItemID"))
			{
				flag = true;
				model.ItemID = obj.GetInt("ItemID");
			}
			if (obj.ContainsKey("Time"))
			{
				flag = true;
				model.Time = obj.GetInt("Time");
			}
			if (obj.ContainsKey("Num"))
			{
				flag = true;
				model.Num = obj.GetInt("Num");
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

		// Token: 0x060010C7 RID: 4295 RVA: 0x0004F074 File Offset: 0x0004D274
		public static bool Update(List<CharacterMailAttachments> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterMailAttachments characterMailAttachments in list)
			{
				if (characterMailAttachments.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterMailAttachments);
						return true;
					}
					flag = true;
					return CharacterMailAttachmentsUpdater.Update(characterMailAttachments, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterMailAttachmentsUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x0004F160 File Offset: 0x0004D360
		public static bool Update(List<CharacterMailAttachments> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterMailAttachmentsUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
