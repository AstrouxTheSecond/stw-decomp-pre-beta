using System;
using Cpp2IlInjected;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x020000C1 RID: 193
	[Token(Token = "0x20000C1")]
	[RequiredByNativeCode]
	[AttributeUsage(AttributeTargets.Method)]
	public class RuntimeInitializeOnLoadMethodAttribute : PreserveAttribute
	{
		// Token: 0x0600056E RID: 1390 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056E")]
		[Address(RVA = "0xA315C0", Offset = "0xA309C0", VA = "0x10A315C0")]
		public RuntimeInitializeOnLoadMethodAttribute()
		{
		}

		// Token: 0x0600056F RID: 1391 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600056F")]
		[Address(RVA = "0x8B5A60", Offset = "0x8B4E60", VA = "0x108B5A60")]
		public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType loadType)
		{
		}

		// Token: 0x1700012A RID: 298
		// (set) Token: 0x06000570 RID: 1392 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700012A")]
		private RuntimeInitializeLoadType loadType
		{
			[Token(Token = "0x6000570")]
			[Address(RVA = "0x1C98A0", Offset = "0x1C8CA0", VA = "0x101C98A0")]
			set
			{
			}
		}

		// Token: 0x0400037A RID: 890
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x400037A")]
		private RuntimeInitializeLoadType m_LoadType;
	}
}
