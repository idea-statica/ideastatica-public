#pragma once

#include <string>
#include <vector>

#ifdef CPPSAFFEAEXAMPLEBRIDGE_EXPORTS
#define CPPSAFFEAEXAMPLEBRIDGE_API __declspec(dllexport)
#else
#define CPPSAFFEAEXAMPLEBRIDGE_API __declspec(dllimport)
#endif

namespace CppSafFeaExampleBridge
{
	/// <summary>
	/// What the link needs from the FEA application: its model, saved as a SAF file. It is the C++ twin of
	/// SafFeaExampleLink.ISafExport, and a native FEA application implements it with its own SAF export.
	/// </summary>
	/// <remarks>
	/// Every object must keep its SAF id from one export to the next. The link remembers which IDEA StatiCa object
	/// came from which SAF id, and asks for the objects by these ids when the user synchronizes in Checkbot.
	/// Checkbot's requests arrive on a background thread, not on the thread of the application's window.
	/// </remarks>
	class ISafExport
	{
	public:
		virtual ~ISafExport() = default;

		/// <summary>
		/// Saves the objects the user has selected in the FEA application to a SAF file, with their results.
		/// </summary>
		/// <param name="safFilePath">Full path of the SAF file to write. If the file exists, overwrite it.</param>
		virtual void ExportSelection(const std::wstring& safFilePath) = 0;

		/// <summary>
		/// Saves the objects with the given SAF ids to a SAF file, as they are now in the FEA application, with their
		/// results.
		/// </summary>
		/// <param name="safFilePath">Full path of the SAF file to write. If the file exists, overwrite it.</param>
		/// <param name="safIds">
		/// The SAF ids of the objects Checkbot has imported before, written as in the SAF file, for example
		/// 6d912845-8a3c-4dbb-9a54-42c1d5ab3d48.
		/// </param>
		virtual void ExportObjects(const std::wstring& safFilePath, const std::vector<std::wstring>& safIds) = 0;
	};

	/// <summary>
	/// Starts IDEA StatiCa Checkbot linked to the FEA application, and returns as soon as Checkbot has started, which
	/// takes a few seconds. Checkbot then asks the link for SAF files until the user closes Checkbot. One Checkbot runs
	/// at a time. The link writes its log to %TEMP%\IdeaStatiCa\Logs\CppSafFeaExampleBridge.log.
	/// </summary>
	/// <param name="checkbotPath">Full path to IdeaCheckbot.exe of the installed IDEA StatiCa.</param>
	/// <param name="projectPath">
	/// Full path to a writable folder for the Checkbot project, one per FEA model, for example next to the model file.
	/// It is created if it does not exist, and the next run with the same folder opens the project again.
	/// </param>
	/// <param name="safExport">
	/// The FEA application, which saves its model as SAF files. Keep it until the application ends: Checkbot can ask
	/// for a SAF file at any time.
	/// </param>
	/// <returns>An empty string when Checkbot has started; otherwise why it has not.</returns>
	CPPSAFFEAEXAMPLEBRIDGE_API std::wstring StartCheckbot(
		const std::wstring& checkbotPath,
		const std::wstring& projectPath,
		ISafExport& safExport);
}
