#include "MainDialog.h"

#include "resource.h"

#include <string>
#include <utility>

BEGIN_MESSAGE_MAP(CMainDialog, CDialog)
	ON_BN_CLICKED(IDC_START_CHECKBOT, &CMainDialog::OnStartCheckbot)
	ON_BN_CLICKED(IDC_SMALLER_CROSS_SECTIONS, &CMainDialog::OnSmallerCrossSections)
END_MESSAGE_MAP()

CMainDialog::CMainDialog(FakeFeaApplication& fea, std::filesystem::path projectPath)
	: CDialog(IDD_MAIN)
	, m_fea(fea)
	, m_projectPath(std::move(projectPath))
	, m_icon(AfxGetApp()->LoadIcon(IDR_MAINFRAME))
	, m_checkbotPath(L"C:\\Program Files\\IDEA StatiCa\\StatiCa 26.1\\IdeaCheckbot.exe")
{
}

BOOL CMainDialog::OnInitDialog()
{
	CDialog::OnInitDialog();

	// A dialog shows the application icon in its title bar and in the taskbar only when it is set here.
	SetIcon(m_icon, TRUE);
	SetIcon(m_icon, FALSE);

	return TRUE;
}

void CMainDialog::DoDataExchange(CDataExchange* pDX)
{
	CDialog::DoDataExchange(pDX);

	DDX_Text(pDX, IDC_CHECKBOT_PATH, m_checkbotPath);
}

void CMainDialog::OnStartCheckbot()
{
	// TRUE copies what the user typed in the text box into m_checkbotPath.
	UpdateData(TRUE);

	std::error_code error;
	if (!std::filesystem::is_regular_file(m_checkbotPath.GetString(), error))
	{
		AfxMessageBox(L"IdeaCheckbot.exe was not found. Enter the full path to IdeaCheckbot.exe of your IDEA StatiCa.", MB_ICONWARNING);
		return;
	}

	std::wstring failure;
	{
		CWaitCursor waitWhileCheckbotStarts;
		failure = CppSafFeaExampleBridge::StartCheckbot(m_checkbotPath.GetString(), m_projectPath.wstring(), m_fea);
	}

	if (!failure.empty())
	{
		AfxMessageBox(failure.c_str(), MB_ICONERROR);
	}
}

void CMainDialog::OnSmallerCrossSections()
{
	m_fea.SetSmallerCrossSections(IsDlgButtonChecked(IDC_SMALLER_CROSS_SECTIONS) == BST_CHECKED);
}
