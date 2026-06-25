using System;
using Cpp2IlInjected;

namespace System.Security.Permissions
{
	/// <summary>Specifies access flags for the security permission object.</summary>
	// Token: 0x02000389 RID: 905
	[Token(Token = "0x2000389")]
	[Flags]
	[Obsolete]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x22400", Offset = "0x21800")]
	[Attribute(Name = "ObsoleteAttribute", RVA = "0x22400", Offset = "0x21800")]
	[Serializable]
	public enum SecurityPermissionFlag
	{
		/// <summary>No security access.</summary>
		// Token: 0x04001128 RID: 4392
		[Token(Token = "0x4001128")]
		NoFlags = 0,
		/// <summary>Ability to assert that all this code's callers have the requisite permission for the operation.</summary>
		// Token: 0x04001129 RID: 4393
		[Token(Token = "0x4001129")]
		Assertion = 1,
		/// <summary>Ability to call unmanaged code.</summary>
		// Token: 0x0400112A RID: 4394
		[Token(Token = "0x400112A")]
		UnmanagedCode = 2,
		/// <summary>Ability to skip verification of code in this assembly. Code that is unverifiable can be run if this permission is granted.</summary>
		// Token: 0x0400112B RID: 4395
		[Token(Token = "0x400112B")]
		SkipVerification = 4,
		/// <summary>Permission for the code to run. Without this permission, managed code will not be executed.</summary>
		// Token: 0x0400112C RID: 4396
		[Token(Token = "0x400112C")]
		Execution = 8,
		/// <summary>Ability to use certain advanced operations on threads.</summary>
		// Token: 0x0400112D RID: 4397
		[Token(Token = "0x400112D")]
		ControlThread = 16,
		/// <summary>Ability to provide evidence, including the ability to alter the evidence provided by the common language runtime.</summary>
		// Token: 0x0400112E RID: 4398
		[Token(Token = "0x400112E")]
		ControlEvidence = 32,
		/// <summary>Ability to view and modify policy.</summary>
		// Token: 0x0400112F RID: 4399
		[Token(Token = "0x400112F")]
		ControlPolicy = 64,
		/// <summary>Ability to provide serialization services. Used by serialization formatters.</summary>
		// Token: 0x04001130 RID: 4400
		[Token(Token = "0x4001130")]
		SerializationFormatter = 128,
		/// <summary>Ability to specify domain policy.</summary>
		// Token: 0x04001131 RID: 4401
		[Token(Token = "0x4001131")]
		ControlDomainPolicy = 256,
		/// <summary>Ability to manipulate the principal object.</summary>
		// Token: 0x04001132 RID: 4402
		[Token(Token = "0x4001132")]
		ControlPrincipal = 512,
		/// <summary>Ability to create and manipulate an <see cref="T:System.AppDomain" />.</summary>
		// Token: 0x04001133 RID: 4403
		[Token(Token = "0x4001133")]
		ControlAppDomain = 1024,
		/// <summary>Permission to configure Remoting types and channels.</summary>
		// Token: 0x04001134 RID: 4404
		[Token(Token = "0x4001134")]
		RemotingConfiguration = 2048,
		/// <summary>Permission to plug code into the common language runtime infrastructure, such as adding Remoting Context Sinks, Envoy Sinks and Dynamic Sinks.</summary>
		// Token: 0x04001135 RID: 4405
		[Token(Token = "0x4001135")]
		Infrastructure = 4096,
		/// <summary>Permission to perform explicit binding redirection in the application configuration file. This includes redirection of .NET Framework assemblies that have been unified as well as other assemblies found outside the .NET Framework.</summary>
		// Token: 0x04001136 RID: 4406
		[Token(Token = "0x4001136")]
		BindingRedirects = 8192,
		/// <summary>The unrestricted state of the permission.</summary>
		// Token: 0x04001137 RID: 4407
		[Token(Token = "0x4001137")]
		AllFlags = 16383
	}
}
