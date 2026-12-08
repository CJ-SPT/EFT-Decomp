using System.Collections.Generic;

namespace EFT.GlobalEvents;

public interface IEvent
{
    void Reset();
    void ParseParams(Dictionary<string, object> data);
}
