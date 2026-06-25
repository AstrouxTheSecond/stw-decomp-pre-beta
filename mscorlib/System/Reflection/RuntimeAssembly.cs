using System;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Threading;
using Cpp2IlInjected;

namespace System.Reflection
{
	// Token: 0x02000240 RID: 576
	[Token(Token = "0x2000240")]
	internal abstract class RuntimeAssembly : Assembly
	{
		// Token: 0x060013FE RID: 5118 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60013FE")]
		[Address(RVA = "0x69D750", Offset = "0x69CB50", VA = "0x1069D750", Slot = "11")]
		public override void GetObjectData(SerializationInfo info, StreamingContext context)
		{
		}

		// Token: 0x060013FF RID: 5119 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x60013FF")]
		[Address(RVA = "0x69D7D0", Offset = "0x69CBD0", VA = "0x1069D7D0")]
		internal static RuntimeAssembly LoadWithPartialNameInternal(string partialName, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001400 RID: 5120 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001400")]
		[Address(RVA = "0x69D840", Offset = "0x69CC40", VA = "0x1069D840")]
		internal static RuntimeAssembly LoadWithPartialNameInternal(AssemblyName an, Evidence securityEvidence, ref StackCrawlMark stackMark)
		{
			return null;
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001401")]
		[Address(RVA = "0x69D730", Offset = "0x69CB30", VA = "0x1069D730", Slot = "20")]
		public override AssemblyName GetName(bool copiedName)
		{
			return null;
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001402")]
		[Address(RVA = "0x69D8D0", Offset = "0x69CCD0", VA = "0x1069D8D0")]
		protected RuntimeAssembly()
		{
		}
	}
}
