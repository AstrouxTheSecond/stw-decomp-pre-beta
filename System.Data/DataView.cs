using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using Cpp2IlInjected;

namespace System.Data
{
	/// <summary>Represents a databindable, customized view of a <see cref="T:System.Data.DataTable" /> for sorting, filtering, searching, editing, and navigation. The <see cref="T:System.Data.DataView" /> does not store data, but instead represents a connected view of its corresponding <see cref="T:System.Data.DataTable" />. Changes to the <see cref="T:System.Data.DataView" />'s data will affect the <see cref="T:System.Data.DataTable" />. Changes to the <see cref="T:System.Data.DataTable" />'s data will affect all <see cref="T:System.Data.DataView" />s associated with it.</summary>
	// Token: 0x02000042 RID: 66
	[Token(Token = "0x2000042")]
	[Attribute(Name = "DefaultEventAttribute", RVA = "0x41710", Offset = "0x40B10")]
	[Attribute(Name = "DefaultPropertyAttribute", RVA = "0x41710", Offset = "0x40B10")]
	[Attribute(Name = "DefaultMemberAttribute", RVA = "0x41710", Offset = "0x40B10")]
	public class DataView : MarshalByValueComponent, IBindingList, IList, ICollection, IEnumerable
	{
		// Token: 0x06000483 RID: 1155 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000483")]
		[Address(RVA = "0x773070", Offset = "0x772470", VA = "0x10773070")]
		internal DataView(DataTable table, bool locked)
		{
		}

		/// <summary>Sets or gets a value that indicates whether deletes are allowed.</summary>
		/// <returns>
		///   <see langword="true" />, if deletes are allowed; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000BF RID: 191
		// (get) Token: 0x06000484 RID: 1156 RVA: 0x000031C4 File Offset: 0x000013C4
		[Token(Token = "0x170000BF")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C020", Offset = "0x3B420")]
		public bool AllowDelete
		{
			[Token(Token = "0x6000484")]
			[Address(RVA = "0x1F1F20", Offset = "0x1F1320", VA = "0x101F1F20")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets a value that indicates whether the new rows can be added by using the <see cref="M:System.Data.DataView.AddNew" /> method.</summary>
		/// <returns>
		///   <see langword="true" />, if new rows can be added; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x000031DC File Offset: 0x000013DC
		[Token(Token = "0x170000C0")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x3C020", Offset = "0x3B420")]
		public bool AllowNew
		{
			[Token(Token = "0x6000485")]
			[Address(RVA = "0x394060", Offset = "0x393460", VA = "0x10394060")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets the number of records in the <see cref="T:System.Data.DataView" /> after <see cref="P:System.Data.DataView.RowFilter" /> and <see cref="P:System.Data.DataView.RowStateFilter" /> have been applied.</summary>
		/// <returns>The number of records in the <see cref="T:System.Data.DataView" />.</returns>
		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x06000486 RID: 1158 RVA: 0x000031F4 File Offset: 0x000013F4
		[Token(Token = "0x170000C1")]
		public int Count
		{
			[Token(Token = "0x6000486")]
			[Address(RVA = "0x7732C0", Offset = "0x7726C0", VA = "0x107732C0", Slot = "22")]
			get
			{
				return 0;
			}
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x06000487 RID: 1159 RVA: 0x0000320C File Offset: 0x0000140C
		[Token(Token = "0x170000C2")]
		private int CountFromIndex
		{
			[Token(Token = "0x6000487")]
			[Address(RVA = "0x773290", Offset = "0x772690", VA = "0x10773290")]
			get
			{
				return 0;
			}
		}

		/// <summary>Gets the <see cref="T:System.Data.DataViewManager" /> associated with this view.</summary>
		/// <returns>The <see langword="DataViewManager" /> that created this view. If this is the default <see cref="T:System.Data.DataView" /> for a <see cref="T:System.Data.DataTable" />, the <see langword="DataViewManager" /> property returns the default <see langword="DataViewManager" /> for the <see langword="DataSet" />. Otherwise, if the <see langword="DataView" /> was created without a <see langword="DataViewManager" />, this property is <see langword="null" />.</returns>
		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C3")]
		public DataViewManager DataViewManager
		{
			[Token(Token = "0x6000488")]
			[Address(RVA = "0x1A25B0", Offset = "0x1A19B0", VA = "0x101A25B0")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets a value that indicates whether the data source is currently open and projecting views of data on the <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>
		///   <see langword="true" />, if the source is open; otherwise, <see langword="false" />.</returns>
		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x06000489 RID: 1161 RVA: 0x00003224 File Offset: 0x00001424
		[Token(Token = "0x170000C4")]
		protected bool IsOpen
		{
			[Token(Token = "0x6000489")]
			[Address(RVA = "0x773310", Offset = "0x772710", VA = "0x10773310")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>Gets or sets the row state filter used in the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>One of the <see cref="T:System.Data.DataViewRowState" /> values.</returns>
		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x0000323C File Offset: 0x0000143C
		[Token(Token = "0x170000C5")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x418C0", Offset = "0x40CC0")]
		public DataViewRowState RowStateFilter
		{
			[Token(Token = "0x600048A")]
			[Address(RVA = "0x1EC130", Offset = "0x1EB530", VA = "0x101EC130")]
			get
			{
				return DataViewRowState.None;
			}
		}

		/// <summary>Gets or sets the sort column or columns, and sort order for the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>A string that contains the column name followed by "ASC" (ascending) or "DESC" (descending). Columns are sorted ascending by default. Multiple columns can be separated by commas.</returns>
		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600048B RID: 1163 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C6")]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x6B20", Offset = "0x5F20")]
		public string Sort
		{
			[Token(Token = "0x600048B")]
			[Address(RVA = "0x773320", Offset = "0x772720", VA = "0x10773320")]
			get
			{
				return null;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C7")]
		internal Comparison<DataRow> SortComparison
		{
			[Token(Token = "0x600048C")]
			[Address(RVA = "0x1F0220", Offset = "0x1EF620", VA = "0x101F0220")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</summary>
		/// <returns>For a description of this member, see <see cref="P:System.Collections.ICollection.SyncRoot" />.</returns>
		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600048D RID: 1165 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C8")]
		object ICollection.SyncRoot
		{
			[Token(Token = "0x600048D")]
			[Address(RVA = "0x2903E0", Offset = "0x28F7E0", VA = "0x102903E0", Slot = "23")]
			get
			{
				return null;
			}
		}

		/// <summary>Gets or sets the source <see cref="T:System.Data.DataTable" />.</summary>
		/// <returns>A <see cref="T:System.Data.DataTable" /> that provides the data for this view.</returns>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000C9")]
		[TypeConverter]
		[TypeConverter(typeof(DataTableTypeConverter))]
		[Attribute(Name = "DefaultValueAttribute", RVA = "0x41980", Offset = "0x40D80")]
		public DataTable Table
		{
			[Token(Token = "0x600048E")]
			[Address(RVA = "0x1A2570", Offset = "0x1A1970", VA = "0x101A2570")]
			get
			{
				return null;
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</summary>
		/// <param name="recordIndex">An <see cref="T:System.Int32" /> value.</param>
		/// <returns>For a description of this member, see <see cref="P:System.Collections.IList.Item(System.Int32)" />.</returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x0600048F RID: 1167 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000490 RID: 1168 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x170000CA")]
		object IList.Item
		{
			[Token(Token = "0x600048F")]
			[Address(RVA = "0x772C70", Offset = "0x772070", VA = "0x10772C70", Slot = "10")]
			get
			{
				return null;
			}
			[Token(Token = "0x6000490")]
			[Address(RVA = "0x772CD0", Offset = "0x7720D0", VA = "0x10772CD0", Slot = "11")]
			set
			{
			}
		}

		/// <summary>Gets a row of data from a specified table.</summary>
		/// <param name="recordIndex">The index of a record in the <see cref="T:System.Data.DataTable" />.</param>
		/// <returns>A <see cref="T:System.Data.DataRowView" /> of the row that you want.</returns>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x06000491 RID: 1169 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x170000CB")]
		public DataRowView Item
		{
			[Token(Token = "0x6000491")]
			[Address(RVA = "0x772C70", Offset = "0x772070", VA = "0x10772C70")]
			get
			{
				return null;
			}
		}

		/// <summary>Adds a new row to the <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>A new <see cref="T:System.Data.DataRowView" /> object.</returns>
		// Token: 0x06000492 RID: 1170 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x6000492")]
		[Address(RVA = "0x7709F0", Offset = "0x76FDF0", VA = "0x107709F0", Slot = "25")]
		public virtual DataRowView AddNew()
		{
			return null;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000493")]
		[Address(RVA = "0x770C60", Offset = "0x770060", VA = "0x10770C60")]
		private void CheckOpen()
		{
		}

		/// <summary>Closes the <see cref="T:System.Data.DataView" />.</summary>
		// Token: 0x06000494 RID: 1172 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000494")]
		[Address(RVA = "0x770E80", Offset = "0x770280", VA = "0x10770E80")]
		protected void Close()
		{
		}

		/// <summary>Copies items into an array. Only for Web Forms Interfaces.</summary>
		/// <param name="array">array to copy into.</param>
		/// <param name="index">index to start at.</param>
		// Token: 0x06000495 RID: 1173 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000495")]
		[Address(RVA = "0x771240", Offset = "0x770640", VA = "0x10771240", Slot = "21")]
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000496")]
		[Address(RVA = "0x7710C0", Offset = "0x7704C0", VA = "0x107710C0")]
		private void CopyTo(DataRowView[] array, int index)
		{
		}

		/// <summary>Deletes a row at the specified index.</summary>
		/// <param name="index">The index of the row to delete.</param>
		// Token: 0x06000497 RID: 1175 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000497")]
		[Address(RVA = "0x771360", Offset = "0x770760", VA = "0x10771360")]
		public void Delete(int index)
		{
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000498")]
		[Address(RVA = "0x771390", Offset = "0x770790", VA = "0x10771390")]
		internal void Delete(DataRow row)
		{
		}

		/// <summary>Disposes of the resources (other than memory) used by the <see cref="T:System.Data.DataView" /> object.</summary>
		/// <param name="disposing">
		///   <see langword="true" /> to release both managed and unmanaged resources; <see langword="false" /> to release only unmanaged resources.</param>
		// Token: 0x06000499 RID: 1177 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x6000499")]
		[Address(RVA = "0x771550", Offset = "0x770950", VA = "0x10771550", Slot = "8")]
		protected override void Dispose(bool disposing)
		{
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600049A")]
		[Address(RVA = "0x7715B0", Offset = "0x7709B0", VA = "0x107715B0")]
		internal void FinishAddNew(bool success)
		{
		}

		/// <summary>Gets an enumerator for this <see cref="T:System.Data.DataView" />.</summary>
		/// <returns>An <see cref="T:System.Collections.IEnumerator" /> for navigating through the list.</returns>
		// Token: 0x0600049B RID: 1179 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x600049B")]
		[Address(RVA = "0x771720", Offset = "0x770B20", VA = "0x10771720", Slot = "24")]
		public IEnumerator GetEnumerator()
		{
			return null;
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsReadOnly" />.</summary>
		/// <returns>For a description of this member, see <see cref="P:System.Collections.IList.IsReadOnly" />.</returns>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00003254 File Offset: 0x00001454
		[Token(Token = "0x170000CC")]
		bool IList.IsReadOnly
		{
			[Token(Token = "0x600049C")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "15")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</summary>
		/// <returns>For a description of this member, see <see cref="P:System.Collections.IList.IsFixedSize" />.</returns>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000326C File Offset: 0x0000146C
		[Token(Token = "0x170000CD")]
		bool IList.IsFixedSize
		{
			[Token(Token = "0x600049D")]
			[Address(RVA = "0x1CA0B0", Offset = "0x1C94B0", VA = "0x101CA0B0", Slot = "16")]
			get
			{
				return default(bool);
			}
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</summary>
		/// <param name="value">An <see cref="T:System.Object" /> value.</param>
		/// <returns>For a description of this member, see <see cref="M:System.Collections.IList.Add(System.Object)" />.</returns>
		// Token: 0x0600049E RID: 1182 RVA: 0x00003284 File Offset: 0x00001484
		[Token(Token = "0x600049E")]
		[Address(RVA = "0x772950", Offset = "0x771D50", VA = "0x10772950", Slot = "12")]
		int IList.Add(object value)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Clear" />.</summary>
		// Token: 0x0600049F RID: 1183 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x600049F")]
		[Address(RVA = "0x7729F0", Offset = "0x771DF0", VA = "0x107729F0", Slot = "14")]
		void IList.Clear()
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</summary>
		/// <param name="value">An <see cref="T:System.Object" /> value.</param>
		/// <returns>For a description of this member, see <see cref="M:System.Collections.IList.Contains(System.Object)" />.</returns>
		// Token: 0x060004A0 RID: 1184 RVA: 0x0000329C File Offset: 0x0000149C
		[Token(Token = "0x60004A0")]
		[Address(RVA = "0x772A30", Offset = "0x771E30", VA = "0x10772A30", Slot = "13")]
		bool IList.Contains(object value)
		{
			return default(bool);
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</summary>
		/// <param name="value">An <see cref="T:System.Object" /> value.</param>
		/// <returns>For a description of this member, see <see cref="M:System.Collections.IList.IndexOf(System.Object)" />.</returns>
		// Token: 0x060004A1 RID: 1185 RVA: 0x000032B4 File Offset: 0x000014B4
		[Token(Token = "0x60004A1")]
		[Address(RVA = "0x772AB0", Offset = "0x771EB0", VA = "0x10772AB0", Slot = "17")]
		int IList.IndexOf(object value)
		{
			return 0;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x000032CC File Offset: 0x000014CC
		[Token(Token = "0x60004A2")]
		[Address(RVA = "0x771BF0", Offset = "0x770FF0", VA = "0x10771BF0")]
		internal int IndexOf(DataRowView rowview)
		{
			return 0;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x000032E4 File Offset: 0x000014E4
		[Token(Token = "0x60004A3")]
		[Address(RVA = "0x771BA0", Offset = "0x770FA0", VA = "0x10771BA0")]
		private int IndexOfDataRowView(DataRowView rowview)
		{
			return 0;
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Insert(System.Int32,System.Object)" />.</summary>
		/// <param name="index">An <see cref="T:System.Int32" /> value.</param>
		/// <param name="value">An <see cref="T:System.Object" /> value to be inserted.</param>
		// Token: 0x060004A4 RID: 1188 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004A4")]
		[Address(RVA = "0x772B30", Offset = "0x771F30", VA = "0x10772B30", Slot = "18")]
		void IList.Insert(int index, object value)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.Remove(System.Object)" />.</summary>
		/// <param name="value">An <see cref="T:System.Object" /> value.</param>
		// Token: 0x060004A5 RID: 1189 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004A5")]
		[Address(RVA = "0x772B70", Offset = "0x771F70", VA = "0x10772B70", Slot = "19")]
		void IList.Remove(object value)
		{
		}

		/// <summary>For a description of this member, see <see cref="M:System.Collections.IList.RemoveAt(System.Int32)" />.</summary>
		/// <param name="index">An <see cref="T:System.Int32" /> value.</param>
		// Token: 0x060004A6 RID: 1190 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004A6")]
		[Address(RVA = "0x771360", Offset = "0x770760", VA = "0x10771360", Slot = "20")]
		void IList.RemoveAt(int index)
		{
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A7")]
		[Address(RVA = "0x1CA1B0", Offset = "0x1C95B0", VA = "0x101CA1B0", Slot = "26")]
		internal virtual IFilter GetFilter()
		{
			return null;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x000032FC File Offset: 0x000014FC
		[Token(Token = "0x60004A8")]
		[Address(RVA = "0x7717B0", Offset = "0x770BB0", VA = "0x107717B0")]
		private int GetRecord(int recordIndex)
		{
			return 0;
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004A9")]
		[Address(RVA = "0x771930", Offset = "0x770D30", VA = "0x10771930")]
		internal DataRow GetRow(int index)
		{
			return null;
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AA")]
		[Address(RVA = "0x771870", Offset = "0x770C70", VA = "0x10771870")]
		private DataRowView GetRowView(int record)
		{
			return null;
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x00002050 File Offset: 0x00000250
		[Token(Token = "0x60004AB")]
		[Address(RVA = "0x7718E0", Offset = "0x770CE0", VA = "0x107718E0")]
		private DataRowView GetRowView(DataRow dr)
		{
			return null;
		}

		/// <summary>Occurs after a <see cref="T:System.Data.DataView" /> has been changed successfully.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">A <see cref="T:System.ComponentModel.ListChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x060004AC RID: 1196 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004AC")]
		[Address(RVA = "0x771B30", Offset = "0x770F30", VA = "0x10771B30", Slot = "27")]
		protected virtual void IndexListChanged(object sender, ListChangedEventArgs e)
		{
		}

		// Token: 0x060004AD RID: 1197 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004AD")]
		[Address(RVA = "0x771A90", Offset = "0x770E90", VA = "0x10771A90")]
		internal void IndexListChangedInternal(ListChangedEventArgs e)
		{
		}

		// Token: 0x060004AE RID: 1198 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004AE")]
		[Address(RVA = "0x771CE0", Offset = "0x7710E0", VA = "0x10771CE0")]
		internal void MaintainDataView(ListChangedType changedType, DataRow row, bool trackAddRemove)
		{
		}

		/// <summary>Raises the <see cref="E:System.Data.DataView.ListChanged" /> event.</summary>
		/// <param name="e">A <see cref="T:System.ComponentModel.ListChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x060004AF RID: 1199 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004AF")]
		[Address(RVA = "0x771EE0", Offset = "0x7712E0", VA = "0x10771EE0", Slot = "28")]
		protected virtual void OnListChanged(ListChangedEventArgs e)
		{
		}

		/// <summary>Reserved for internal use only.</summary>
		// Token: 0x060004B0 RID: 1200 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B0")]
		[Address(RVA = "0x772520", Offset = "0x771920", VA = "0x10772520")]
		protected void Reset()
		{
		}

		// Token: 0x060004B1 RID: 1201 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B1")]
		[Address(RVA = "0x772350", Offset = "0x771750", VA = "0x10772350")]
		internal void ResetRowViewCache()
		{
		}

		// Token: 0x060004B2 RID: 1202 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B2")]
		[Address(RVA = "0x772550", Offset = "0x771950", VA = "0x10772550")]
		internal void SetDataViewManager(DataViewManager dataViewManager)
		{
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B3")]
		[Address(RVA = "0x772930", Offset = "0x771D30", VA = "0x10772930", Slot = "29")]
		internal virtual void SetIndex(string newSort, DataViewRowState newRowStates, IFilter newRowFilter)
		{
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B4")]
		[Address(RVA = "0x772760", Offset = "0x771B60", VA = "0x10772760")]
		internal void SetIndex2(string newSort, DataViewRowState newRowStates, IFilter newRowFilter, bool fireEvent)
		{
		}

		/// <summary>Reserved for internal use only.</summary>
		// Token: 0x060004B5 RID: 1205 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B5")]
		[Address(RVA = "0x772FE0", Offset = "0x7723E0", VA = "0x10772FE0")]
		protected void UpdateIndex()
		{
		}

		/// <summary>Reserved for internal use only.</summary>
		/// <param name="force">Reserved for internal use only.</param>
		// Token: 0x060004B6 RID: 1206 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B6")]
		[Address(RVA = "0x773000", Offset = "0x772400", VA = "0x10773000", Slot = "30")]
		protected virtual void UpdateIndex(bool force)
		{
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B7")]
		[Address(RVA = "0x772D10", Offset = "0x772110", VA = "0x10772D10")]
		internal void UpdateIndex(bool force, bool fireEvent)
		{
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B8")]
		[Address(RVA = "0x770CB0", Offset = "0x7700B0", VA = "0x10770CB0")]
		internal void ChildRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004B9")]
		[Address(RVA = "0x772180", Offset = "0x771580", VA = "0x10772180")]
		internal void ParentRelationCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		/// <summary>Occurs after a <see cref="T:System.Data.DataColumnCollection" /> has been changed successfully.</summary>
		/// <param name="sender">The source of the event.</param>
		/// <param name="e">A <see cref="T:System.ComponentModel.ListChangedEventArgs" /> that contains the event data.</param>
		// Token: 0x060004BA RID: 1210 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004BA")]
		[Address(RVA = "0x770EF0", Offset = "0x7702F0", VA = "0x10770EF0", Slot = "31")]
		protected virtual void ColumnCollectionChanged(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x0000206A File Offset: 0x0000026A
		[Token(Token = "0x60004BB")]
		[Address(RVA = "0x770EC0", Offset = "0x7702C0", VA = "0x10770EC0")]
		internal void ColumnCollectionChangedInternal(object sender, CollectionChangeEventArgs e)
		{
		}

		// Token: 0x170000CE RID: 206
		// (get) Token: 0x060004BC RID: 1212 RVA: 0x00003314 File Offset: 0x00001514
		[Token(Token = "0x170000CE")]
		internal int ObjectID
		{
			[Token(Token = "0x60004BC")]
			[Address(RVA = "0x1DD430", Offset = "0x1DC830", VA = "0x101DD430")]
			get
			{
				return 0;
			}
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x0000206A File Offset: 0x0000026A
		// Note: this type is marked as 'beforefieldinit'.
		[Token(Token = "0x60004BD")]
		[Address(RVA = "0x773020", Offset = "0x772420", VA = "0x10773020")]
		static DataView()
		{
		}

		// Token: 0x04000127 RID: 295
		[FieldOffset(Offset = "0x10")]
		[Token(Token = "0x4000127")]
		private DataViewManager _dataViewManager;

		// Token: 0x04000128 RID: 296
		[FieldOffset(Offset = "0x14")]
		[Token(Token = "0x4000128")]
		private DataTable _table;

		// Token: 0x04000129 RID: 297
		[FieldOffset(Offset = "0x18")]
		[Token(Token = "0x4000129")]
		private bool _locked;

		// Token: 0x0400012A RID: 298
		[FieldOffset(Offset = "0x1C")]
		[Token(Token = "0x400012A")]
		private Index _index;

		// Token: 0x0400012B RID: 299
		[FieldOffset(Offset = "0x20")]
		[Token(Token = "0x400012B")]
		private Dictionary<string, Index> _findIndexes;

		// Token: 0x0400012C RID: 300
		[FieldOffset(Offset = "0x24")]
		[Token(Token = "0x400012C")]
		private string _sort;

		// Token: 0x0400012D RID: 301
		[FieldOffset(Offset = "0x28")]
		[Token(Token = "0x400012D")]
		private Comparison<DataRow> _comparison;

		// Token: 0x0400012E RID: 302
		[FieldOffset(Offset = "0x2C")]
		[Token(Token = "0x400012E")]
		private IFilter _rowFilter;

		// Token: 0x0400012F RID: 303
		[FieldOffset(Offset = "0x30")]
		[Token(Token = "0x400012F")]
		private DataViewRowState _recordStates;

		// Token: 0x04000130 RID: 304
		[FieldOffset(Offset = "0x34")]
		[Token(Token = "0x4000130")]
		private bool _shouldOpen;

		// Token: 0x04000131 RID: 305
		[FieldOffset(Offset = "0x35")]
		[Token(Token = "0x4000131")]
		private bool _open;

		// Token: 0x04000132 RID: 306
		[FieldOffset(Offset = "0x36")]
		[Token(Token = "0x4000132")]
		private bool _allowNew;

		// Token: 0x04000133 RID: 307
		[FieldOffset(Offset = "0x37")]
		[Token(Token = "0x4000133")]
		private bool _allowEdit;

		// Token: 0x04000134 RID: 308
		[FieldOffset(Offset = "0x38")]
		[Token(Token = "0x4000134")]
		private bool _allowDelete;

		// Token: 0x04000135 RID: 309
		[FieldOffset(Offset = "0x39")]
		[Token(Token = "0x4000135")]
		private bool _applyDefaultSort;

		// Token: 0x04000136 RID: 310
		[FieldOffset(Offset = "0x3C")]
		[Token(Token = "0x4000136")]
		internal DataRow _addNewRow;

		// Token: 0x04000137 RID: 311
		[FieldOffset(Offset = "0x40")]
		[Token(Token = "0x4000137")]
		private ListChangedEventArgs _addNewMoved;

		// Token: 0x04000138 RID: 312
		[FieldOffset(Offset = "0x44")]
		[Token(Token = "0x4000138")]
		private ListChangedEventHandler _onListChanged;

		// Token: 0x04000139 RID: 313
		[Token(Token = "0x4000139")]
		internal static ListChangedEventArgs s_resetEventArgs;

		// Token: 0x0400013A RID: 314
		[FieldOffset(Offset = "0x48")]
		[Token(Token = "0x400013A")]
		private DataViewRowState _delayedRecordStates;

		// Token: 0x0400013B RID: 315
		[FieldOffset(Offset = "0x4C")]
		[Token(Token = "0x400013B")]
		private bool _fEndInitInProgress;

		// Token: 0x0400013C RID: 316
		[FieldOffset(Offset = "0x50")]
		[Token(Token = "0x400013C")]
		private Dictionary<DataRow, DataRowView> _rowViewCache;

		// Token: 0x0400013D RID: 317
		[FieldOffset(Offset = "0x54")]
		[Token(Token = "0x400013D")]
		private readonly Dictionary<DataRow, DataRowView> _rowViewBuffer;

		// Token: 0x0400013E RID: 318
		[FieldOffset(Offset = "0x58")]
		[Token(Token = "0x400013E")]
		private DataViewListener _dvListener;

		// Token: 0x0400013F RID: 319
		[Token(Token = "0x400013F")]
		private static int s_objectTypeCount;

		// Token: 0x04000140 RID: 320
		[FieldOffset(Offset = "0x5C")]
		[Token(Token = "0x4000140")]
		private readonly int _objectID;

		// Token: 0x02000043 RID: 67
		[Token(Token = "0x2000043")]
		private sealed class DataRowReferenceComparer : IEqualityComparer<DataRow>
		{
			// Token: 0x060004BE RID: 1214 RVA: 0x0000206A File Offset: 0x0000026A
			[Token(Token = "0x60004BE")]
			[Address(RVA = "0x197000", Offset = "0x196400", VA = "0x10197000")]
			private DataRowReferenceComparer()
			{
			}

			// Token: 0x060004BF RID: 1215 RVA: 0x0000332C File Offset: 0x0000152C
			[Token(Token = "0x60004BF")]
			[Address(RVA = "0x44B890", Offset = "0x44AC90", VA = "0x1044B890", Slot = "4")]
			public bool Equals(DataRow x, DataRow y)
			{
				return default(bool);
			}

			// Token: 0x060004C0 RID: 1216 RVA: 0x00003344 File Offset: 0x00001544
			[Token(Token = "0x60004C0")]
			[Address(RVA = "0x76D190", Offset = "0x76C590", VA = "0x1076D190", Slot = "5")]
			public int GetHashCode(DataRow obj)
			{
				return 0;
			}

			// Token: 0x060004C1 RID: 1217 RVA: 0x0000206A File Offset: 0x0000026A
			// Note: this type is marked as 'beforefieldinit'.
			[Token(Token = "0x60004C1")]
			[Address(RVA = "0x76D1B0", Offset = "0x76C5B0", VA = "0x1076D1B0")]
			static DataRowReferenceComparer()
			{
			}

			// Token: 0x04000141 RID: 321
			[Token(Token = "0x4000141")]
			internal static readonly DataView.DataRowReferenceComparer s_default;
		}
	}
}
