using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine.TextCore.LowLevel
{
	// Token: 0x02000009 RID: 9
	[Token(Token = "0x2000009")]
	[UsedByNativeCode]
	[Attribute(Name = "DebuggerDisplayAttribute", RVA = "0x20C00", Offset = "0x20000")]
	[Serializable]
	public struct GlyphPairAdjustmentRecord
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600004D RID: 77 RVA: 0x000024A4 File Offset: 0x000006A4
		[Token(Token = "0x17000029")]
		public GlyphAdjustmentRecord firstAdjustmentRecord
		{
			[Token(Token = "0x600004D")]
			[Address(RVA = "0x105AD70", Offset = "0x105A170", VA = "0x1105AD70")]
			get
			{
				return default(GlyphAdjustmentRecord);
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600004E RID: 78 RVA: 0x000024BC File Offset: 0x000006BC
		[Token(Token = "0x1700002A")]
		public GlyphAdjustmentRecord secondAdjustmentRecord
		{
			[Token(Token = "0x600004E")]
			[Address(RVA = "0x105AD90", Offset = "0x105A190", VA = "0x1105AD90")]
			get
			{
				return default(GlyphAdjustmentRecord);
			}
		}

		// Token: 0x0400002E RID: 46
		[FieldOffset(Offset = "0x0")]
		[Token(Token = "0x400002E")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20C40", Offset = "0x20040")]
		private GlyphAdjustmentRecord m_FirstAdjustmentRecord;

		// Token: 0x0400002F RID: 47
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x400002F")]
		[SerializeField]
		[Attribute(Name = "NativeNameAttribute", RVA = "0x20D20", Offset = "0x20120")]
		private GlyphAdjustmentRecord m_SecondAdjustmentRecord;

		// Token: 0x04000030 RID: 48
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x4000030")]
		[SerializeField]
		private FontFeatureLookupFlags m_FeatureLookupFlags;
	}
}
