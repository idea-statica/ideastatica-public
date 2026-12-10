#include "FakeFeaApplication.h"

#include <utility>

FakeFeaApplication::FakeFeaApplication(std::filesystem::path safFilesFolder)
	: m_safFilesFolder(std::move(safFilesFolder))
{
}

void FakeFeaApplication::SetSmallerCrossSections(bool smallerCrossSections)
{
	m_smallerCrossSections = smallerCrossSections;
}

void FakeFeaApplication::ExportSelection(const std::wstring& safFilePath)
{
	SaveModel(safFilePath);
}

void FakeFeaApplication::ExportObjects(const std::wstring& safFilePath, const std::vector<std::wstring>& /*safIds*/)
{
	SaveModel(safFilePath);
}

void FakeFeaApplication::SaveModel(const std::wstring& safFilePath) const
{
	const wchar_t* model = m_smallerCrossSections ? L"SteelTrussSmallerSections.xlsx" : L"SteelTruss.xlsx";
	std::filesystem::copy_file(m_safFilesFolder / model, safFilePath, std::filesystem::copy_options::overwrite_existing);
}
