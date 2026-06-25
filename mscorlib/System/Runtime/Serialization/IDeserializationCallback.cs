using System;
using Cpp2IlInjected;

namespace System.Runtime.Serialization
{
	/// <summary>Indicates that a class is to be notified when deserialization of the entire object graph has been completed. Note that this interface is not called when deserializing with the XmlSerializer (System.Xml.Serialization.XmlSerializer).</summary>
	// Token: 0x020003F1 RID: 1009
	[Token(Token = "0x20003F1")]
	[Attribute(Name = "ComVisibleAttribute", RVA = "0x2640", Offset = "0x1A40")]
	public interface IDeserializationCallback
	{
		/// <summary>Runs when the entire object graph has been deserialized.</summary>
		/// <param name="sender">The object that initiated the callback. The functionality for this parameter is not currently implemented.</param>
		// Token: 0x060020E0 RID: 8416
		[Token(Token = "0x60020E0")]
		[Address(Slot = "0")]
		void OnDeserialization(object sender);
	}
}
