#pragma once

#include "CppSafFeaExampleBridge/CheckbotLink.h"

#include <atomic>
#include <filesystem>

/// <summary>
/// The example FEA application. Its model is a steel truss, which it already has as SAF files next to the
/// application: one as designed, and one with smaller cross-sections. A real application writes the SAF file from its
/// model instead.
/// </summary>
class FakeFeaApplication final : public CppSafFeaExampleBridge::ISafExport
{
public:
	explicit FakeFeaApplication(std::filesystem::path safFilesFolder);

	/// <summary>
	/// Switches the model to the truss with smaller cross-sections, as if the user had changed it in the application.
	/// Checkbot sees the change at the next sync.
	/// </summary>
	void SetSmallerCrossSections(bool smallerCrossSections);

	/// <summary>
	/// Saves the whole truss: the user is taken to have selected all of it.
	/// </summary>
	void ExportSelection(const std::wstring& safFilePath) override;

	/// <summary>
	/// Saves the whole truss, which holds every object Checkbot asks for. A real application saves only the objects
	/// with these ids.
	/// </summary>
	void ExportObjects(const std::wstring& safFilePath, const std::vector<std::wstring>& safIds) override;

private:
	void SaveModel(const std::wstring& safFilePath) const;

	std::filesystem::path m_safFilesFolder;

	/// <summary>
	/// Set from the window, read on the thread Checkbot's requests arrive on.
	/// </summary>
	std::atomic<bool> m_smallerCrossSections{ false };
};
