using System;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>A dynamic call site base class. This type is used as a parameter type to the dynamic site targets.</summary>
	// Token: 0x02000243 RID: 579
	[Token(Token = "0x2000243")]
	public class CallSite
	{
		// Token: 0x06000AE2 RID: 2786 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AE2")]
		[Address(RVA = "0x1A6160", Offset = "0x1A5560", VA = "0x101A6160")]
		internal CallSite(CallSiteBinder binder)
		{
		}

		/// <summary>Class responsible for binding dynamic operations on the dynamic site.</summary>
		/// <returns>The <see cref="T:System.Runtime.CompilerServices.CallSiteBinder" /> object responsible for binding dynamic operations.</returns>
		// Token: 0x17000244 RID: 580
		// (get) Token: 0x06000AE3 RID: 2787 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000244")]
		public CallSiteBinder Binder
		{
			[Token(Token = "0x6000AE3")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0")]
			get
			{
				return null;
			}
		}

		// Token: 0x040003EE RID: 1006
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003EE")]
		internal readonly CallSiteBinder _binder;

		// Token: 0x040003EF RID: 1007
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40003EF")]
		internal bool _match;
	}
}
