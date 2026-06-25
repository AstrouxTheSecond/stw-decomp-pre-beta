using System;
using System.Runtime.CompilerServices;
using Cpp2IlInjected;

namespace System.Data
{
	// Token: 0x02000010 RID: 16
	[Token(Token = "0x2000010")]
	internal abstract class AutoIncrementValue
	{
		// Token: 0x17000037 RID: 55
		// (get) Token: 0x060000CB RID: 203 RVA: 0x00002504 File Offset: 0x00000704
		// (set) Token: 0x060000CC RID: 204 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x17000037")]
		internal bool Auto
		{
			[Token(Token = "0x60000CB")]
			[Address(RVA = "0x1F1ED0", Offset = "0x1F12D0", VA = "0x101F1ED0")]
			[CompilerGenerated]
			get
			{
				return default(bool);
			}
			[Token(Token = "0x60000CC")]
			[Address(RVA = "0x394360", Offset = "0x393760", VA = "0x10394360")]
			[CompilerGenerated]
			set
			{
			}
		}

		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000CD RID: 205
		// (set) Token: 0x060000CE RID: 206
		[Token(Token = "0x17000038")]
		internal abstract object Current { [Token(Token = "0x60000CD")] [Address(Slot = "4")] get; [Token(Token = "0x60000CE")] [Address(Slot = "5")] set; }

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000CF RID: 207
		// (set) Token: 0x060000D0 RID: 208
		[Token(Token = "0x17000039")]
		internal abstract long Seed { [Token(Token = "0x60000CF")] [Address(Slot = "6")] get; [Token(Token = "0x60000D0")] [Address(Slot = "7")] set; }

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000D1 RID: 209
		// (set) Token: 0x060000D2 RID: 210
		[Token(Token = "0x1700003A")]
		internal abstract long Step { [Token(Token = "0x60000D1")] [Address(Slot = "8")] get; [Token(Token = "0x60000D2")] [Address(Slot = "9")] set; }

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x060000D3 RID: 211
		[Token(Token = "0x1700003B")]
		internal abstract Type DataType { [Token(Token = "0x60000D3")] [Address(Slot = "10")] get; }

		// Token: 0x060000D4 RID: 212
		[Token(Token = "0x60000D4")]
		[Address(Slot = "11")]
		internal abstract void SetCurrent(object value, IFormatProvider formatProvider);

		// Token: 0x060000D5 RID: 213
		[Token(Token = "0x60000D5")]
		[Address(Slot = "12")]
		internal abstract void SetCurrentAndIncrement(object value);

		// Token: 0x060000D6 RID: 214
		[Token(Token = "0x60000D6")]
		[Address(Slot = "13")]
		internal abstract void MoveAfter();

		// Token: 0x060000D7 RID: 215 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60000D7")]
		[Address(RVA = "0x7B7260", Offset = "0x7B6660", VA = "0x107B7260")]
		internal AutoIncrementValue Clone()
		{
			return null;
		}

		// Token: 0x060000D8 RID: 216 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60000D8")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected AutoIncrementValue()
		{
		}

		// Token: 0x04000045 RID: 69
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000045")]
		[CompilerGenerated]
		private bool <Auto>k__BackingField;
	}
}
