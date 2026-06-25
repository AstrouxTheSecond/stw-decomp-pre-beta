using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Security.Policy
{
	/// <summary>Defines the set of information that constitutes input to security policy decisions. This class cannot be inherited.</summary>
	// Token: 0x02000384 RID: 900
	[Token(Token = "0x2000384")]
	[MonoTODO]
	[Attribute(Name = "MonoTODOAttribute", RVA = "0x21CC0", Offset = "0x210C0")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x21CC0", Offset = "0x210C0")]
	[Serializable]
	public sealed class Evidence : ICollection, IEnumerable
	{
		/// <summary>Initializes a new empty instance of the <see cref="T:System.Security.Policy.Evidence" /> class.</summary>
		// Token: 0x06001E87 RID: 7815 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E87")]
		[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
		public Evidence()
		{
		}

		/// <summary>Gets the number of evidence objects in the evidence set.</summary>
		/// <returns>The number of evidence objects in the evidence set.</returns>
		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06001E88 RID: 7816 RVA: 0x00013530 File Offset: 0x00011730
		[Token(Token = "0x17000426")]
		[Obsolete]
		public int Count
		{
			[Token(Token = "0x6001E88")]
			[Address(RVA = "0xAAE2A0", Offset = "0xAAD6A0", VA = "0x10AAE2A0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the synchronization root.</summary>
		/// <returns>Always <see langword="this" /> (<see langword="Me" /> in Visual Basic), because synchronization of evidence sets is not supported.</returns>
		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06001E89 RID: 7817 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x17000427")]
		public object SyncRoot
		{
			[Token(Token = "0x6001E89")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Copies evidence objects to an <see cref="T:System.Array" />.</summary>
		/// <param name="array">The target array to which to copy evidence objects.</param>
		/// <param name="index">The zero-based position in the array to which to begin copying evidence objects.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is null.</exception>
		/// <exception cref="T:System.ArgumentOutOfRangeException">
		///   <paramref name="index" /> is outside the range of the target array.</exception>
		// Token: 0x06001E8A RID: 7818 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6001E8A")]
		[Address(RVA = "0xAAE170", Offset = "0xAAD570", VA = "0x10AAE170", Slot = "4")]
		[Obsolete]
		public void CopyTo(Array array, int index)
		{
		}

		/// <summary>Enumerates all evidence in the set, both that provided by the host and that provided by the assembly.</summary>
		/// <returns>An enumerator for evidence added by both the <see cref="M:System.Security.Policy.Evidence.AddHost(System.Object)" /> method and the <see cref="M:System.Security.Policy.Evidence.AddAssembly(System.Object)" /> method.</returns>
		// Token: 0x06001E8B RID: 7819 RVA: 0x00002082 File Offset: 0x00000282
		[Token(Token = "0x6001E8B")]
		[Address(RVA = "0xAAE210", Offset = "0xAAD610", VA = "0x10AAE210", Slot = "7")]
		[Obsolete]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x04001120 RID: 4384
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x4001120")]
		private bool _locked;

		// Token: 0x04001121 RID: 4385
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x4001121")]
		private ArrayList hostEvidenceList;

		// Token: 0x04001122 RID: 4386
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4001122")]
		private ArrayList assemblyEvidenceList;

		// Token: 0x02000385 RID: 901
		[Token(Token = "0x2000385")]
		private class EvidenceEnumerator : IEnumerator
		{
			// Token: 0x06001E8C RID: 7820 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E8C")]
			[Address(RVA = "0xAAE0F0", Offset = "0xAAD4F0", VA = "0x10AAE0F0")]
			public EvidenceEnumerator(IEnumerator hostenum, IEnumerator assemblyenum)
			{
			}

			// Token: 0x06001E8D RID: 7821 RVA: 0x00013548 File Offset: 0x00011748
			[Token(Token = "0x6001E8D")]
			[Address(RVA = "0xAAE010", Offset = "0xAAD410", VA = "0x10AAE010", Slot = "4")]
			public bool MoveNext()
			{
				return default(bool);
			}

			// Token: 0x06001E8E RID: 7822 RVA: 0x00002050 File Offset: 0x00000250
			[Token(Token = "0x6001E8E")]
			[Address(RVA = "0xAAE080", Offset = "0xAAD480", VA = "0x10AAE080", Slot = "6")]
			public void Reset()
			{
			}

			// Token: 0x17000428 RID: 1064
			// (get) Token: 0x06001E8F RID: 7823 RVA: 0x00002082 File Offset: 0x00000282
			[Token(Token = "0x17000428")]
			public object Current
			{
				[Token(Token = "0x6001E8F")]
				[Address(RVA = "0xAAE120", Offset = "0xAAD520", VA = "0x10AAE120", Slot = "5")]
				get
				{
					return null;
				}
			}

			// Token: 0x04001123 RID: 4387
			[FieldOffset(Offset = "0x8")]
			[Token(Token = "0x4001123")]
			private IEnumerator currentEnum;

			// Token: 0x04001124 RID: 4388
			[FieldOffset(Offset = "0xC")]
			[Token(Token = "0x4001124")]
			private IEnumerator hostEnum;

			// Token: 0x04001125 RID: 4389
			[FieldOffset(Offset = "0x10")]
			[Token(Token = "0x4001125")]
			private IEnumerator assemblyEnum;
		}
	}
}
