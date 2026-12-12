global using System.Globalization;
global using System.Numerics;
global using System.Text;
global using System.Text.RegularExpressions;

global using AdventOfCode11.Tools;
global using AdventOfCode11.Tools.Extensions;
global using AdventOfCode11.Tools.Maps;

using System.Runtime.CompilerServices;
using AdventOfCode11.Solutions2015;

[assembly: InternalsVisibleTo("AdventOfCode11Tests")]

var isTest = args.Length > 0 && args[0] == "test";
new Year2015().Run(isTest);