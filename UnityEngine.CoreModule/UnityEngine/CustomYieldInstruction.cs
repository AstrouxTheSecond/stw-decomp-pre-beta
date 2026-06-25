using System;
using System.Collections;
using Cpp2IlInjected;

namespace UnityEngine
{
	// Token: 0x020000B6 RID: 182
	[Token(Token = "0x20000B6")]
	public abstract class CustomYieldInstruction : IEnumerator
	{
		// Token: 0x1700011E RID: 286
		// (get) Token: 0x06000512 RID: 1298
		[Token(Token = "0x1700011E")]
		public abstract bool keepWaiting { [Token(Token = "0x6000512")] [Address(Slot = "7")] get; }

		// Token: 0x1700011F RID: 287
		// (get) Token: 0x06000513 RID: 1299 RVA: 0x00002052 File Offset: 0x00000252
		[Token(Token = "0x1700011F")]
		public object Current
		{
			[Token(Token = "0x6000513")]
			[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
			get
			{
				return null;
			}
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00005118 File Offset: 0x00003318
		[Token(Token = "0x6000514")]
		[Address(RVA = "0x37D6F0", Offset = "0x37CAF0", VA = "0x1037D6F0", Slot = "4")]
		public bool MoveNext()
		{
			return default(bool);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000515")]
		[Address(RVA = "0x1A6150", Offset = "0x1A5550", VA = "0x101A6150", Slot = "6")]
		public void Reset()
		{
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000516")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected CustomYieldInstruction()
		{
		}
	}
}
