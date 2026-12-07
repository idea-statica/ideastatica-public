using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace UT_NorsokChecker.Recorded
{
	/// <summary>Deep equality of two serialised results: same keys, same strings, numbers to a relative tolerance or an absolute one, whichever is wider.</summary>
	internal static class JsonSame
	{
		public static readonly JsonSerializerOptions Options = new()
		{
			NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals,
			Converters = { new JsonStringEnumConverter() },
		};

		public static JsonNode Node<T>(T value) => JsonSerializer.SerializeToNode(value, Options)!;

		/// <returns>How many numbers were compared, so a caller can assert the comparison was not vacuous.</returns>
		public static int Assert(JsonNode? a, JsonNode? b, string path, double relative = 1e-9, double absolute = 0)
		{
			switch (a)
			{
				case JsonObject oa:
					var ob = b as JsonObject;
					NUnit.Framework.Assert.That(ob?.Select(p => p.Key), Is.EquivalentTo(oa.Select(p => p.Key)), path);
					return oa.Sum(p => Assert(p.Value, ob![p.Key], $"{path}.{p.Key}", relative, absolute));
				case JsonArray aa:
					var ab = b as JsonArray;
					NUnit.Framework.Assert.That(ab?.Count, Is.EqualTo(aa.Count), path);
					return aa.Select((x, i) => Assert(x, ab![i], $"{path}[{i}]", relative, absolute)).Sum();
				case JsonValue va when va.TryGetValue(out double da):
					double db = b!.GetValue<double>();
					if (double.IsFinite(da))
						NUnit.Framework.Assert.That(db, Is.EqualTo(da).Within(Math.Max(relative * Math.Max(1, Math.Abs(da)), absolute)), path);
					else
						NUnit.Framework.Assert.That(db, Is.EqualTo(da), path);
					return 1;
				default:
					NUnit.Framework.Assert.That(b?.ToJsonString(), Is.EqualTo(a?.ToJsonString()), path);
					return 0;
			}
		}
	}
}
