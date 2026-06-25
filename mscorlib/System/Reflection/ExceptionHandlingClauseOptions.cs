using System;
using Cpp2IlInjected;

namespace System.Reflection
{
	/// <summary>Identifies kinds of exception-handling clauses.</summary>
	// Token: 0x02000220 RID: 544
	[Token(Token = "0x2000220")]
	[Flags]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x6E50", Offset = "0x6250")]
	public enum ExceptionHandlingClauseOptions
	{
		/// <summary>The clause accepts all exceptions that derive from a specified type.</summary>
		// Token: 0x04000A89 RID: 2697
		[Token(Token = "0x4000A89")]
		Clause = 0,
		/// <summary>The clause contains user-specified instructions that determine whether the exception should be ignored (that is, whether normal execution should resume), be handled by the associated handler, or be passed on to the next clause.</summary>
		// Token: 0x04000A8A RID: 2698
		[Token(Token = "0x4000A8A")]
		Filter = 1,
		/// <summary>The clause is executed whenever the try block exits, whether through normal control flow or because of an unhandled exception.</summary>
		// Token: 0x04000A8B RID: 2699
		[Token(Token = "0x4000A8B")]
		Finally = 2,
		/// <summary>The clause is executed if an exception occurs, but not on completion of normal control flow.</summary>
		// Token: 0x04000A8C RID: 2700
		[Token(Token = "0x4000A8C")]
		Fault = 4
	}
}
