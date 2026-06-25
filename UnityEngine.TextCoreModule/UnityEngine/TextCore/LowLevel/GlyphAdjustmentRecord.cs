using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000008 RID: 8
	[Token(Token = "0x2000008")]
	[UsedByNativeCode]
	[Serializable]
	public struct GlyphAdjustmentRecord
	{
		// Token: 0x17000027 RID: 39
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002474 File Offset: 0x00000674
		[Token(Token = "0x17000027")]
		public uint glyphIndex
		{
			[Token(Token = "0x600004B")]
			[Address(RVA = "0x306660", Offset = "0x305A60", VA = "0x10306660")]
			get
			{
				return 0U;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600004C RID: 76 RVA: 0x0000248C File Offset: 0x0000068C
		[Token(Token = "0x17000028")]
		public GlyphValueRecord glyphValueRecord
		{
			[Token(Token = "0x600004C")]
			[Address(RVA = "0x2AFEB0", Offset = "0x2AF2B0", VA = "0x102AFEB0")]
			get
			{
				return default(GlyphValueRecord);
			}
		}

		// Token: 0x0400002C RID: 44
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002C")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20A90", Offset = "0x1FE90")]
		private uint m_GlyphIndex;

		// Token: 0x0400002D RID: 45
		[FieldOffset(Offset = "0x4")]
		[Token(Token = "0x400002D")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20B00", Offset = "0x1FF00")]
		private GlyphValueRecord m_GlyphValueRecord;
	}
}
