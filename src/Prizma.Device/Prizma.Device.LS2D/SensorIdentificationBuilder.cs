using System.Text;
using System.Text.RegularExpressions;
using Prizma.Base;

namespace Prizma.Device.LS2D;

internal class SensorIdentificationBuilder
{
	private static readonly string _magicString = "S6V!";

	private static readonly string _regex = "^LS2D\\s?-\\s?([0-9\\.]+)\\s?/\\s?([0-9\\.]+)\\s?-\\s?([0-9\\.]+)\\s?/\\s?([0-9\\.]+)";

	public Identification Ident { get; }

	public bool Success { get; }

	public decimal NearBorder { get; }

	public decimal Distance { get; }

	public decimal NearWidth { get; }

	public decimal FarWidth { get; }

	public string Description { get; }

	public string Serial { get; }

	public byte Dot { get; }

	public Vertex2F P1 { get; }

	public Vertex2F P2 { get; }

	public Vertex2F P3 { get; }

	public Vertex2F P4 { get; }

	public SensorIdentificationBuilder(Identification ident, byte[] rawData, int offset, int count)
	{
		checked
		{
			if (ident != null && rawData != null && count >= 154 && !(Encoding.ASCII.GetString(rawData, offset + 32, 4) != _magicString))
			{
				string zeroTermString = Utils.GetZeroTermString(rawData, offset + 36, 100);
				Match match = new Regex(_regex).Match(zeroTermString);
				if (match.Success && Convertion.String2Decimal(match.Groups[1].Value, out var outValue) && Convertion.String2Decimal(match.Groups[2].Value, out var outValue2) && Convertion.String2Decimal(match.Groups[3].Value, out var outValue3) && Convertion.String2Decimal(match.Groups[4].Value, out var outValue4))
				{
					NearBorder = outValue;
					Distance = outValue2;
					NearWidth = outValue3;
					FarWidth = outValue4;
					Description = zeroTermString;
					Serial = Utils.GetZeroTermString(rawData, offset + 136, 5);
					Dot = rawData[offset + 141];
					double binCodeCoeff = Utils.GetBinCodeCoeff(Dot);
					double x = Utils.BinToUNumber(rawData, offset + 142, binCodeCoeff);
					double x2 = Utils.BinToUNumber(rawData, offset + 144, binCodeCoeff);
					double y = Utils.BinToNumber(rawData, offset + 148, binCodeCoeff);
					double y2 = Utils.BinToNumber(rawData, offset + 152, binCodeCoeff);
					double y3 = Utils.BinToNumber(rawData, offset + 150, binCodeCoeff);
					double y4 = Utils.BinToNumber(rawData, offset + 146, binCodeCoeff);
					P1 = new Vertex2F(x, y);
					P2 = new Vertex2F(x2, y2);
					P3 = new Vertex2F(x2, y3);
					P4 = new Vertex2F(x, y4);
					Ident = ident;
					Success = P1.IsValid && P2.IsValid && P3.IsValid && P4.IsValid;
				}
			}
		}
	}
}
