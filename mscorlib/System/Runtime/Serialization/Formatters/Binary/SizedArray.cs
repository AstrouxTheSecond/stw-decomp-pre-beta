using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200044B RID: 1099
	[Token(Token = "0x200044B")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	internal sealed class SizedArray : ICloneable
	{
		// Token: 0x06002322 RID: 8994 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002322")]
		[Address(RVA = "0x35CDE0", Offset = "0x35C1E0", VA = "0x1035CDE0")]
		internal SizedArray()
		{
		}

		// Token: 0x06002323 RID: 8995 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002323")]
		[Address(RVA = "0x35CD80", Offset = "0x35C180", VA = "0x1035CD80")]
		internal SizedArray(int length)
		{
		}

		// Token: 0x06002324 RID: 8996 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002324")]
		[Address(RVA = "0x35CE40", Offset = "0x35C240", VA = "0x1035CE40")]
		private SizedArray(SizedArray sizedArray)
		{
		}

		// Token: 0x06002325 RID: 8997 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6002325")]
		[Address(RVA = "0x35CAD0", Offset = "0x35BED0", VA = "0x1035CAD0", Slot = "4")]
		public object Clone()
		{
			return null;
		}

		// Token: 0x170004B5 RID: 1205
		// (get) Token: 0x06002326 RID: 8998 RVA: 0x00002082 File Offset: 0x00000282
		// (set) Token: 0x06002327 RID: 8999 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170004B5")]
		internal object Item
		{
			[Token(Token = "0x6002326")]
			[Address(RVA = "0x35CEF0", Offset = "0x35C2F0", VA = "0x1035CEF0")]
			get
			{
				return null;
			}
			[Token(Token = "0x6002327")]
			[Address(RVA = "0x35CF50", Offset = "0x35C350", VA = "0x1035CF50")]
			set
			{
			}
		}

		// Token: 0x06002328 RID: 9000 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6002328")]
		[Address(RVA = "0x35CBA0", Offset = "0x35BFA0", VA = "0x1035CBA0")]
		internal void IncreaseCapacity(int index)
		{
		}

		// Token: 0x040014CC RID: 5324
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40014CC")]
		internal object[] objects;

		// Token: 0x040014CD RID: 5325
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40014CD")]
		internal object[] negObjects;
	}
}
