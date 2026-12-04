using System;
using System.Collections.Generic;
using GameClient.Entities;
using Sfs2X.Entities.Data;

namespace GameClient.EntitiesUpdater
{
	// Token: 0x02000220 RID: 544
	public class CharacterMailUpdater
	{
		// Token: 0x060010CA RID: 4298 RVA: 0x0004F1B0 File Offset: 0x0004D3B0
		public static CharacterMail Convert(ISFSObject obj)
		{
			if (obj == null)
			{
				return null;
			}
			CharacterMail characterMail = new CharacterMail();
			if (obj.ContainsKey("ID"))
			{
				characterMail.ID = obj.GetInt("ID");
			}
			if (obj.ContainsKey("CharacterID"))
			{
				characterMail.CharacterID = obj.GetInt("CharacterID");
			}
			if (obj.ContainsKey("Image"))
			{
				characterMail.Image = obj.GetInt("Image");
			}
			if (obj.ContainsKey("SendReceiveName"))
			{
				characterMail.SendReceiveName = obj.GetUtfString("SendReceiveName");
			}
			if (obj.ContainsKey("Title"))
			{
				characterMail.Title = obj.GetUtfString("Title");
			}
			if (obj.ContainsKey("Content"))
			{
				characterMail.Content = obj.GetUtfString("Content");
			}
			if (obj.ContainsKey("SendTime"))
			{
				characterMail.SendTime = obj.GetUtfString("SendTime");
			}
			if (obj.ContainsKey("DelTime"))
			{
				characterMail.DelTime = obj.GetUtfString("DelTime");
			}
			if (obj.ContainsKey("Read"))
			{
				characterMail.Read = obj.GetInt("Read");
			}
			if (obj.ContainsKey("AppendTime"))
			{
				characterMail.AppendTime = obj.GetUtfString("AppendTime");
			}
			if (obj.ContainsKey("ModifyTime"))
			{
				characterMail.ModifyTime = obj.GetUtfString("ModifyTime");
			}
			if (obj.ContainsKey("Inure"))
			{
				characterMail.Inure = obj.GetInt("Inure");
			}
			if (obj.ContainsKey("Effect"))
			{
				characterMail.Effect = obj.GetInt("Effect");
			}
			if (obj.ContainsKey("CharacterMailAttachments"))
			{
				characterMail.CharacterMailAttachmentsList = CharacterMailAttachmentsUpdater.Convert(obj.GetSFSArray("CharacterMailAttachments"));
			}
			return characterMail;
		}

		// Token: 0x060010CB RID: 4299 RVA: 0x0004F3A0 File Offset: 0x0004D5A0
		public static List<CharacterMail> Convert(ISFSArray ary)
		{
			if (ary == null)
			{
				return null;
			}
			List<CharacterMail> list = new List<CharacterMail>();
			for (int i = 0; i < ary.Count; i++)
			{
				CharacterMail characterMail = CharacterMailUpdater.Convert(ary.GetSFSObject(i));
				if (characterMail != null)
				{
					list.Add(characterMail);
				}
			}
			return list;
		}

		// Token: 0x060010CC RID: 4300 RVA: 0x0004F3F0 File Offset: 0x0004D5F0
		public static bool Update(CharacterMail model, ISFSObject obj)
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
			if (obj.ContainsKey("Image"))
			{
				flag = true;
				model.Image = obj.GetInt("Image");
			}
			if (obj.ContainsKey("SendReceiveName"))
			{
				flag = true;
				model.SendReceiveName = obj.GetUtfString("SendReceiveName");
			}
			if (obj.ContainsKey("Title"))
			{
				flag = true;
				model.Title = obj.GetUtfString("Title");
			}
			if (obj.ContainsKey("Content"))
			{
				flag = true;
				model.Content = obj.GetUtfString("Content");
			}
			if (obj.ContainsKey("SendTime"))
			{
				flag = true;
				model.SendTime = obj.GetUtfString("SendTime");
			}
			if (obj.ContainsKey("DelTime"))
			{
				flag = true;
				model.DelTime = obj.GetUtfString("DelTime");
			}
			if (obj.ContainsKey("Read"))
			{
				flag = true;
				model.Read = obj.GetInt("Read");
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
			if (obj.ContainsKey("CharacterMailAttachments"))
			{
				flag = true;
				if (model.CharacterMailAttachmentsList == null)
				{
					model.CharacterMailAttachmentsList = new List<CharacterMailAttachments>();
				}
				CharacterMailAttachmentsUpdater.Update(model.CharacterMailAttachmentsList, obj.GetSFSArray("CharacterMailAttachments"));
			}
			return flag;
		}

		// Token: 0x060010CD RID: 4301 RVA: 0x0004F62C File Offset: 0x0004D82C
		public static bool Update(List<CharacterMail> list, ISFSObject obj)
		{
			if (list == null || obj == null)
			{
				return false;
			}
			bool flag = false;
			foreach (CharacterMail characterMail in list)
			{
				if (characterMail.ID == obj.GetInt("ID"))
				{
					if (obj.ContainsKey("Inure") && obj.GetInt("Inure") == 0 && obj.ContainsKey("Effect") && obj.GetInt("Effect") == 0)
					{
						list.Remove(characterMail);
						return true;
					}
					flag = true;
					return CharacterMailUpdater.Update(characterMail, obj);
				}
			}
			if (!flag)
			{
				list.Add(CharacterMailUpdater.Convert(obj));
				return true;
			}
			return false;
		}

		// Token: 0x060010CE RID: 4302 RVA: 0x0004F718 File Offset: 0x0004D918
		public static bool Update(List<CharacterMail> list, ISFSArray ary)
		{
			if (list == null || ary == null || ary.Count == 0)
			{
				return false;
			}
			bool flag = false;
			for (int i = 0; i < ary.Size(); i++)
			{
				ISFSObject sfsobject = ary.GetSFSObject(i);
				flag = CharacterMailUpdater.Update(list, sfsobject);
			}
			return flag;
		}
	}
}
