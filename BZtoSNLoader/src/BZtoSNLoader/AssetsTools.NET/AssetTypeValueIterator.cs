using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;

namespace AssetsTools.NET;

internal class AssetTypeValueIterator
{
	[CompilerGenerated]
	private sealed class _003CGetArrayEnumerator_003Ed__20 : IEnumerator<AssetTypeTemplateField>, IDisposable, IEnumerator
	{
		private int _003C_003E1__state;

		private AssetTypeTemplateField _003C_003E2__current;

		public AssetTypeTemplateField templateField;

		public int times;

		private int _003Ci_003E5__2;

		AssetTypeTemplateField IEnumerator<AssetTypeTemplateField>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public _003CGetArrayEnumerator_003Ed__20(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			_003C_003E1__state = -2;
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			default:
				return false;
			case 0:
				_003C_003E1__state = -1;
				_003Ci_003E5__2 = 0;
				break;
			case 1:
				_003C_003E1__state = -1;
				_003Ci_003E5__2++;
				break;
			}
			if (_003Ci_003E5__2 < times)
			{
				_003C_003E2__current = templateField;
				_003C_003E1__state = 1;
				return true;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}
	}

	private AssetTypeTemplateField baseTempField;

	private AssetsFileReader reader;

	private RefTypeManager refMan;

	private readonly Stack<IEnumerator<AssetTypeTemplateField>> tempFieldStack;

	private AssetTypeValueField valueFieldCache;

	private readonly long basePosition;

	public AssetTypeTemplateField TempField;

	public List<AssetTypeTemplateField> TempFieldStack
	{
		get
		{
			List<AssetTypeTemplateField> list = new List<AssetTypeTemplateField>(tempFieldStack.Count);
			foreach (IEnumerator<AssetTypeTemplateField> item in tempFieldStack)
			{
				list.Add(item.Current);
			}
			return list;
		}
	}

	public int Depth
	{
		get
		{
			bool flag = TempField.ValueType switch
			{
				AssetValueType.None => true, 
				AssetValueType.Bool => false, 
				AssetValueType.Int8 => false, 
				AssetValueType.UInt8 => false, 
				AssetValueType.Int16 => false, 
				AssetValueType.UInt16 => false, 
				AssetValueType.Int32 => false, 
				AssetValueType.UInt32 => false, 
				AssetValueType.Int64 => false, 
				AssetValueType.UInt64 => false, 
				AssetValueType.Float => false, 
				AssetValueType.Double => false, 
				AssetValueType.String => false, 
				AssetValueType.Array => true, 
				AssetValueType.ByteArray => false, 
				AssetValueType.ManagedReferencesRegistry => false, 
				_ => throw new Exception("Invalid value type"), 
			};
			return tempFieldStack.Count - (flag ? 1 : 0);
		}
	}

	public int ReadPosition => (int)(reader.Position - basePosition);

	public AssetTypeValueField ReadValueField()
	{
		if (valueFieldCache == null)
		{
			valueFieldCache = new AssetTypeValueField
			{
				TemplateField = TempField
			};
			if (TempField.IsArray && TempField.ValueType != AssetValueType.ByteArray)
			{
				reader.Position -= 4L;
			}
			TempField.ReadType(reader, valueFieldCache, refMan);
			if (TempField.Children.Count > 0 && TempField.ValueType != AssetValueType.String)
			{
				IEnumerator<AssetTypeTemplateField> enumerator = tempFieldStack.Peek();
				do
				{
					if (enumerator.Current != null && enumerator.Current.IsArray && enumerator.Current.ValueType != AssetValueType.ByteArray && enumerator.Current.IsAligned)
					{
						reader.Align();
					}
				}
				while (enumerator.MoveNext());
			}
		}
		return valueFieldCache;
	}

	public AssetTypeValueIterator(AssetTypeTemplateField templateField, AssetsFileReader reader, RefTypeManager refMan = null)
	{
		baseTempField = templateField;
		this.reader = reader;
		this.refMan = refMan;
		basePosition = reader.Position;
		tempFieldStack = new Stack<IEnumerator<AssetTypeTemplateField>>();
		Reset();
	}

	public AssetTypeValueIterator(AssetTypeTemplateField templateField, AssetsFileReader reader, long position, RefTypeManager refMan = null)
		: this(templateField, ReaderWithSetPos(reader, position), refMan)
	{
	}

	private static AssetsFileReader ReaderWithSetPos(AssetsFileReader reader, long position)
	{
		reader.Position = position;
		return reader;
	}

	public void Reset()
	{
		tempFieldStack.Clear();
		tempFieldStack.Push(baseTempField.Children.GetEnumerator());
		TempField = baseTempField;
		valueFieldCache = null;
	}

	public void Reset(AssetTypeTemplateField templateField, AssetsFileReader reader, RefTypeManager refMan = null)
	{
		baseTempField = templateField;
		this.reader = reader;
		this.refMan = refMan;
		tempFieldStack.Clear();
		tempFieldStack.Push(baseTempField.Children.GetEnumerator());
		TempField = baseTempField;
		valueFieldCache = null;
	}

	public bool ReadNext()
	{
		if (tempFieldStack.Count == 0)
		{
			return false;
		}
		if (valueFieldCache == null)
		{
			if (TempField.IsArray)
			{
				if (TempField.ValueType == AssetValueType.ByteArray)
				{
					int num = reader.ReadInt32();
					reader.Position += num;
					if (TempField.IsAligned)
					{
						reader.Align();
					}
				}
			}
			else if (TempField.ValueType != 0)
			{
				bool flag = TempField.IsAligned;
				switch (TempField.ValueType)
				{
				case AssetValueType.Bool:
				case AssetValueType.Int8:
				case AssetValueType.UInt8:
					reader.Position++;
					break;
				case AssetValueType.Int16:
				case AssetValueType.UInt16:
					reader.Position += 2L;
					break;
				case AssetValueType.Int32:
				case AssetValueType.UInt32:
				case AssetValueType.Float:
					reader.Position += 4L;
					break;
				case AssetValueType.Int64:
				case AssetValueType.UInt64:
				case AssetValueType.Double:
					reader.Position += 8L;
					break;
				case AssetValueType.String:
				{
					int num2 = reader.ReadInt32();
					reader.Position += num2;
					flag = TempField.Children.Count <= 0 || TempField.Children[0].IsAligned;
					break;
				}
				case AssetValueType.ManagedReferencesRegistry:
				{
					AssetTypeValueField valueField = new AssetTypeValueField();
					TempField.ReadManagedReferencesRegistryType(reader, valueField, refMan);
					break;
				}
				}
				if (flag)
				{
					reader.Align();
				}
			}
		}
		IEnumerator<AssetTypeTemplateField> enumerator = tempFieldStack.Peek();
		while (true)
		{
			if (enumerator.Current != null && (!enumerator.Current.IsArray || enumerator.Current.ValueType != AssetValueType.ByteArray) && enumerator.Current.IsAligned)
			{
				reader.Align();
			}
			if (enumerator.MoveNext())
			{
				break;
			}
			tempFieldStack.Pop();
			if (tempFieldStack.Count == 0)
			{
				return false;
			}
			enumerator = tempFieldStack.Peek();
		}
		AssetTypeTemplateField current = enumerator.Current;
		if (current.IsArray && current.ValueType != AssetValueType.ByteArray)
		{
			int times = reader.ReadInt32();
			tempFieldStack.Push(GetArrayEnumerator(current.Children[1], times));
		}
		else if (current.ValueType == AssetValueType.None && current.Children.Count > 0)
		{
			tempFieldStack.Push(current.Children.GetEnumerator());
		}
		TempField = current;
		valueFieldCache = null;
		if (reader.BaseStream.Position > reader.BaseStream.Length)
		{
			throw new EndOfStreamException("Iterator tried to read past reader's length.");
		}
		return true;
	}

	private IEnumerator<AssetTypeTemplateField> GetArrayEnumerator(AssetTypeTemplateField templateField, int times)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new _003CGetArrayEnumerator_003Ed__20(0)
		{
			templateField = templateField,
			times = times
		};
	}
}
