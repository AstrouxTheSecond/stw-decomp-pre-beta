using System;
using System.Runtime.InteropServices;
using Cpp2IlInjected;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000089 RID: 137
	[Token(Token = "0x2000089")]
	[RequiredByNativeCode]
	[Attribute(Name = "NativeHeaderAttribute", RVA = "0x7430", Offset = "0x6830")]
	[StructLayout(0)]
	public class Gradient : IEquatable<Gradient>
	{
		// Token: 0x0600038B RID: 907 RVA: 0x00003BD0 File Offset: 0x00001DD0
		[Token(Token = "0x600038B")]
		[Address(RVA = "0xA93810", Offset = "0xA92C10", VA = "0x10A93810")]
		[FreeFunction]
		private static IntPtr Init()
		{
			return 0;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038C")]
		[Address(RVA = "0xA93580", Offset = "0xA92980", VA = "0x10A93580")]
		[FreeFunction]
		private void Cleanup()
		{
		}

		// Token: 0x0600038D RID: 909 RVA: 0x00003BE8 File Offset: 0x00001DE8
		[Token(Token = "0x600038D")]
		[Address(RVA = "0xA93830", Offset = "0xA92C30", VA = "0x10A93830")]
		[FreeFunction]
		private bool Internal_Equals(IntPtr other)
		{
			return default(bool);
		}

		// Token: 0x0600038E RID: 910 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038E")]
		[Address(RVA = "0xA93860", Offset = "0xA92C60", VA = "0x10A93860")]
		[RequiredByNativeCode]
		public Gradient()
		{
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600038F")]
		[Address(RVA = "0xA93750", Offset = "0xA92B50", VA = "0x10A93750", Slot = "1")]
		protected override void Finalize()
		{
		}

		// Token: 0x06000390 RID: 912 RVA: 0x00003C00 File Offset: 0x00001E00
		[Token(Token = "0x6000390")]
		[Address(RVA = "0xA935B0", Offset = "0xA929B0", VA = "0x10A935B0", Slot = "0")]
		public override bool Equals(object o)
		{
			return default(bool);
		}

		// Token: 0x06000391 RID: 913 RVA: 0x00003C18 File Offset: 0x00001E18
		[Token(Token = "0x6000391")]
		[Address(RVA = "0xA936C0", Offset = "0xA92AC0", VA = "0x10A936C0", Slot = "4")]
		public bool Equals(Gradient other)
		{
			return default(bool);
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00003C30 File Offset: 0x00001E30
		[Token(Token = "0x6000392")]
		[Address(RVA = "0x8811A0", Offset = "0x8805A0", VA = "0x108811A0", Slot = "2")]
		public override int GetHashCode()
		{
			return 0;
		}

		// Token: 0x04000300 RID: 768
		[Cpp2IlInjected.FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4000300")]
		internal IntPtr m_Ptr;
	}
}
