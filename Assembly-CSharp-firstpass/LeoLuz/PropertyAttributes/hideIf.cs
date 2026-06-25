using System;
using System.Collections.Generic;
using Cpp2IlInjected;
using UnityEngine;

namespace LeoLuz.PropertyAttributes
{
	// Token: 0x0200000D RID: 13
	[Token(Token = "0x200000A")]
	public class hideIf : PropertyAttribute
	{
		// Token: 0x0600006F RID: 111 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600006B")]
		[Address(RVA = "0x1042AA0", Offset = "0x1041EA0", VA = "0x11042AA0")]
		public hideIf(string varToCheck, object ValueToCheck, bool drawNextInThisLine = true, bool readOnly = false, float labelWidth = 0f, float valueWidth = 0f)
		{
		}

		// Token: 0x06000070 RID: 112 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600006C")]
		[Address(RVA = "0x1042AF0", Offset = "0x1041EF0", VA = "0x11042AF0")]
		public hideIf(string varToCheck, object ValueToCheck, bool withMold)
		{
		}

		// Token: 0x06000071 RID: 113 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600006D")]
		[Address(RVA = "0x1042A20", Offset = "0x1041E20", VA = "0x11042A20")]
		public hideIf(string value, float labelWidth = 0f, float valueWidth = 0f)
		{
		}

		// Token: 0x06000072 RID: 114 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x600006E")]
		[Address(RVA = "0x1042A50", Offset = "0x1041E50", VA = "0x11042A50")]
		public hideIf(string varToCheck, object ValueToCheck, float labelWidth, float valueWidth, bool drawNextInThisLine = true, bool readOnly = false)
		{
		}

		// Token: 0x06000073 RID: 115 RVA: 0x00002504 File Offset: 0x00000704
		[Token(Token = "0x600006F")]
		[Address(RVA = "0x10429A0", Offset = "0x1041DA0", VA = "0x110429A0")]
		public bool CheckHided(object parent)
		{
			return default(bool);
		}

		// Token: 0x06000074 RID: 116 RVA: 0x00002066 File Offset: 0x00000266
		[Token(Token = "0x6000070")]
		[Address(RVA = "0x1042B20", Offset = "0x1041F20", VA = "0x11042B20")]
		public void hide(object prop, bool hided)
		{
		}

		// Token: 0x04000040 RID: 64
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400003A")]
		public string varName;

		// Token: 0x04000041 RID: 65
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x400003B")]
		public object value;

		// Token: 0x04000042 RID: 66
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x400003C")]
		public bool skipLine;

		// Token: 0x04000043 RID: 67
		[FieldOffset(Offset = "0x11")]
		[Token(Token = "0x400003D")]
		public bool readOnly;

		// Token: 0x04000044 RID: 68
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400003E")]
		public float labelWidth;

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x400003F")]
		public float valueWidth;

		// Token: 0x04000046 RID: 70
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x4000040")]
		public bool withMold;

		// Token: 0x04000047 RID: 71
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x4000041")]
		public IDictionary<object, bool> hideList;
	}
}
