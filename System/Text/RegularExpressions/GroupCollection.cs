using System;
using System.Collections;
using Cpp2IlInjected;

namespace System.Text.RegularExpressions
{
	/// <summary>Returns the set of captured groups in a single match.</summary>
	// Token: 0x020000A2 RID: 162
	[Token(Token = "0x20000A2")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x7140", Offset = "0x6540")]
	[Serializable]
	public class GroupCollection : ICollection, IEnumerable
	{
		// Token: 0x06000346 RID: 838 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x6000346")]
		[Address(RVA = "0x1DD030", Offset = "0x1DC430", VA = "0x101DD030")]
		internal GroupCollection(Match match, Hashtable caps)
		{
		}

		/// <summary>Gets an object that can be used to synchronize access to the <see cref="T:System.Text.RegularExpressions.GroupCollection" />.</summary>
		/// <returns>A copy of the <see cref="T:System.Text.RegularExpressions.Match" /> object to synchronize.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000347 RID: 839 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007D")]
		public object SyncRoot
		{
			[Token(Token = "0x6000347")]
			[Address(RVA = "0x1A61C0", Offset = "0x1A55C0", VA = "0x101A61C0", Slot = "6")]
			get
			{
				return null;
			}
		}

		/// <summary>Returns the number of groups in the collection.</summary>
		/// <returns>The number of groups in the collection.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000348 RID: 840 RVA: 0x000034B0 File Offset: 0x000016B0
		[Token(Token = "0x1700007E")]
		public int Count
		{
			[Token(Token = "0x6000348")]
			[Address(RVA = "0x935EE0", Offset = "0x9352E0", VA = "0x10935EE0", Slot = "5")]
			get
			{
				return 0;
			}
		}

		/// <summary>Enables access to a member of the collection by integer index.</summary>
		/// <param name="groupnum">The zero-based index of the collection member to be retrieved.</param>
		/// <returns>The member of the collection specified by <paramref name="groupnum" />.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000349 RID: 841 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x1700007F")]
		public Group Item
		{
			[Token(Token = "0x6000349")]
			[Address(RVA = "0x935F00", Offset = "0x935300", VA = "0x10935F00")]
			get
			{
				return null;
			}
		}

		// Token: 0x0600034A RID: 842 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034A")]
		[Address(RVA = "0x935DC0", Offset = "0x9351C0", VA = "0x10935DC0")]
		internal Group GetGroup(int groupnum)
		{
			return null;
		}

		// Token: 0x0600034B RID: 843 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034B")]
		[Address(RVA = "0x935AC0", Offset = "0x934EC0", VA = "0x10935AC0")]
		internal Group GetGroupImpl(int groupnum)
		{
			return null;
		}

		/// <summary>Copies all the elements of the collection to the given array beginning at the given index.</summary>
		/// <param name="array">The array the collection is to be copied into.</param>
		/// <param name="arrayIndex">The position in the destination array where the copying is to begin.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="array" /> is <see langword="null" />.</exception>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="arrayIndex" /> is outside the bounds of <paramref name="array" />.  
		/// -or-  
		/// <paramref name="arrayIndex" /> plus <see cref="P:System.Text.RegularExpressions.GroupCollection.Count" /> is outside the bounds of <paramref name="array" />.</exception>
		// Token: 0x0600034C RID: 844 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600034C")]
		[Address(RVA = "0x9359C0", Offset = "0x934DC0", VA = "0x109359C0", Slot = "4")]
		public void CopyTo(Array array, int arrayIndex)
		{
		}

		/// <summary>Provides an enumerator that iterates through the collection.</summary>
		/// <returns>An enumerator that contains all <see cref="T:System.Text.RegularExpressions.Group" /> objects in the <see cref="T:System.Text.RegularExpressions.GroupCollection" />.</returns>
		// Token: 0x0600034D RID: 845 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600034D")]
		[Address(RVA = "0x935A70", Offset = "0x934E70", VA = "0x10935A70", Slot = "7")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00002053 File Offset: 0x00000253
		[Token(Token = "0x600034E")]
		[Address(RVA = "0x935EB0", Offset = "0x9352B0", VA = "0x10935EB0")]
		internal GroupCollection()
		{
		}

		// Token: 0x040002A2 RID: 674
		[FieldOffset(Offset = "0x8")]
		[Token(Token = "0x40002A2")]
		internal Match _match;

		// Token: 0x040002A3 RID: 675
		[FieldOffset(Offset = "0xC")]
		[Token(Token = "0x40002A3")]
		internal Hashtable _captureMap;

		// Token: 0x040002A4 RID: 676
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x40002A4")]
		internal Group[] _groups;
	}
}
