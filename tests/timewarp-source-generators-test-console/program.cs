#region Purpose
// Prints TW0001 fixture messages from kebab-case and PascalCase types.
// Fixtures cover kebab-case, multi-dot kebab partials, and one excluded PascalCase file.
#endregion

KebabCaseTest kebabCaseTest = new();
Console.WriteLine($"Kebab-case test: {kebabCaseTest.GetTestMessage()}");

Console.WriteLine($"Multi-dot close-modal: {ApplicationStateCloseModal.ActionName}");
Console.WriteLine($"Multi-dot fetch-weather: {WeatherForecastsStateFetchWeatherForecasts.ActionName}");

PascalCaseTest pascalCaseTest = new();
Console.WriteLine($"PascalCase test: {pascalCaseTest.GetPascalMessage()}");
