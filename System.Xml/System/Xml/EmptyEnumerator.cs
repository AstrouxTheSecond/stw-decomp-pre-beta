using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Xml
{
	// Token: 0x020000C9 RID: 201
	[Token(Token = "0x20000C9")]
	internal sealed class EmptyEnumerator : IEnumerator
	{
		// Token: 0x06000A62 RID: 2658 RVA: 0x00005A60 File Offset: 0x00003C60
		[Token(Token = "0x6000A62")]
		[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "4")]
		bool IEnumerator.MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A63")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		void IEnumerator.Reset()
		{
		}

		// Token: 0x170002FD RID: 765
		// (get) Token: 0x06000A64 RID: 2660 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170002FD")]
		object IEnumerator.Current
		{
			[Token(Token = "0x6000A64")]
			[Address(RVA = "0x6558A0", Offset = "0x654CA0", VA = "0x106558A0", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000A65")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public EmptyEnumerator()
		{
		}
	}
}
