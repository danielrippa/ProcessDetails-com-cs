using System;
using System.Runtime.InteropServices;
using System.Web.Script.Serialization;
using System.Diagnostics;

namespace Process {

  [ComVisible(true)]
  [Guid("FAD016E9-AB40-489D-BC99-25E8387BECA7")]
  [ProgId("Process.Details")]
  [ClassInterface(ClassInterfaceType.AutoDispatch)]
  public class Details {

    public int GetCurrentProcessId() {
      return System.Diagnostics.Process.GetCurrentProcess().Id;
    }

    public string GetProcessDetails(int processId) {
      try {

        var process = System.Diagnostics.Process.GetProcessById(processId);

        var processDetails = new {
          ProcessId = process.Id,
          ProcessName = process.ProcessName,
          StartTime = process.StartTime.ToString("o"),
          Priority = process.PriorityClass.ToString(),
          SessionId = process.SessionId
        };

        var serializer = new JavaScriptSerializer();
        return serializer.Serialize(processDetails);

      } catch {
        return "{}";
      }
    }

  }

}