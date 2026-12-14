using ConsoleEngine;
using PvZ;

var host = new EngineHost
{
    MinRenderWidth = 76,
    MinRenderHeight = 20,
    HudRows = GridMetrics.HudRows
};

host.Run(new PvzScene());
