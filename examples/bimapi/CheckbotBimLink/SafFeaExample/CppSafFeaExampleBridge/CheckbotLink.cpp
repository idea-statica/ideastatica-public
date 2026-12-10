#include "CheckbotLink.h"

#include <msclr/marshal_cppstd.h>

#include <exception>

using namespace IdeaStatiCa::Plugin;
using namespace IdeaStatiCa::PluginLogger;
using namespace System;
using namespace System::Collections::Generic;
using namespace System::Threading::Tasks;

namespace CppSafFeaExampleBridge
{
	/// <summary>
	/// Passes the C# link's requests for SAF files on to the native FEA application.
	/// </summary>
	ref class SafExportAdapter sealed : SafFeaExampleLink::ISafExport
	{
	public:
		explicit SafExportAdapter(CppSafFeaExampleBridge::ISafExport& safExport)
			: _safExport(&safExport)
		{
		}

		// A C++ exception that reaches .NET becomes an SEHException without its message, so each call passes the
		// message on in a .NET exception.

		virtual void ExportSelection(String^ safFilePath)
		{
			try
			{
				_safExport->ExportSelection(msclr::interop::marshal_as<std::wstring>(safFilePath));
			}
			catch (const std::exception& ex)
			{
				throw gcnew InvalidOperationException(gcnew String(ex.what()));
			}
		}

		virtual void ExportObjects(String^ safFilePath, IReadOnlyCollection<Guid>^ safIds)
		{
			std::vector<std::wstring> ids;
			for each (Guid safId in safIds)
			{
				ids.push_back(msclr::interop::marshal_as<std::wstring>(safId.ToString()));
			}

			try
			{
				_safExport->ExportObjects(msclr::interop::marshal_as<std::wstring>(safFilePath), ids);
			}
			catch (const std::exception& ex)
			{
				throw gcnew InvalidOperationException(gcnew String(ex.what()));
			}
		}

	private:
		CppSafFeaExampleBridge::ISafExport* _safExport;
	};

	/// <summary>
	/// What StartCheckbot keeps from one call to the next.
	/// </summary>
	ref class LinkState abstract sealed
	{
	public:
		static IPluginLogger^ Logger;

		/// <summary>
		/// Ends when the Checkbot started last is closed.
		/// </summary>
		static Task^ Checkbot;
	};

	std::wstring StartCheckbot(const std::wstring& checkbotPath, const std::wstring& projectPath, ISafExport& safExport)
	{
		try
		{
			if (LinkState::Checkbot != nullptr && !LinkState::Checkbot->IsCompleted)
			{
				return L"Checkbot is already running. Close it before you start it again.";
			}

			if (LinkState::Logger == nullptr)
			{
				SerilogFacade::Initialize("CppSafFeaExampleBridge.log");
				LinkState::Logger = LoggerProvider::GetLogger("CppSafFeaExampleBridge");
			}

			LinkState::Checkbot = SafFeaExampleLink::CheckbotLink::Run(
				gcnew String(checkbotPath.c_str()),
				gcnew String(projectPath.c_str()),
				gcnew SafExportAdapter(safExport),
				LinkState::Logger);

			// Run starts Checkbot before it returns, but as an async method it puts a failure to start into its task
			// instead of throwing it. A failure after the start is logged by Run itself.
			if (LinkState::Checkbot->IsFaulted)
			{
				return msclr::interop::marshal_as<std::wstring>(LinkState::Checkbot->Exception->InnerException->Message);
			}

			return std::wstring();
		}
		catch (Exception^ ex)
		{
			return msclr::interop::marshal_as<std::wstring>(ex->Message);
		}
	}
}
