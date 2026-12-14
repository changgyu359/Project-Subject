using ConsoleEngine;

namespace PvZ;

/// <summary>스프라이트의 한 줄: 문자열과 색.</summary>
internal readonly record struct Seg(string T, Rgb C);
