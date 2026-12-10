#pragma once

#include <afxwin.h>

#include "FakeFeaApplication.h"

#include <filesystem>

/// <summary>
/// The window of the example FEA application. It starts Checkbot, and lets the user change the model.
/// </summary>
class CMainDialog : public CDialog
{
public:
	CMainDialog(FakeFeaApplication& fea, std::filesystem::path projectPath);

protected:
	BOOL OnInitDialog() override;
	void DoDataExchange(CDataExchange* pDX) override;

	afx_msg void OnStartCheckbot();
	afx_msg void OnSmallerCrossSections();

	DECLARE_MESSAGE_MAP()

private:
	FakeFeaApplication& m_fea;
	std::filesystem::path m_projectPath;
	HICON m_icon;
	CString m_checkbotPath;
};
