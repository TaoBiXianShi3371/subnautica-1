namespace EasyMarkup;

internal class EmYesNo : EmProperty<bool>
{
	public EmYesNo(string key, bool defaultValue = false)
		: base(key, defaultValue)
	{
	}

	public override bool ConvertFromSerial(string value)
	{
		bool flag;
		switch (value.ToUpperInvariant())
		{
		case "YES":
		case "TRUE":
			flag = true;
			break;
		case "NO":
		case "FALSE":
			flag = false;
			break;
		default:
			flag = base.DefaultValue;
			break;
		}
		SerializedValue = (flag ? "YES" : "NO");
		return flag;
	}

	public override string ToString()
	{
		SerializedValue = (base.Value ? "YES" : "NO");
		return base.ToString();
	}

	internal override EmProperty Copy()
	{
		if (HasValue)
		{
			return new EmYesNo(base.Key, base.Value)
			{
				Optional = base.Optional
			};
		}
		return new EmYesNo(base.Key, base.DefaultValue)
		{
			Optional = base.Optional
		};
	}
}
