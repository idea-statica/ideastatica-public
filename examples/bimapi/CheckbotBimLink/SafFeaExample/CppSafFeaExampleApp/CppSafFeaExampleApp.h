#pragma once

#include <afxwin.h>

#include "FakeFeaApplication.h"

#include <memory>

/// <summary>
/// The MFC application. It keeps the fake FEA application for as long as it runs, and shows the window that starts
/// Checkbot.
/// </summary>
class CCppSafFeaExampleApp : public CWinApp
{
public:
	BOOL InitInstance() override;

private:
	std::unique_ptr<FakeFeaApplication> m_fea;
};
