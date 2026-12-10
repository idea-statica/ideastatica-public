#include "CppSafFeaExampleApp.h"

#include "MainDialog.h"

#include <filesystem>
#include <string>

// Gives the buttons and text boxes the look of the current Windows version.
#pragma comment(linker, "/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'\"")

CCppSafFeaExampleApp theApp;

namespace
{
	std::filesystem::path GetApplicationFolder()
	{
		std::wstring applicationPath(MAX_PATH, L'\0');
		DWORD length = 0;
		// A path longer than the buffer comes back cut off, with the buffer's full size as its length.
		while ((length = GetModuleFileNameW(nullptr, applicationPath.data(), static_cast<DWORD>(applicationPath.size()))) == applicationPath.size())
		{
			applicationPath.resize(applicationPath.size() * 2);
		}
		applicationPath.resize(length);

		return std::filesystem::path(applicationPath).parent_path();
	}
}

BOOL CCppSafFeaExampleApp::InitInstance()
{
	CWinApp::InitInstance();

	std::filesystem::path applicationFolder = GetApplicationFolder();
	m_fea = std::make_unique<FakeFeaApplication>(applicationFolder / L"SafFiles");

	CMainDialog dialog(*m_fea, applicationFolder / L"CppSafFeaExampleCheckbotProject");
	m_pMainWnd = &dialog;
	dialog.DoModal();

	// FALSE ends the application now that its window is closed, instead of starting a message loop.
	return FALSE;
}
