using System;
using System.Diagnostics;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Creates and caches binding rules.</summary>
	// Token: 0x02000248 RID: 584
	[Token(Token = "0x2000248")]
	[DebuggerStepThrough]
	[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26EA0", Offset = "0x262A0")]
	public static class CallSiteOps
	{
		/// <summary>Creates an instance of a dynamic call site used for cache lookup.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		/// <returns>The new call site.</returns>
		// Token: 0x06000B01 RID: 2817 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B01")]
		[Address(RVA = "0x5A0070", Offset = "0x59F470", VA = "0x105A0070")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static CallSite<T> CreateMatchmaker<T>(CallSite<T> site) where T : class
		{
			return null;
		}

		/// <summary>Checks if a dynamic site requires an update.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <returns>true if rule does not need updating, false otherwise.</returns>
		// Token: 0x06000B02 RID: 2818 RVA: 0x00005F40 File Offset: 0x00004140
		[Token(Token = "0x6000B02")]
		[Address(RVA = "0xFDFB00", Offset = "0xFDEF00", VA = "0x10FDFB00")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static bool SetNotMatched(CallSite site)
		{
			return default(bool);
		}

		/// <summary>Checks whether the executed rule matched</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <returns>true if rule matched, false otherwise.</returns>
		// Token: 0x06000B03 RID: 2819 RVA: 0x00005F58 File Offset: 0x00004158
		[Token(Token = "0x6000B03")]
		[Address(RVA = "0xFDFAE0", Offset = "0xFDEEE0", VA = "0x10FDFAE0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static bool GetMatch(CallSite site)
		{
			return default(bool);
		}

		/// <summary>Clears the match flag on the matchmaker call site.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		// Token: 0x06000B04 RID: 2820 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B04")]
		[Address(RVA = "0xFDFAC0", Offset = "0xFDEEC0", VA = "0x10FDFAC0")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static void ClearMatch(CallSite site)
		{
		}

		/// <summary>Adds a rule to the cache maintained on the dynamic call site.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <param name="rule">An instance of the call site rule.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		// Token: 0x06000B05 RID: 2821 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B05")]
		[Address(RVA = "0x26FFF0", Offset = "0x26F3F0", VA = "0x1026FFF0")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static void AddRule<T>(CallSite<T> site, T rule) where T : class
		{
		}

		/// <summary>Updates rules in the cache.</summary>
		/// <param name="this">An instance of the dynamic call site.</param>
		/// <param name="matched">The matched rule index.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		// Token: 0x06000B06 RID: 2822 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B06")]
		[Address(RVA = "0x270050", Offset = "0x26F450", VA = "0x10270050")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static void UpdateRules<T>(CallSite<T> @this, int matched) where T : class
		{
		}

		/// <summary>Gets the dynamic binding rules from the call site.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		/// <returns>An array of dynamic binding rules.</returns>
		// Token: 0x06000B07 RID: 2823 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B07")]
		[Address(RVA = "0xBDDF80", Offset = "0xBDD380", VA = "0x10BDDF80")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static T[] GetRules<T>(CallSite<T> site) where T : class
		{
			return null;
		}

		/// <summary>Retrieves binding rule cache.</summary>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		/// <returns>The cache.</returns>
		// Token: 0x06000B08 RID: 2824 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B08")]
		[Address(RVA = "0x5A00A0", Offset = "0x59F4A0", VA = "0x105A00A0")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static RuleCache<T> GetRuleCache<T>(CallSite<T> site) where T : class
		{
			return null;
		}

		/// <summary>Moves the binding rule within the cache.</summary>
		/// <param name="cache">The call site rule cache.</param>
		/// <param name="rule">An instance of the call site rule.</param>
		/// <param name="i">An index of the call site rule.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />. </typeparam>
		// Token: 0x06000B09 RID: 2825 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000B09")]
		[Address(RVA = "0x270020", Offset = "0x26F420", VA = "0x10270020")]
		[Obsolete]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26C30", Offset = "0x26030")]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26C30", Offset = "0x26030")]
		public static void MoveRule<T>(RuleCache<T> cache, T rule, int i) where T : class
		{
		}

		/// <summary>Searches the dynamic rule cache for rules applicable to the dynamic operation.</summary>
		/// <param name="cache">The cache.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />. </typeparam>
		/// <returns>The collection of applicable rules.</returns>
		// Token: 0x06000B0A RID: 2826 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0A")]
		[Address(RVA = "0xBDDF50", Offset = "0xBDD350", VA = "0x10BDDF50")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static T[] GetCachedRules<T>(RuleCache<T> cache) where T : class
		{
			return null;
		}

		/// <summary>Updates the call site target with a new rule based on the arguments.</summary>
		/// <param name="binder">The call site binder.</param>
		/// <param name="site">An instance of the dynamic call site.</param>
		/// <param name="args">Arguments to the call site.</param>
		/// <typeparam name="T">The type of the delegate of the <see cref="T:System.Runtime.CompilerServices.CallSite" />.</typeparam>
		/// <returns>The new call site target.</returns>
		// Token: 0x06000B0B RID: 2827 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000B0B")]
		[Address(RVA = "0xB72640", Offset = "0xB71A40", VA = "0x10B72640")]
		[Obsolete]
		[Attribute(Name = "EditorBrowsableAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		[Attribute(Name = "ObsoleteAttribute", RVA = "0x26B70", Offset = "0x25F70")]
		public static T Bind<T>(CallSiteBinder binder, CallSite<T> site, object[] args) where T : class
		{
			return null;
		}
	}
}
