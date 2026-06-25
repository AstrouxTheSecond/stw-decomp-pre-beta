using System;
using Cpp2IlInjected;
using UnityEngine;

namespace TMPro
{
	// Token: 0x02000090 RID: 144
	[Token(Token = "0x2000060")]
	public static class TMPro_EventManager
	{
		// Token: 0x0600055F RID: 1375 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EC")]
		[Address(RVA = "0x31D750", Offset = "0x31CB50", VA = "0x1031D750")]
		public static void ON_MATERIAL_PROPERTY_CHANGED(bool isChanged, Material mat)
		{
		}

		// Token: 0x06000560 RID: 1376 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004ED")]
		[Address(RVA = "0x31D6E0", Offset = "0x31CAE0", VA = "0x1031D6E0")]
		public static void ON_FONT_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj)
		{
		}

		// Token: 0x06000561 RID: 1377 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EE")]
		[Address(RVA = "0x31D820", Offset = "0x31CC20", VA = "0x1031D820")]
		public static void ON_SPRITE_ASSET_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj)
		{
		}

		// Token: 0x06000562 RID: 1378 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004EF")]
		[Address(RVA = "0x31D890", Offset = "0x31CC90", VA = "0x1031D890")]
		public static void ON_TEXTMESHPRO_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj)
		{
		}

		// Token: 0x06000563 RID: 1379 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F0")]
		[Address(RVA = "0x31D670", Offset = "0x31CA70", VA = "0x1031D670")]
		public static void ON_DRAG_AND_DROP_MATERIAL_CHANGED(GameObject sender, Material currentMaterial, Material newMaterial)
		{
		}

		// Token: 0x06000564 RID: 1380 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F1")]
		[Address(RVA = "0x31D9E0", Offset = "0x31CDE0", VA = "0x1031D9E0")]
		public static void ON_TEXT_STYLE_PROPERTY_CHANGED(bool isChanged)
		{
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F2")]
		[Address(RVA = "0x31D590", Offset = "0x31C990", VA = "0x1031D590")]
		public static void ON_COLOR_GRADIENT_PROPERTY_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F3")]
		[Address(RVA = "0x31D970", Offset = "0x31CD70", VA = "0x1031D970")]
		public static void ON_TEXT_CHANGED(UnityEngine.Object obj)
		{
		}

		// Token: 0x06000567 RID: 1383 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F4")]
		[Address(RVA = "0x31DA50", Offset = "0x31CE50", VA = "0x1031DA50")]
		public static void ON_TMP_SETTINGS_CHANGED()
		{
		}

		// Token: 0x06000568 RID: 1384 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F5")]
		[Address(RVA = "0x31D7C0", Offset = "0x31CBC0", VA = "0x1031D7C0")]
		public static void ON_RESOURCES_LOADED()
		{
		}

		// Token: 0x06000569 RID: 1385 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F6")]
		[Address(RVA = "0x31D900", Offset = "0x31CD00", VA = "0x1031D900")]
		public static void ON_TEXTMESHPRO_UGUI_PROPERTY_CHANGED(bool isChanged, UnityEngine.Object obj)
		{
		}

		// Token: 0x0600056A RID: 1386 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004F7")]
		[Address(RVA = "0x31D600", Offset = "0x31CA00", VA = "0x1031D600")]
		public static void ON_COMPUTE_DT_EVENT(object Sender, Compute_DT_EventArgs e)
		{
		}

		// Token: 0x0600056B RID: 1387 RVA: 0x00002050 File Offset: 0x00000250
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004F8")]
		[Address(RVA = "0x31DAB0", Offset = "0x31CEB0", VA = "0x1031DAB0")]
		static TMPro_EventManager()
		{
		}

		// Token: 0x04000515 RID: 1301
		[Token(Token = "0x4000480")]
		public static readonly FastAction<object, Compute_DT_EventArgs> COMPUTE_DT_EVENT;

		// Token: 0x04000516 RID: 1302
		[Token(Token = "0x4000481")]
		public static readonly FastAction<bool, Material> MATERIAL_PROPERTY_EVENT;

		// Token: 0x04000517 RID: 1303
		[Token(Token = "0x4000482")]
		public static readonly FastAction<bool, UnityEngine.Object> FONT_PROPERTY_EVENT;

		// Token: 0x04000518 RID: 1304
		[Token(Token = "0x4000483")]
		public static readonly FastAction<bool, UnityEngine.Object> SPRITE_ASSET_PROPERTY_EVENT;

		// Token: 0x04000519 RID: 1305
		[Token(Token = "0x4000484")]
		public static readonly FastAction<bool, UnityEngine.Object> TEXTMESHPRO_PROPERTY_EVENT;

		// Token: 0x0400051A RID: 1306
		[Token(Token = "0x4000485")]
		public static readonly FastAction<GameObject, Material, Material> DRAG_AND_DROP_MATERIAL_EVENT;

		// Token: 0x0400051B RID: 1307
		[Token(Token = "0x4000486")]
		public static readonly FastAction<bool> TEXT_STYLE_PROPERTY_EVENT;

		// Token: 0x0400051C RID: 1308
		[Token(Token = "0x4000487")]
		public static readonly FastAction<UnityEngine.Object> COLOR_GRADIENT_PROPERTY_EVENT;

		// Token: 0x0400051D RID: 1309
		[Token(Token = "0x4000488")]
		public static readonly FastAction TMP_SETTINGS_PROPERTY_EVENT;

		// Token: 0x0400051E RID: 1310
		[Token(Token = "0x4000489")]
		public static readonly FastAction RESOURCE_LOAD_EVENT;

		// Token: 0x0400051F RID: 1311
		[Token(Token = "0x400048A")]
		public static readonly FastAction<bool, UnityEngine.Object> TEXTMESHPRO_UGUI_PROPERTY_EVENT;

		// Token: 0x04000520 RID: 1312
		[Token(Token = "0x400048B")]
		public static readonly FastAction<UnityEngine.Object> TEXT_CHANGED_EVENT;
	}
}
