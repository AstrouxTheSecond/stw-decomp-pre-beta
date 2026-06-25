using System;
using Cpp2IlInjected;

namespace System.Runtime.ConstrainedExecution
{
	/// <summary>Specifies a reliability contract.</summary>
	// Token: 0x020004DF RID: 1247
	[Token(Token = "0x20004DF")]
	[Serializable]
	public enum Consistency
	{
		/// <summary>In the face of exceptional conditions, the CLR makes no guarantees regarding state consistency; that is, the condition might corrupt the process.</summary>
		// Token: 0x04001653 RID: 5715
		[Token(Token = "0x4001653")]
		MayCorruptProcess,
		/// <summary>In the face of exceptional conditions, the common language runtime (CLR) makes no guarantees regarding state consistency in the current application domain.</summary>
		// Token: 0x04001654 RID: 5716
		[Token(Token = "0x4001654")]
		MayCorruptAppDomain,
		/// <summary>In the face of exceptional conditions, the method is guaranteed to limit state corruption to the current instance.</summary>
		// Token: 0x04001655 RID: 5717
		[Token(Token = "0x4001655")]
		MayCorruptInstance,
		/// <summary>In the face of exceptional conditions, the method is guaranteed not to corrupt state.</summary>
		// Token: 0x04001656 RID: 5718
		[Token(Token = "0x4001656")]
		WillNotCorruptState
	}
}
