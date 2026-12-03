using IdeaStatiCa.ConnectionApi;

namespace NorsokChecker.Services
{
	/// <summary>
	/// Reads and updates project settings (code factors) via the Connection API.
	/// Sets γM values to match NORSOK N-004 Table 6-1.
	///
	/// NORSOK N-004 Table 6-1 Material factors:
	///   γM0 = 1.15  (Class 1,2,3 cross-sections)
	///   γM1 = 1.15  (Class 4 cross-sections, buckling)
	///   γM2 = 1.30  (Net section at bolt holes, welds, bolts)
	///
	/// Additionally, §6.1 states:
	///   For checks using EN 1993-1-1/1-5/1-8 material factors,
	///   multiply by γBC = 1.05 (additional building code factor).
	/// </summary>
	public class ProjectSettingsService
	{
		private readonly IConnectionApiClient _client;
		private readonly Action<string> _log;

		// NORSOK N-004 Table 6-1 material factors. §6.1: "The material factors according to
		// Table 6-1 shall be used if NS-EN 1993-1-1 and NS-EN 1993-1-8 are used for calculation of
		// structural resistance". These replace the EC3 defaults in the project's own settings, so
		// the project stays consistent with Table 6-1. The §6.4 check does not read them: it uses
		// its own γM = 1.15 (Joint64Input.GammaM).
		public const double GammaM0_Norsok = 1.15;  // EC3 default 1.00
		public const double GammaM1_Norsok = 1.15;  // EC3 default 1.00
		public const double GammaM2_Norsok = 1.30;  // EC3 default 1.25

		/// <summary>
		/// §6.1's additional building code factor. It is CONDITIONAL, and the condition is not met
		/// here — the norm says:
		///
		///   "For resistance check where OTHER material factors are used THAN GIVEN IN TABLE 6-1 the
		///    recommended material factor in NS-EN 1993-1-1, NS-EN 1993-1-5 and NS-EN 1993-1-8
		///    should be multiplied by an additional building code material factor γBC = 1.05"
		///
		/// Since this app sets the Table 6-1 factors themselves (above), γBC does NOT apply on top:
		/// applying both would double-count, giving γM0 = 1.21 where the norm asks for 1.15. It is
		/// kept as a named constant because the log and the report have to be able to say why it is
		/// absent — they used to claim it was "applied in formula evaluation", which was never true.
		/// </summary>
		public const double GammaBC_NotApplied = 1.05;

		public ProjectSettingsService(IConnectionApiClient client, Action<string> log)
		{
			_client = client;
			_log = log;
		}

		/// <summary>
		/// Reads current project settings, discovers gamma factor keys,
		/// and updates code factors to Norsok values.
		/// </summary>
		public async Task<Dictionary<string, object>?> ApplyNorsokFactorsAsync(Guid projectId, CancellationToken ct = default)
		{
			_log("Reading current project settings...");
			var settings = await _client.Settings.GetSettingsAsync(projectId, cancellationToken: ct);

			_log($"  Total settings: {settings.Count} keys");

			// Find all gamma-related keys
			var gammaKeys = settings.Keys
				.Where(k => k.IndexOf("amma", StringComparison.OrdinalIgnoreCase) >= 0)
				.ToList();

			_log($"  Gamma-related keys found: {gammaKeys.Count}");
			foreach (var k in gammaKeys)
			{
				_log($"    [{k}] = {settings[k]}");
			}

			string? keyM0 = gammaKeys.FirstOrDefault(k => k.EndsWith("GammaM0", StringComparison.OrdinalIgnoreCase));
			string? keyM1 = gammaKeys.FirstOrDefault(k => k.EndsWith("GammaM1", StringComparison.OrdinalIgnoreCase));
			string? keyM2 = gammaKeys.FirstOrDefault(k => k.EndsWith("GammaM2", StringComparison.OrdinalIgnoreCase));
			string? keyM3 = gammaKeys.FirstOrDefault(k => k.EndsWith("GammaM3", StringComparison.OrdinalIgnoreCase));

			if (keyM0 == null && keyM1 == null && keyM2 == null)
			{
				_log("  WARNING: No gamma keys found. Dumping all settings keys for diagnosis:");
				foreach (var k in settings.Keys.OrderBy(k => k))
				{
					_log($"    [{k}] = {settings[k]}");
				}
				_log("  Skipping code factor update. Set them manually in Project Settings.");
				return null;
			}

			var updates = new Dictionary<string, object>();

			_log("Applying NORSOK N-004 Table 6-1 material factors:");

			if (keyM0 != null)
			{
				_log($"  γM0 = {GammaM0_Norsok} (Class 1,2,3 cross-sections)  [{keyM0}]: {settings[keyM0]} → {GammaM0_Norsok}");
				updates[keyM0] = GammaM0_Norsok;
			}
			if (keyM1 != null)
			{
				_log($"  γM1 = {GammaM1_Norsok} (Class 4 + buckling)  [{keyM1}]: {settings[keyM1]} → {GammaM1_Norsok}");
				updates[keyM1] = GammaM1_Norsok;
			}
			if (keyM2 != null)
			{
				_log($"  γM2 = {GammaM2_Norsok} (Welds, bolts, net section)  [{keyM2}]: {settings[keyM2]} → {GammaM2_Norsok}");
				updates[keyM2] = GammaM2_Norsok;
			}
			// γM3 IS LEFT ALONE — it is not in Table 6-1.
			//
			// This used to write 1.30 into the project with the comment "γM3 also gets 1.30 in
			// Norsok (same as γM2 for slip-resistant connections)". Verified against N-004 Rev. 3
			// page 14: Table 6-1 lists γM0, γM1 and γM2 and nothing else, and neither "M3" nor
			// "slip" occurs anywhere in the standard. So the value had no basis, and this is not a
			// display defect — the tool MODIFIES the engineer's project, and the report says so.
			//
			// Not zeroed or removed either: γM3 is a real EN 1993-1-8 factor for slip-resistant
			// connections, and the project's own value is the right one to keep where the standard
			// is silent. Logged so a reader of the run can see it was a decision.
			if (keyM3 != null)
				_log($"  γM3 left at {settings[keyM3]} — not in Table 6-1 (EN 1993-1-8 governs it; "
					+ "N-004 names no γM3)");

			_log($"  γBC = {GammaBC_NotApplied} NOT applied — §6.1 asks for it only where factors "
				+ "OTHER than Table 6-1 are used, and Table 6-1 is what was just set above");

			_log($"Updating {updates.Count} code factor(s) via API...");
			try
			{
				var updated = await _client.Settings.UpdateSettingsAsync(projectId, updates, cancellationToken: ct);
				_log("Project settings updated successfully.");
				return updated;
			}
			catch (Exception ex)
			{
				_log($"WARNING: Settings update failed: {ex.Message}");
				_log("Continuing with existing code factors. Set them manually in Project Settings.");
				return null;
			}
		}
	}
}
