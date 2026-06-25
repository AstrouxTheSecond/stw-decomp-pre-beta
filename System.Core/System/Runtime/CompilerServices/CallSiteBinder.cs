using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq.Expressions;
using Cpp2IlInjected;

namespace System.Runtime.CompilerServices
{
	/// <summary>Class responsible for runtime binding of the dynamic operations on the dynamic call site.</summary>
	// Token: 0x02000246 RID: 582
	[Token(Token = "0x2000246")]
	public abstract class CallSiteBinder
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.CompilerServices.CallSiteBinder" /> class.</summary>
		// Token: 0x06000AF6 RID: 2806 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AF6")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		protected CallSiteBinder()
		{
		}

		/// <summary>Gets a label that can be used to cause the binding to be updated. It indicates that the expression's binding is no longer valid. This is typically used when the "version" of a dynamic object has changed.</summary>
		/// <returns>The <see cref="T:System.Linq.Expressions.LabelTarget" /> object representing a label that can be used to trigger the binding update.</returns>
		// Token: 0x17000246 RID: 582
		// (get) Token: 0x06000AF7 RID: 2807 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x17000246")]
		public static LabelTarget UpdateLabel
		{
			[Token(Token = "0x6000AF7")]
			[Address(RVA = "0xFDFA70", Offset = "0xFDEE70", VA = "0x10FDFA70")]
			[CompilerGenerated]
			get
			{
				return null;
			}
		}

		/// <summary>Performs the runtime binding of the dynamic operation on a set of arguments.</summary>
		/// <param name="args">An array of arguments to the dynamic operation.</param>
		/// <param name="parameters">The array of <see cref="T:System.Linq.Expressions.ParameterExpression" /> instances that represent the parameters of the call site in the binding process.</param>
		/// <param name="returnLabel">A LabelTarget used to return the result of the dynamic binding.</param>
		/// <returns>An Expression that performs tests on the dynamic operation arguments, and performs the dynamic operation if the tests are valid. If the tests fail on subsequent occurrences of the dynamic operation, Bind will be called again to produce a new <see cref="T:System.Linq.Expressions.Expression" /> for the new argument types.</returns>
		// Token: 0x06000AF8 RID: 2808
		[Token(Token = "0x6000AF8")]
		[Address(Slot = "4")]
		public abstract Expression Bind(object[] args, ReadOnlyCollection<ParameterExpression> parameters, LabelTarget returnLabel);

		/// <summary>Provides low-level runtime binding support. Classes can override this and provide a direct delegate for the implementation of rule. This can enable saving rules to disk, having specialized rules available at runtime, or providing a different caching policy.</summary>
		/// <param name="site">The CallSite the bind is being performed for.</param>
		/// <param name="args">The arguments for the binder.</param>
		/// <typeparam name="T">The target type of the CallSite.</typeparam>
		/// <returns>A new delegate which replaces the CallSite Target.</returns>
		// Token: 0x06000AF9 RID: 2809 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AF9")]
		[Address(RVA = "0x1B4E20", Offset = "0x1B4220", VA = "0x101B4E20", Slot = "5")]
		public virtual T BindDelegate<T>(CallSite<T> site, object[] args) where T : class
		{
			return null;
		}

		// Token: 0x06000AFA RID: 2810 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFA")]
		[Address(RVA = "0xBDDE40", Offset = "0xBDD240", VA = "0x10BDDE40")]
		internal T BindCore<T>(CallSite<T> site, object[] args) where T : class
		{
			return null;
		}

		/// <summary>Adds a target to the cache of known targets. The cached targets will be scanned before calling BindDelegate to produce the new rule.</summary>
		/// <param name="target">The target delegate to be added to the cache.</param>
		/// <typeparam name="T">The type of target being added.</typeparam>
		// Token: 0x06000AFB RID: 2811 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000AFB")]
		[Address(RVA = "0x26FFB0", Offset = "0x26F3B0", VA = "0x1026FFB0")]
		protected void CacheTarget<T>(T target) where T : class
		{
		}

		// Token: 0x06000AFC RID: 2812 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFC")]
		[Address(RVA = "0x59FD80", Offset = "0x59F180", VA = "0x1059FD80")]
		private static Expression<T> Stitch<T>(Expression binding, CallSiteBinder.LambdaSignature<T> signature) where T : class
		{
			return null;
		}

		// Token: 0x06000AFD RID: 2813 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000AFD")]
		[Address(RVA = "0x59FB80", Offset = "0x59EF80", VA = "0x1059FB80")]
		internal RuleCache<T> GetRuleCache<T>() where T : class
		{
			return null;
		}

		// Token: 0x06000AFE RID: 2814 RVA: 0x00002053 File Offset: 0x00000253
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x6000AFE")]
		[Address(RVA = "0xFDFA10", Offset = "0xFDEE10", VA = "0x10FDFA10")]
		static CallSiteBinder()
		{
		}

		// Token: 0x040003F8 RID: 1016
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40003F8")]
		internal Dictionary<Type, object> Cache;

		// Token: 0x040003F9 RID: 1017
		[Token(Token = "0x40003F9")]
		[CompilerGenerated]
		private static readonly LabelTarget <UpdateLabel>k__BackingField;

		// Token: 0x02000247 RID: 583
		[Token(Token = "0x2000247")]
		private sealed class LambdaSignature<T> where T : class
		{
			// Token: 0x17000247 RID: 583
			// (get) Token: 0x06000AFF RID: 2815 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x17000247")]
			internal static CallSiteBinder.LambdaSignature<T> Instance
			{
				[Token(Token = "0x6000AFF")]
				[Address(RVA = "0xB41FA0", Offset = "0xB413A0", VA = "0x10B41FA0")]
				get
				{
					return null;
				}
			}

			// Token: 0x06000B00 RID: 2816 RVA: 0x00002053 File Offset: 0x00000253
			[Token(Token = "0x6000B00")]
			[Address(RVA = "0xB41C70", Offset = "0xB41070", VA = "0x10B41C70")]
			private LambdaSignature()
			{
			}

			// Token: 0x040003FA RID: 1018
			[Token(Token = "0x40003FA")]
			private static CallSiteBinder.LambdaSignature<T> s_instance;

			// Token: 0x040003FB RID: 1019
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003FB")]
			internal readonly ReadOnlyCollection<ParameterExpression> Parameters;

			// Token: 0x040003FC RID: 1020
			[FieldOffset(Offset = "0x0")]
			[Token(Token = "0x40003FC")]
			internal readonly LabelTarget ReturnLabel;
		}
	}
}
